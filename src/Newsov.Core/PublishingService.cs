using System.Text;

namespace Newsov.Core;

public class PublishingService
{
    public string PublishTemplate(Template template, ParsedResult parsedResult)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"--- {template.GetName()} ---");
        sb.AppendLine($"Jurisdiction: {template.Jurisdiction}");
        sb.AppendLine();

        foreach (var field in template.Fields)
        {
            sb.AppendLine($"{field.Key}: {field.Value}");
        }

        sb.AppendLine();
        sb.AppendLine("--- Jurisdictional Analysis ---");
        sb.AppendLine("Tags:");
        foreach (var tag in parsedResult.JurisdictionalTags)
        {
            sb.AppendLine($"- {tag}");
        }

        sb.AppendLine();
        sb.AppendLine("Overlays:");
        foreach (var overlay in parsedResult.SourceOverlays)
        {
            sb.AppendLine($"- {overlay}");
        }

        return sb.ToString();
    }
}
