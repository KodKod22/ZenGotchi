// HoopsProgress.cs: Hoops progress in the save, in one place (Map and HoopsGame both use it).
public static class HoopsProgress
{
    const string UnlockedKey = "hoops_level";                 // same key as before: highest unlocked level (0-based)
    static string BestKey(int level) => "hoops_best_stars_" + level;

    public static int Selected = -1;                          // chosen on the Map; -1 = none (Play pressed in the Hoops scene)

    public static int Unlocked => Services.Save.GetInt(UnlockedKey);
    public static int BestStars(int level) => Services.Save.GetInt(BestKey(level));

    // After a level: keeps the best stars, opens the next level on a win. Returns the NEW stars (pays coins only for those).
    public static int Record(int level, int stars, int levelCount)
    {
        int newStars = System.Math.Max(0, stars - BestStars(level));
        if (newStars > 0) Services.Save.SetInt(BestKey(level), stars);
        if (stars > 0 && level == Unlocked && level < levelCount - 1) Services.Save.SetInt(UnlockedKey, level + 1);
        return newStars;
    }
}
