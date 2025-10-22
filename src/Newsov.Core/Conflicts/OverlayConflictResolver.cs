using Newsov.Core.Conflicts;
using System.Collections.Generic;
using System.Linq;

namespace Newsov.Core;

public class OverlayConflictResolver
{
    public List<ConflictReport> DetectConflicts(string content, List<OverlayDefinition> overlays)
    {
        var reports = new List<ConflictReport>();
        var keywordTags = new Dictionary<string, List<string>>();

        foreach (var overlay in overlays)
        {
            foreach (var keyword in overlay.Keywords)
            {
                if (content.Contains(keyword, System.StringComparison.OrdinalIgnoreCase))
                {
                    if (!keywordTags.ContainsKey(keyword))
                    {
                        keywordTags[keyword] = new List<string>();
                    }
                    keywordTags[keyword].Add($"{overlay.Tag} via {overlay.Overlay}");
                }
            }
        }

        foreach (var entry in keywordTags)
        {
            if (entry.Value.Select(t => t.Split(" via ")[0]).Distinct().Count() > 1)
            {
                reports.Add(new ConflictReport
                {
                    Keyword = entry.Key,
                    Tags = entry.Value,
                    Resolution = new ConflictResolution
                    {
                        PromptUser = true,
                        SuggestedTag = entry.Value.First().Split(" via ")[0]
                    }
                });
            }
        }

        return reports;
    }
}
