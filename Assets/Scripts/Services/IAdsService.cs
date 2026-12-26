using System;

// IAdsService.cs: screens ask this. They never call Google.
public interface IAdsService
{
    bool IsRewardedReady { get; }
    void Initialize();
    void ShowRewarded(Action onReward);      // onReward runs only if the player earned it
}
