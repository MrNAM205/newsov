using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Newsov.Core;

public class RemedyFlowEngine
{
    private readonly List<RemedyFlow> _flows = new();

    public RemedyFlowEngine()
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();

        var flowsPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "src", "Newsov.Core", "RemedyFlows");
        if (!Directory.Exists(flowsPath))
        {
            flowsPath = Path.Combine(Directory.GetCurrentDirectory(), "src", "Newsov.Core", "RemedyFlows");
        }

        if (Directory.Exists(flowsPath))
        {
            foreach (var filePath in Directory.GetFiles(flowsPath, "*.yaml"))
            {
                var yaml = File.ReadAllText(filePath);
                var flow = deserializer.Deserialize<RemedyFlow>(yaml);
                _flows.Add(flow);
            }
        }
    }

    public IEnumerable<RemedyFlow> GetMatchingFlows(ParsedResult parsedResult)
    {
        return _flows.Where(flow => !flow.TriggerTags.Except(parsedResult.JurisdictionalTags, StringComparer.OrdinalIgnoreCase).Any());
    }
}
