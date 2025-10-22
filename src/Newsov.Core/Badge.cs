using YamlDotNet.Serialization;

namespace Newsov.Core;

public record Badge
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;

    [YamlMember(Alias = "trigger_flow")]
    public string TriggerFlow { get; init; } = string.Empty;
}
