namespace Newsov.Core;

/// <summary>
/// A service for creating provenance records.
/// </summary>
public static class ProvenanceService
{
    /// <summary>
    /// Creates a new Provenance record for a given source.
    /// </summary>
    /// <param name="source">The data source.</param>
    /// <returns>A new Provenance record with the current UTC timestamp.</returns>
    public static Provenance Create(string source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            throw new ArgumentException("Source cannot be null or whitespace.", nameof(source));
        }
        return new Provenance(source, DateTime.UtcNow);
    }
}
