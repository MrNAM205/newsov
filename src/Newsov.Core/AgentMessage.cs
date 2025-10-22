using YamlDotNet.Serialization;

namespace Newsov.Core;

public record AgentMessage
{
    [YamlMember(Alias = "from")]
    public string From { get; init; } = string.Empty;

    [YamlMember(Alias = "to")]
    public string To { get; init; } = string.Empty;

    [YamlMember(Alias = "overlays_shared")]
    public List<string> OverlaysShared { get; init; } = new();

    [YamlMember(Alias = "cognition_directive")]
    public string CognitionDirective { get; init; } = string.Empty;

    [YamlMember(Alias = "remedy_flows")]
    public List<string> RemedyFlows { get; init; } = new();
}
