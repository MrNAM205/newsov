using Newsov.Core;

namespace Newsov.Core.Tests;

[TestClass]
public class ParserServiceTests
{
    [TestMethod]
    public void Parse_WithSSN_IncludesLegalTagAndSuggestion()
    {
        // Arrange
        var parser = new ParserService();
        var content = "This document references SSN 123-45-6789.";

        // Act
        var result = parser.Parse(content, explainMode: true);

        // Assert
        Assert.IsTrue(result.JurisdictionalTags.Contains("Legal (Statutory)"));
        Assert.IsTrue(result.SourceOverlays.Contains("via David Straight"));
        Assert.IsTrue(result.Suggestions.Any());
    }

    [TestMethod]
    public void Parse_WithUnknownContent_ReturnsUnclassified()
    {
        // Arrange
        var parser = new ParserService();
        var content = "Random content without keywords.";

        // Act
        var result = parser.Parse(content, explainMode: false);

        // Assert
        Assert.AreEqual(1, result.JurisdictionalTags.Count);
        Assert.AreEqual("Unclassified", result.JurisdictionalTags[0]);
    }
}
