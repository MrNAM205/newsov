namespace Newsov.Core;

/// <summary>
/// Defines a contract for a provider that reads data from a source.
/// </summary>
public interface IDataProvider
{
    /// <summary>
    /// Reads data from the specified source.
    /// </summary>
    /// <param name="source">The identifier for the data source (e.g., a file path or URL).</param>
    /// <returns>A DataItem containing the content and its provenance.</returns>
    DataItem ReadData(string source);
}
