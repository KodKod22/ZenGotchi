using UnityEngine;

// DebugAnalytics.cs: used when UGS is offline. Logs the event, sends nothing.
public class DebugAnalytics : IAnalyticsService
{
    static void Log(string s) => Debug.Log("Analytics (offline, not sent): " + s);

    public void LevelStarted(int level, int attempt) => Log($"level_started {level}, try {attempt}");
    public void LevelCompleted(int level, bool won, int stars, int hits, int secondsLeft, int attempt) =>
        Log($"level_completed {level}, {(won ? "won" : "lost")}, {stars} stars, {hits} hits, {secondsLeft} s, try {attempt}");
    public void LevelQuit(int level, int hits, int secondsLeft, int attempt) => Log($"level_quit {level}, {hits} hits, {secondsLeft} s, try {attempt}");
    public void LevelPaused(int level, int secondsLeft, int attempt) => Log($"level_paused {level}, {secondsLeft} s, try {attempt}");
    public void ItemBought(string itemId, int price, int coinsLeft) => Log($"item_bought {itemId}, {price}, {coinsLeft} left");
    public void ConfigAssigned(string assignmentId, int cakePrice) => Log($"config_assigned {assignmentId}, cake {cakePrice}");
    public void StudyScheduleSet(int studyDays, int hoursPerWeek) => Log($"study_schedule_set {studyDays}, {hoursPerWeek}");
    public void StudySessionEnded(int minutes, int coins, bool completed) => Log($"study_session_ended {minutes}, {coins}, {completed}");
}
