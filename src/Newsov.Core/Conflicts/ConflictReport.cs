namespace Newsov.Core.Conflicts;

public record ConflictReport
{
    public string Keyword { get; init; } = string.Empty;
    public List<string> Tags { get; init; } = new();
    public ConflictResolution Resolution { get; init; } = new();
}
