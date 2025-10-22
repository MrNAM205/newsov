namespace Newsov.Core;

public record DashboardDocument
{
    public string Name { get; init; } = string.Empty;
    public List<string> Tags { get; init; } = new();
    public List<string> Jurisdiction { get; init; } = new();
    public List<string> Overlays { get; init; } = new();
    public string RemedyFlow { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
}
