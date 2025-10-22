using System.IO;
using Microsoft.Extensions.Configuration;
using Moq;
using Newsov.Core;

namespace Newsov.Core.Tests;

[TestClass]
public class FileDataProviderTests
{
    [TestMethod]
    public void ReadData_WithExistingFile_ReturnsCorrectDataItem()
    {
        // Arrange
        var tempDir = Path.GetTempPath();
        var sourceName = Path.GetRandomFileName();
        var tempFilePath = Path.Combine(tempDir, $"{sourceName}.txt");
        var fileContent = "Hello, World!";
        File.WriteAllText(tempFilePath, fileContent);

        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["DataSource:DirectoryPath"]).Returns(tempDir);

        var provider = new FileDataProvider(mockConfig.Object);

        try
        {
            // Act
            var dataItem = provider.ReadData(sourceName);

            // Assert
            Assert.IsNotNull(dataItem);
            Assert.AreEqual(fileContent, dataItem.Content);
            Assert.AreEqual(tempFilePath, dataItem.Provenance.Source);
        }
        finally
        {
            // Clean up
            if (File.Exists(tempFilePath))
            {
                File.Delete(tempFilePath);
            }
        }
    }

    [TestMethod]
    [ExpectedException(typeof(FileNotFoundException))]
    public void ReadData_WithNonExistentFile_ThrowsFileNotFoundException()
    {
        // Arrange
        var tempDir = Path.GetTempPath();
        var sourceName = Path.GetRandomFileName();
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["DataSource:DirectoryPath"]).Returns(tempDir);

        var provider = new FileDataProvider(mockConfig.Object);

        // Act
        provider.ReadData(sourceName);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Constructor_WithMissingConfiguration_ThrowsInvalidOperationException()
    {
        // Arrange
        var mockConfig = new Mock<IConfiguration>();
        // We don't set up the DataSource:DirectoryPath key

        // Act & Assert
        new FileDataProvider(mockConfig.Object);
    }
}
