namespace Newsov.Core.Simulation;

public record Scenario(string Id, string Name, string Description, List<string> Documents, List<string> InitialTags);

public record SimulationRequest(string ScenarioId, List<string> OverlayIds, Dictionary<string, object>? Options);

public record TimelineEntry(DateTime TimestampUtc, string Actor, string Action, string Outcome);

public record SimulationResult(string ScenarioId, List<TimelineEntry> Timeline, string Summary);
