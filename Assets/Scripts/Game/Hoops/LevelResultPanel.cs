using TMPro;
using UnityEngine;
using UnityEngine.UI;

// LevelResultPanel.cs: the window at the end of a Hoops level: won or lost, stars, coins earned.
// On the ResultPanel over the Hoops canvas. Its buttons call ScreenFlow (Home, or Hoops again).
public class LevelResultPanel : MonoBehaviour
{
    [SerializeField] TMP_Text title;
    [SerializeField] Image[] stars;            // three star images, left to right
    [SerializeField] Sprite starOn;
    [SerializeField] Sprite starOff;
    [SerializeField] TMP_Text coinsLabel;
    [SerializeField] GameObject nextButton;    // shown when the level was won
    [SerializeField] GameObject retryButton;   // shown when it was lost
    [SerializeField] AdRewardButton adButton;  // shown when the level was won

    public void Show(int levelNumber, bool won, int starCount, int coins)
    {
        title.text = won ? $"Level {levelNumber} complete!" : $"Level {levelNumber}: try again";
        for (int i = 0; i < stars.Length; i++)
            stars[i].sprite = i < starCount ? starOn : starOff;
        coinsLabel.text = "+" + coins;
        nextButton.SetActive(won);
        retryButton.SetActive(!won);
        adButton.Offer(won, coins);
        gameObject.SetActive(true);
    }
}
