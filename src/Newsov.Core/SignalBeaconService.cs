namespace Newsov.Core;

public class SignalBeaconService
{
    private readonly OnboardingService _onboardingService;

    public SignalBeaconService(OnboardingService onboardingService)
    {
        _onboardingService = onboardingService;
    }

    public SovereignSignal GenerateSignal()
    {
        var onboardingState = _onboardingService.GetOnboardingState();
        var badges = _onboardingService.GetEarnedBadges().ToList();

        return new SovereignSignal
        {
            Badges = badges,
            ActiveOverlays = onboardingState.SelectedOverlays,
            CompletedRemedyFlows = onboardingState.CompletedRites
        };
    }
}
