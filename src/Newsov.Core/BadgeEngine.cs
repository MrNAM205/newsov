using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Newsov.Core;

public class BadgeEngine
{
    private readonly List<Badge> _badges = new();

    public BadgeEngine()
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();

        var badgesPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "config", "badge_engine.yaml");
        if (!File.Exists(badgesPath))
        {
            badgesPath = Path.Combine(Directory.GetCurrentDirectory(), "config", "badge_engine.yaml");
        }

        if (File.Exists(badgesPath))
        {
            var yaml = File.ReadAllText(badgesPath);
            var badgesWrapper = deserializer.Deserialize<BadgesWrapper>(yaml);
            if (badgesWrapper?.Badges != null)
            {
                _badges.AddRange(badgesWrapper.Badges);
            }
        }
    }

    public IEnumerable<Badge> GetEarnedBadges(IEnumerable<string> completedFlows)
    {
        return _badges.Where(badge => completedFlows.Contains(badge.TriggerFlow, StringComparer.OrdinalIgnoreCase));
    }

    private class BadgesWrapper
    {
        public List<Badge>? Badges { get; set; }
    }
}
