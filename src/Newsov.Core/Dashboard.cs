namespace Newsov.Core;

public record Dashboard
{
    public List<DashboardDocument> Documents { get; init; } = new();
    public Dictionary<string, string> Authorship { get; init; } = new();
}
