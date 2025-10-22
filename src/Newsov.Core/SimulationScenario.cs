using YamlDotNet.Serialization;

namespace Newsov.Core;

public record SimulationScenario
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;

    [YamlMember(Alias = "initial_content")]
    public string InitialContent { get; init; } = string.Empty;

    [YamlMember(Alias = "available_overlays")]
    public List<string> AvailableOverlays { get; init; } = new();
}
