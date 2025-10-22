using YamlDotNet.Serialization;

namespace Newsov.Core;

public record Template
{
    public string? Name { get; init; }
    public string? Jurisdiction { get; init; }

    [YamlMember(Alias = "template")]
    public string? TemplateName { get; init; }

    [YamlMember(Alias = "fields")]
    public List<Dictionary<string, string>> RawFields { get; init; } = new();

    [YamlIgnore]
    public Dictionary<string, string> Fields => RawFields.SelectMany(d => d).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

    public string GetName() => Name ?? TemplateName ?? string.Empty;
}