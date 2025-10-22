namespace Newsov.Core;

/// <summary>
/// Represents a piece of data and its provenance.
/// </summary>
/// <param name="Content">The actual data content.</param>
/// <param name="Provenance">The provenance information for the content.</param>
public record DataItem(string Content, Provenance Provenance);
