using TMPro;
using UnityEngine;

// StudyResultPanel.cs: on Home: what happened to the study session while the app was closed.
public class StudyResultPanel : MonoBehaviour
{
    [SerializeField] GameObject window;
    [SerializeField] TMP_Text title, details;
    [SerializeField] CoinCounter coins;

    void Start()
    {
        Services.Sessions.Returned += Show;
        Show();                              // the game started again, or came back in another scene
    }

    void OnDestroy() => Services.Sessions.Returned -= Show;

    void Show()
    {
        if (!Services.Sessions.TryTakeResult(out var r)) return;
        title.text = r.completed ? "Study done!" : "Session broken";
        details.text = r.completed ? $"{r.minutes} minutes\n+{r.coins} coins" : "Back too early\nNo coins";
        coins.Show();
        window.SetActive(true);
        if (r.completed) Services.Haptics.Play(Haptic.Win);
    }
}
