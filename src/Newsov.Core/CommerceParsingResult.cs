namespace Newsov.Core;

public record CommerceParsingResult
{
    public ParsedResult ParsedResult { get; init; } = new("", new List<string>(), new List<string>(), new List<string>());
    public List<Template> SuggestedTemplates { get; init; } = new();
}
