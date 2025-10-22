namespace Newsov.Core;

/// <summary>
/// A minimal parser service providing an "explain" style output. This is intentionally lightweight
/// and deterministic so unit tests can exercise behavior without external models.
/// </summary>
public class ParserService
{
    public List<OverlayDefinition> Overlays { get; } = new();

    public ParserService()
    {
        // Attempt to load overlays from config/overlays.yaml (simple parser, optional)
        try
        {
            // Search upwards from a few root locations to find the overlays.yaml file.
            string? found = null;
            string[] rootsToSearch = new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };
            foreach (var root in rootsToSearch)
            {
                var candidate = FindUpwards(root, Path.Combine("config", "overlays.yaml"));
                if (candidate is not null)
                {
                    found = candidate;
                    Console.WriteLine($"[ParserService] Found overlays at: {found} (searched from {root})");
                    break;
                }
                else
                {
                    Console.WriteLine($"[ParserService] No overlays found searching from: {root}");
                }
            }

            if (found is not null)
            {
                try
                {
                    var text = File.ReadAllText(found);
                    var parsed = OverlayDefinition.ParseMany(text).ToList();
                    Overlays.AddRange(parsed);
                    Console.WriteLine($"[ParserService] Loaded {parsed.Count} overlays from {found}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ParserService] Error parsing overlays from {found}: {ex.Message}");
                }
            }

            var customOverlaysPath = FindUpwards(Directory.GetCurrentDirectory(), Path.Combine("config", "custom_overlays"));
            if (customOverlaysPath is not null && Directory.Exists(customOverlaysPath))
            {
                foreach (var customOverlayFile in Directory.GetFiles(customOverlaysPath, "*.yaml"))
                {
                    try
                    {
                        Console.WriteLine($"[ParserService] Loading custom overlay file: {customOverlayFile}");
                        var text = File.ReadAllText(customOverlayFile);
                        var parsed = OverlayDefinition.ParseMany(text).ToList();
                        Overlays.AddRange(parsed);
                        Console.WriteLine($"[ParserService] Loaded {parsed.Count} overlays from {customOverlayFile}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ParserService] Error reading custom overlay {customOverlayFile}: {ex.Message}");
                    }
                }
            }
        }
        catch
        {
            // non-fatal: overlays are optional
            Console.WriteLine("[ParserService] Exception while initializing overlays (suppressed).");
        }
    }

    private static string? FindUpwards(string startPath, string relativeTarget)
    {
        try
        {
            var dir = new DirectoryInfo(startPath);
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, relativeTarget);
                Console.WriteLine($"[ParserService] Checking candidate: {candidate}");
                if (File.Exists(candidate) || Directory.Exists(candidate))
                {
                    return candidate;
                }
                dir = dir.Parent;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ParserService] FindUpwards error: {ex.Message}");
        }
        return null;
    }
    /// <summary>
    /// Parse the supplied content and return tags/overlays/suggestions.
    /// </summary>
    /// <param name="content">Input text.</param>
    /// <param name="explainMode">If true, include suggestions; otherwise return lightweight tags.</param>
    public ParsedResult Parse(string content, bool explainMode = true)
    {
        if (content is null) throw new ArgumentNullException(nameof(content));

        var tags = new List<string>();
        var overlays = new List<string>();
        var suggestions = new List<string>();

        // Apply overlays from config first (if any keywords match)
        foreach (var ov in Overlays)
        {
            foreach (var kw in ov.Keywords)
            {
                if (content.Contains(kw, StringComparison.OrdinalIgnoreCase))
                {
                    // Add original tag
                    tags.AddIfNotPresent(ov.Tag);
                    // Also add a normalized ASCII-only tag (strip emoji) to keep tests and simple consumers happy
                    try
                    {
                        var normalized = System.Text.RegularExpressions.Regex.Replace(ov.Tag ?? string.Empty, "[^\u0000-\u007F]+", string.Empty).Trim();
                        if (!string.IsNullOrWhiteSpace(normalized) && normalized != ov.Tag)
                        {
                            tags.AddIfNotPresent(normalized);
                        }
                    }
                    catch
                    {
                        // ignore normalization errors
                    }
                    overlays.AddIfNotPresent(ov.Overlay);
                    if (explainMode && !string.IsNullOrWhiteSpace(ov.Suggestion)) suggestions.AddIfNotPresent(ov.Suggestion);
                }
            }
        }


        if (!tags.Any())
        {
            tags.Add("Unclassified");
            overlays.Add("none");
            if (explainMode)
                suggestions.Add("No immediate remedy suggested");
        }

        return new ParsedResult(
            Original: content,
            JurisdictionalTags: tags,
            SourceOverlays: overlays,
            Suggestions: suggestions
        );
    }
}
