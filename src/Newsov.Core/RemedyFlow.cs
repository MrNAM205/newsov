using YamlDotNet.Serialization;

namespace Newsov.Core;

public record RemedyFlow
{
    public string Flow { get; init; } = string.Empty;

    [YamlMember(Alias = "trigger_tags")]
    public List<string> TriggerTags { get; init; } = new();

    public List<string> Steps { get; init; } = new();

    public List<string> Overlays { get; init; } = new();
}
