#if UNITY_ANDROID
using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using UnityEngine;

// AdMobAdsService.cs: the only file that knows Google. Test ads only.
// Google's events arrive on another thread: they wait in the queue, and Update runs them.
public class AdMobAdsService : MonoBehaviour, IAdsService
{
    const string Unit = "ca-app-pub-3940256099942544/5224354917";   // Google's test rewarded unit

    readonly ConcurrentQueue<Action> queue = new();
    RewardedAd rewarded;
    int retries;
    bool started, loading, showing;

    public bool IsRewardedReady => !showing && rewarded != null && rewarded.CanShowAd();

    public void Initialize() => MobileAds.Initialize(_ => queue.Enqueue(() =>
    {
        started = true;
        LoadRewarded();
    }));

    void Update()
    {
        while (queue.TryDequeue(out var action)) action();
    }

    void LoadRewarded()
    {
        if (loading || showing) return;
        CancelInvoke(nameof(LoadRewarded));
        loading = true;
        rewarded?.Destroy();                 // an old ad leaks memory
        rewarded = null;
        RewardedAd.Load(Unit, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
            queue.Enqueue(() => OnLoaded(ad, error)));
    }

    void OnLoaded(RewardedAd ad, LoadAdError error)
    {
        loading = false;
        if (error != null || ad == null)
        {
            Debug.LogWarning("Rewarded ad failed to load: " + error);
            if (retries++ < 3) Invoke(nameof(LoadRewarded), 30f);   // a few slow retries, then stop
            return;
        }
        retries = 0;
        rewarded = ad;
        ad.OnAdFullScreenContentClosed += () => queue.Enqueue(OnFinished);
        ad.OnAdFullScreenContentFailed += (AdError e) => queue.Enqueue(OnFinished);
        Debug.Log("Rewarded ad loaded.");
    }

    public void ShowRewarded(Action onReward)
    {
        if (!IsRewardedReady) return;
        showing = true;
        rewarded.Show((Reward r) => queue.Enqueue(onReward));
    }

    void OnFinished()                        // closed, or failed to open: each ad shows once
    {
        showing = false;
        LoadRewarded();
    }

    // Back in the game, maybe with internet now: try again
    void OnApplicationPause(bool paused)
    {
        if (paused || !started || showing || IsRewardedReady) return;
        retries = 0;
        LoadRewarded();
    }
}
#endif
