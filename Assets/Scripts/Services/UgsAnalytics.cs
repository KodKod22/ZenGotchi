using Unity.Services.Analytics;
using UnityEngine;

// UgsAnalytics.cs: sends the events to UGS (development). Also logs each one, so you can follow it in the Console.
public class UgsAnalytics : IAnalyticsService
{
    static void Send(Unity.Services.Analytics.Event e, string log)
    {
        AnalyticsService.Instance.RecordEvent(e);   // queued; the SDK sends a batch about every 60 s
        Debug.Log("Analytics: " + log);
    }

    public void LevelStarted(int level, int attempt) =>
        Send(new LevelStartedEvent { LevelIndex = level, Attempt = attempt },
             $"level_started level {level}, try {attempt}");

    public void LevelCompleted(int level, bool won, int stars, int hits, int secondsLeft, int attempt) =>
        Send(new LevelCompletedEvent { LevelIndex = level, Result = won ? "won" : "lost", Stars = stars,
                                       Hits = hits, SecondsLeft = secondsLeft, Attempt = attempt },
             $"level_completed level {level}, {(won ? "won" : "lost")}, {stars} stars, {hits} hits, {secondsLeft} s left, try {attempt}");

    public void LevelQuit(int level, int hits, int secondsLeft, int attempt) =>
        Send(new LevelQuitEvent { LevelIndex = level, Hits = hits, SecondsLeft = secondsLeft, Attempt = attempt },
             $"level_quit level {level}, {hits} hits, {secondsLeft} s left, try {attempt}");

    public void LevelPaused(int level, int secondsLeft, int attempt) =>
        Send(new LevelPausedEvent { LevelIndex = level, SecondsLeft = secondsLeft, Attempt = attempt },
             $"level_paused level {level}, {secondsLeft} s left, try {attempt}");

    public void ItemBought(string itemId, int price, int coinsLeft) =>
        Send(new ItemBoughtEvent { ItemId = itemId, Price = price, CoinsLeft = coinsLeft },
             $"item_bought {itemId} for {price}, {coinsLeft} left");

    public void ConfigAssigned(string assignmentId, int cakePrice) =>
        Send(new ConfigAssignedEvent { AssignmentId = assignmentId, CakePrice = cakePrice },
             $"config_assigned {assignmentId}, cake {cakePrice}");

    public void StudyScheduleSet(int studyDays, int hoursPerWeek) =>
        Send(new StudyScheduleSetEvent { StudyDays = studyDays, HoursPerWeek = hoursPerWeek },
             $"study_schedule_set {studyDays} days, {hoursPerWeek} h");

    public void StudySessionEnded(int minutes, int coins, bool completed) =>
        Send(new StudySessionEndedEvent { Minutes = minutes, Coins = coins, Result = completed ? "completed" : "broken" },
             $"study_session_ended {minutes} min, {coins} coins, {(completed ? "completed" : "broken")}");
}
