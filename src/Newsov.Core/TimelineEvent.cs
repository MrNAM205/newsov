namespace Newsov.Core;

public record TimelineEvent
{
    public DateTime Timestamp { get; init; }
    public string EventType { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Dictionary<string, object> Details { get; init; } = new();
}
