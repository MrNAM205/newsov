using Newsov.Core;

namespace Newsov.Core.Tests;

[TestClass]
public class ProvenanceServiceTests
{
    [TestMethod]
    public void Create_WithValidSource_ReturnsProvenanceWithSameSource()
    {
        // Arrange
        var source = "test-source";

        // Act
        var provenance = ProvenanceService.Create(source);

        // Assert
        Assert.AreEqual(source, provenance.Source);
    }

    [TestMethod]
    public void Create_WithValidSource_ReturnsProvenanceWithRecentTimestamp()
    {
        // Arrange
        var source = "test-source";
        var before = DateTime.UtcNow;

        // Act
        var provenance = ProvenanceService.Create(source);

        // Assert
        var after = DateTime.UtcNow;
        Assert.IsTrue(provenance.TimestampUtc >= before && provenance.TimestampUtc <= after);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Create_WithNullSource_ThrowsArgumentException()
    {
        // Act
        ProvenanceService.Create(null!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Create_WithEmptySource_ThrowsArgumentException()
    {
        // Act
        ProvenanceService.Create("");
    }
}
