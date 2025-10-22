using System.Text;

namespace Newsov.Core;

public class CognitionReplayService
{
    private readonly List<TimelineEvent> _timeline = new();

    public void LogEvent(string eventType, string description, Dictionary<string, object>? details = null)
    {
        _timeline.Add(new TimelineEvent
        {
            Timestamp = DateTime.UtcNow,
            EventType = eventType,
            Description = description,
            Details = details ?? new Dictionary<string, object>()
        });
    }

    public List<TimelineEvent> GetTimeline()
    {
        return _timeline.OrderBy(e => e.Timestamp).ToList();
    }

    public string ExportTimeline()
    {
        var sb = new StringBuilder();
        sb.AppendLine("--- Cognition Timeline ---");

        foreach (var e in GetTimeline())
        {
            sb.AppendLine($"[{e.Timestamp:u}] [{e.EventType}] {e.Description}");
            foreach (var detail in e.Details)
            {
                sb.AppendLine($"  {detail.Key}: {detail.Value}");
            }
        }

        return sb.ToString();
    }
}
