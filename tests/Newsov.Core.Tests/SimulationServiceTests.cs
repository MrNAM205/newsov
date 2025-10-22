using Newsov.Core.Simulation;

namespace Newsov.Core.Tests;

[TestClass]
public class SimulationServiceTests
{
    [TestMethod]
    public void ListScenarios_ReturnsAtLeastOne()
    {
        var sim = new Newsov.Core.Simulation.SimulationService();
        var list = sim.ListScenarios();
        Assert.IsTrue(list.Any());
    }

    [TestMethod]
    public void Run_IrsAudit_WithTaxParser_ReturnsFlagged()
    {
        var sim = new Newsov.Core.Simulation.SimulationService();
        var req = new Newsov.Core.Simulation.SimulationRequest("irs-audit", new List<string>{"tax_parser"}, null);
        var res = sim.Run(req);
        Assert.IsTrue(res.Timeline.Any(t => t.Action == "flag"));
    }
}
