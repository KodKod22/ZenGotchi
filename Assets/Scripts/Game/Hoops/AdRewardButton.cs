using TMPro;
using UnityEngine;
using UnityEngine.UI;

// AdRewardButton.cs: "Watch ad +10" on the window after a won level. Pays once per window.
public class AdRewardButton : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] TMP_Text label;
    [SerializeField] TMP_Text coinsLabel;    // the "+15" on the window
    [SerializeField] CoinCounter hudCoins;

    int levelCoins;
    bool paid;

    static int Reward => Services.Config.Economy.adReward;

    public void Offer(bool won, int coins)
    {
        levelCoins = coins;
        paid = false;
        label.text = $"Watch ad +{Reward}";
        button.interactable = false;         // Update turns it on when an ad is ready
        gameObject.SetActive(won);
    }

    void Update() => button.interactable = !paid && Services.Ads.IsRewardedReady;

    public void Watch()                      // On Click () → AdRewardButton.Watch
    {
        button.interactable = false;
        Services.Ads.ShowRewarded(GiveReward);
    }

    void GiveReward()                        // only from the SDK's reward callback
    {
        Services.Save.SetInt("coins", Services.Save.GetInt("coins") + Reward);
        _ = Services.Save.PushAsync();
        if (this == null) return;            // the player already left this screen
        paid = true;
        coinsLabel.text = "+" + (levelCoins + Reward);
        hudCoins.Show();
    }
}
