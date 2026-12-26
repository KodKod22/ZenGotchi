using System;
using UnityEngine;

// DummyAdsService.cs: used in the Editor. No SDK: pays after a short wait.
public class DummyAdsService : MonoBehaviour, IAdsService
{
    Action reward;

    public bool IsRewardedReady => reward == null;
    public void Initialize() => Debug.Log("Ads: dummy ready");

    public void ShowRewarded(Action onReward)
    {
        if (!IsRewardedReady) return;
        reward = onReward;
        Invoke(nameof(Pay), 2f);
    }

    void Pay()
    {
        var paid = reward;
        reward = null;
        paid?.Invoke();
    }
}
