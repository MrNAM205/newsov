namespace Newsov.Core;

public class OnboardingState
{
    public int CurrentStep { get; set; }
    public List<string> SelectedOverlays { get; set; } = new();
    public List<string> CompletedRites { get; set; } = new();
}
