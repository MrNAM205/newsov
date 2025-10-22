namespace Newsov.Core;

/// <summary>
/// A sovereign cognition engine that reflects, questions, and rewrites information.
/// </summary>
public class VerobrixService : IVerobrixService
{
    // A simple, non-exhaustive list for demonstration.
    private static readonly List<string> Cliches = new()
    {
        "at the end of the day",
        "think outside the box",
        "synergy",
        "low-hanging fruit",
        "win-win situation"
    };

    // A simple, non-exhaustive list for demonstration.
    private static readonly List<string> PrescriptiveWords = new()
    {
        "should",
        "must",
        "ought to",
        "have to",
        "always",
        "never"
    };

    /// <summary>
    /// Analyzes a given text for prescriptive language, cliches, and other patterns.
    /// </summary>
    /// <param name="text">The text to analyze.</param>
    /// <returns>An AnalysisResult containing the findings.</returns>
    public AnalysisResult Analyze(string text)
    {
        var detectedCliches = Cliches.Where(c => text.Contains(c, StringComparison.OrdinalIgnoreCase)).ToList();
        var detectedPrescriptive = PrescriptiveWords.Where(p => text.Contains(p, StringComparison.OrdinalIgnoreCase)).ToList();

        return new AnalysisResult(
            OriginalContent: text,
            DetectedPrescriptiveLanguage: detectedPrescriptive,
            DetectedCliches: detectedCliches
        );
    }
}
