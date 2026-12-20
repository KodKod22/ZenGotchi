using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// HoopsGame.cs: runs one Hoops level: clock, shots, hits, stars, reward, next level.
public class HoopsGame : MonoBehaviour
{
    [SerializeField] BallThrower ball;
    [SerializeField] HoopMover hoop;
    [SerializeField] GameObject swipeArrow;
    [SerializeField] TMP_Text shotsLabel;
    [SerializeField] TMP_Text timeLabel;
    [SerializeField] TMP_Text hitsLabel;
    [SerializeField] LevelResultPanel resultPanel;
    [SerializeField] ReminderQuestion reminderQuestion;
    [SerializeField] GameObject pausePanel;
    [SerializeField] TMP_Text pauseLevelLabel;          // "Level 2" on the pause window

    HoopsConfig Hoops => Services.Config.Hoops;
    int level, shotsLeft, hits;
    float elapsed;
    bool inFlight, over, paused;
    int attempt;                                      // which try of this level (saved per level)
    string AttemptKey => "hoops_attempts_" + level;   // hoops_attempts_0, _1, _2

    void Start()
    {
        level = HoopsProgress.Selected >= 0 ? HoopsProgress.Selected : HoopsProgress.Unlocked;
        level = Mathf.Clamp(level, 0, Hoops.levels.Length - 1);
        shotsLeft = Hoops.shotsPerLevel;
        hoop.Begin(Hoops.levels[level].hoopSpeed);

        ball.Thrown += OnThrown;
        ball.Landed += OnLanded;
        ball.CanThrow = true;
        Show();

        attempt = Services.Save.GetInt(AttemptKey) + 1;
        Services.Save.SetInt(AttemptKey, attempt);
        Services.Analytics.LevelStarted(level + 1, attempt);
    }

    void OnDestroy()
    {
        ball.Thrown -= OnThrown;
        ball.Landed -= OnLanded;
    }

    void Update()
    {
        if (over) return;
        elapsed += Time.deltaTime;
        hoop.Tick(elapsed, Time.deltaTime);
        if (elapsed >= Hoops.levelSeconds && !inFlight) End();   // time is up, no ball in the air
        Show();
    }

    void OnThrown()
    {
        shotsLeft--;
        inFlight = true;
    }

    void OnLanded(bool hit)
    {
        inFlight = false;
        if (hit)
        {
            hits++;
            Services.Haptics.Play(Haptic.Hit);   // a basket. A miss plays nothing: it already feels bad
        }
        bool reachedTarget = hits >= Hoops.levels[level].targetHits;
        if (reachedTarget || shotsLeft == 0 || elapsed >= Hoops.levelSeconds) End();
        else ball.CanThrow = true;
    }

    void End()
    {
        over = true;
        ball.CanThrow = false;
        int secondsShown = Mathf.CeilToInt(Mathf.Max(0f, Hoops.levelSeconds - elapsed));   // what the clock shows
        int stars = Hoops.Stars(level, hits, secondsShown);
        Services.Analytics.LevelCompleted(level + 1, stars > 0, stars, hits, secondsShown, attempt);
        if (stars > 0) Services.Haptics.Play(Haptic.Win);
        int newStars = HoopsProgress.Record(level, stars, Hoops.levels.Length);
        int reward = newStars * Services.Config.Economy.coinsPerStar;   // coins only for stars you didn't have yet
        if (reward > 0) Services.Save.SetInt("coins", Services.Save.GetInt("coins") + reward);
        _ = Services.Save.PushAsync();                                   // checkpoint: level complete

        Debug.Log($"Hoops: level {level + 1}, hits {hits}, stars {stars}");
        Show();                                 // update the HUD (the last basket) before the window covers it
        resultPanel.Show(level + 1, stars > 0, stars, reward);   // level is 0-based, players count from 1
        if (stars > 0) reminderQuestion.AskIfNeeded();           // a good moment: the player just won
    }

    // The HUD Home button: leave the level before it ends.
    public void Quit() => LeaveTo("Home");

    // The HUD Pause button
    public void Pause()
    {
        if (over || paused) return;
        Freeze();
        Services.Analytics.LevelPaused(level + 1, SecondsLeft(), attempt);
    }

    // A call, Home or the notification shade: freeze now, so the player comes back to the
    // pause window. No level_paused event: the player didn't choose to pause.
    void OnApplicationFocus(bool hasFocus) { if (!hasFocus) Freeze(); }
    void OnApplicationPause(bool appPaused) { if (appPaused) Freeze(); }

    void Freeze()
    {
        if (over || paused) return;
        paused = true;
        Time.timeScale = 0f;                     // freezes the clock, the ball and the hoop
        ball.enabled = false;                    // no swipes behind the window
        pauseLevelLabel.text = $"Level {level + 1}";
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        ball.enabled = true;
        pausePanel.SetActive(false);
    }

    public void RetryFromPause() => LeaveTo("Hoops");   // same level again (HoopsProgress.Selected stays)
    public void MapFromPause()   => LeaveTo("Map");

    // Leaving before the end counts as a quit (level_quit)
    void LeaveTo(string scene)
    {
        Time.timeScale = 1f;
        if (!over)
        {
            over = true;
            ball.CanThrow = false;
            Services.Analytics.LevelQuit(level + 1, hits, SecondsLeft(), attempt);
        }
        SceneManager.LoadScene(scene);
    }

    int SecondsLeft() => Mathf.CeilToInt(Mathf.Max(0f, Hoops.levelSeconds - elapsed));

    void OnDisable() => Time.timeScale = 1f;   // never leave the game frozen

    int shownShots = -1, shownHits = -1, shownSeconds = -1;   // last values on screen

    // Writes a label only when its value changed: no new strings every frame.
    void Show()
    {
        int seconds = Mathf.CeilToInt(Mathf.Max(0f, Hoops.levelSeconds - elapsed));

        if (shotsLeft != shownShots) { shownShots = shotsLeft; shotsLabel.text = shotsLeft.ToString(); }
        if (hits != shownHits) { shownHits = hits; hitsLabel.text = $"{hits}/{Hoops.levels[level].targetHits}"; }
        if (seconds != shownSeconds) { shownSeconds = seconds; timeLabel.text = seconds.ToString(); }

        if (swipeArrow.activeSelf != ball.CanThrow) swipeArrow.SetActive(ball.CanThrow);
    }
}