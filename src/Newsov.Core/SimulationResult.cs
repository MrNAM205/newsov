using Newsov.Core.Conflicts;

namespace Newsov.Core;

public record SimulationResult
{
    public ParsedResult ParsedResult { get; init; } = new("", new List<string>(), new List<string>(), new List<string>());
    public List<ConflictReport> Conflicts { get; init; } = new();
    public IEnumerable<RemedyFlow> SuggestedFlows { get; init; } = new List<RemedyFlow>();
}
