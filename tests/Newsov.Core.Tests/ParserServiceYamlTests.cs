using Newsov.Core;

namespace Newsov.Core.Tests;

[TestClass]
public class ParserServiceYamlTests
{
    [TestMethod]
    public void Parse_WithConfigOverlay_AppliesOverlayFromYaml()
    {
        // Arrange
        var parser = new ParserService();
        var content = "This text mentions SSN and needs review.";

        // Act
        var result = parser.Parse(content, explainMode: true);

        // Assert - overlays.yaml contains an entry that maps SSN -> "via David Straight"
        Assert.IsTrue(result.SourceOverlays.Contains("via David Straight") || result.JurisdictionalTags.Contains("Legal (Statutory)"));
    }
}
