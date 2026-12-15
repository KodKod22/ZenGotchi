// IAnalyticsService.cs: the one door to analytics. Screens call this, never the SDK.
public interface IAnalyticsService
{
    void LevelStarted(int level, int attempt);
    void LevelCompleted(int level, bool won, int stars, int hits, int secondsLeft, int attempt);
    void LevelQuit(int level, int hits, int secondsLeft, int attempt);
    void LevelPaused(int level, int secondsLeft, int attempt);
    void ItemBought(string itemId, int price, int coinsLeft);
    void ConfigAssigned(string assignmentId, int cakePrice);

    // Planned (EVENTS.md): the study-time system is not built yet
    void StudyScheduleSet(int studyDays, int hoursPerWeek);
    void StudySessionEnded(int minutes, int coins, bool completed);
}
