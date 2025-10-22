namespace Newsov.Core;

public class OnboardingService
{
    private readonly OnboardingState _onboardingState = new();
    private readonly BadgeEngine _badgeEngine;
    private readonly ParserService _parserService;

    public OnboardingService(BadgeEngine badgeEngine, ParserService parserService)
    {
        _badgeEngine = badgeEngine;
        _parserService = parserService;
    }

    public int GetCurrentStep()
    {
        return _onboardingState.CurrentStep;
    }

    public void CompleteStep(string rite)
    {
        _onboardingState.CurrentStep++;
        _onboardingState.CompletedRites.Add(rite);
    }

    public void SelectOverlay(string overlayName)
    {
        if (!_onboardingState.SelectedOverlays.Contains(overlayName))
        {
            _onboardingState.SelectedOverlays.Add(overlayName);
        }
    }

    public OnboardingState GetOnboardingState()
    {
        return _onboardingState;
    }

    public IEnumerable<Badge> GetEarnedBadges()
    {
        return _badgeEngine.GetEarnedBadges(_onboardingState.CompletedRites);
    }

    public List<OverlayDefinition> GetAvailableOverlays()
    {
        return _parserService.Overlays;
    }
}
