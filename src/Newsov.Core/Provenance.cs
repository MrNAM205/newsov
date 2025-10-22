namespace Newsov.Core;

/// <summary>
/// Represents provenance information for a piece of data.
/// </summary>
/// <param name="Source">The origin of the data (e.g., a file path, a URL).</param>
/// <param name="TimestampUtc">The UTC timestamp of when the data was ingested.</param>
public record Provenance(string Source, DateTime TimestampUtc);
