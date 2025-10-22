namespace Newsov.Core;

/// <summary>
/// Represents a parsed/annotated result used by Explain Mode.
/// </summary>
public record ParsedResult(
    string Original,
    IList<string> JurisdictionalTags,
    IList<string> SourceOverlays,
    IList<string> Suggestions
);
