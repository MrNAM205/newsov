using System.IO;
using Microsoft.Extensions.Configuration;

namespace Newsov.Core;

/// <summary>
/// An implementation of IDataProvider that reads data from the local file system.
/// </summary>
public class FileDataProvider : IDataProvider
{
    private readonly string _directoryPath;

    public FileDataProvider(IConfiguration configuration)
    {
        _directoryPath = configuration["DataSource:DirectoryPath"] ?? throw new InvalidOperationException("Directory path not configured.");
    }

    /// <param name="source">The name of the data file (without extension).</param>
    /// <returns>A DataItem containing the file's content and provenance.</returns>
    /// <exception cref="FileNotFoundException">Thrown if the file does not exist.</exception>
    public DataItem ReadData(string source)
    {
        var filePath = Path.Combine(_directoryPath, $"{source}.txt");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("File not found.", filePath);
        }
        var content = File.ReadAllText(filePath);
        var provenance = ProvenanceService.Create(filePath);
        return new DataItem(content, provenance);
    }
}
