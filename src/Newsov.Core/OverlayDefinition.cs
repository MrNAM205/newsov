using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Newsov.Core;

public record OverlayDefinition
{
    public string Name { get; set; } = string.Empty;
    public List<string> Keywords { get; set; } = new();
    public string Tag { get; set; } = string.Empty;
    public string Overlay { get; set; } = string.Empty;
    public string Suggestion { get; set; } = string.Empty;

    public static IEnumerable<OverlayDefinition> ParseMany(string text)
    {
        var deserializer = new DeserializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build();
        var config = deserializer.Deserialize<OverlayConfig>(text);
        return config?.Overlays ?? Enumerable.Empty<OverlayDefinition>();
    }
}

public class OverlayConfig
{
    public List<OverlayDefinition> Overlays { get; set; } = new();
}