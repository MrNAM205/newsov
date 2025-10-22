using System.Text.Json;

namespace Newsov.Core.Simulation;

public class SimulationService
{
    private readonly List<Scenario> _scenarios = new();

    public SimulationService()
    {
        // Load built-in scenarios from config/scenarios if present
        try
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "config", "scenarios");
            if (Directory.Exists(path))
            {
                foreach (var file in Directory.GetFiles(path, "*.json"))
                {
                    var text = File.ReadAllText(file);
                    var s = JsonSerializer.Deserialize<Scenario>(text);
                    if (s is not null) _scenarios.Add(s);
                }
            }
            else
            {
                // default sample scenarios
                _scenarios.Add(new Scenario("irs-audit", "IRS Audit", "Simulate an IRS audit involving tax docs.", new List<string>{"W-2","1040"}, new List<string>{"Tax Document"}));
                _scenarios.Add(new Scenario("traffic-stop", "Traffic Stop", "Routine traffic stop scenario.", new List<string>{"driver-license"}, new List<string>{"Administrative"}));
            }
        }
        catch
        {
            // ignore
        }
    }

    public IEnumerable<Scenario> ListScenarios() => _scenarios;

    public SimulationResult Run(SimulationRequest req)
    {
        var scenario = _scenarios.FirstOrDefault(s => s.Id == req.ScenarioId);
        if (scenario is null)
        {
            return new SimulationResult(req.ScenarioId, new List<TimelineEntry>{ new TimelineEntry(DateTime.UtcNow, "system", "error", "scenario not found") }, "Scenario not found");
        }

        var timeline = new List<TimelineEntry>();
        timeline.Add(new TimelineEntry(DateTime.UtcNow, "system", "start", $"Started scenario {scenario.Name}"));

        // Simple deterministic rules: if overlays include 'tax_parser' and scenario is irs-audit, escalate
        if (scenario.Id == "irs-audit")
        {
            timeline.Add(new TimelineEntry(DateTime.UtcNow, "analyzer", "inspect_documents", $"Found documents: {string.Join(',', scenario.Documents)}"));
            if (req.OverlayIds.Contains("tax_parser"))
            {
                timeline.Add(new TimelineEntry(DateTime.UtcNow, "overlay:tax_parser", "flag", "Statutory presumption flagged"));
                timeline.Add(new TimelineEntry(DateTime.UtcNow, "remedy", "recommend", "Consider status correction flow"));
            }
            else
            {
                timeline.Add(new TimelineEntry(DateTime.UtcNow, "remedy", "recommend", "No special remedy suggested"));
            }
        }
        else
        {
            timeline.Add(new TimelineEntry(DateTime.UtcNow, "analyzer", "noop", "No rules matched"));
        }

        timeline.Add(new TimelineEntry(DateTime.UtcNow, "system", "finish", "Simulation completed"));

        var summary = $"Simulation of {scenario.Name} completed with {timeline.Count} steps.";
        return new SimulationResult(scenario.Id, timeline, summary);
    }
}
