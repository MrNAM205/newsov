namespace Newsov.Core;

/// <summary>
/// Defines the contract for the Verobrix analysis engine.
/// </summary>
public interface IVerobrixService
{
    /// <summary>
    /// Analyzes a given text for prescriptive language, cliches, and other patterns.
    /// </summary>
    /// <param name="text">The text to analyze.</param>
    /// <returns>An AnalysisResult containing the findings.</returns>
    AnalysisResult Analyze(string text);
}
