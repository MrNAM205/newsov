namespace Newsov.Core;

/// <summary>
/// Holds the results of a Verobrix content analysis.
/// </summary>
public record AnalysisResult(
    string OriginalContent,
    List<string> DetectedPrescriptiveLanguage,
    List<string> DetectedCliches
);
