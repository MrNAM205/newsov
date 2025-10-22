namespace Newsov.Core;

public record SovereignSignal
{
    public List<Badge> Badges { get; init; } = new();
    public List<string> ActiveOverlays { get; init; } = new();
    public List<string> CompletedRemedyFlows { get; init; } = new();
}
