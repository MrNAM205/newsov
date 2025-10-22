using Newsov.Core.Conflicts;

namespace Newsov.Core;

public class SimulationService
{
    private readonly ParserService _parserService;
    private readonly RemedyFlowEngine _remedyFlowEngine;
    private readonly OverlayConflictResolver _conflictResolver;

    public SimulationService(ParserService parserService, RemedyFlowEngine remedyFlowEngine, OverlayConflictResolver conflictResolver)
    {
        _parserService = parserService;
        _remedyFlowEngine = remedyFlowEngine;
        _conflictResolver = conflictResolver;
    }

    public SimulationResult RunSimulation(SimulationScenario scenario, List<string> selectedOverlayNames)
    {
        var selectedOverlays = _parserService.Overlays.Where(o => selectedOverlayNames.Contains(o.Name)).ToList();

        var parsedResult = _parserService.Parse(scenario.InitialContent);
        var conflicts = _conflictResolver.DetectConflicts(scenario.InitialContent, selectedOverlays);
        var suggestedFlows = _remedyFlowEngine.GetMatchingFlows(parsedResult);

        return new SimulationResult
        {
            ParsedResult = parsedResult,
            Conflicts = conflicts,
            SuggestedFlows = suggestedFlows
        };
    }
}
