using System;

// StudySessions.cs: no code runs in the background. Leaving saves the next session, returning compares the times.
public class StudySessions : IStudySessions
{
    const string FromKey = "studyAwayFrom", EndKey = "studyAwayEnd", BrokenKey = "studyBrokenUntil";

    readonly ISaveService save;
    readonly IStudySchedule schedule;
    readonly IConfigService config;
    StudyResult? result;

    public event Action Returned;

    public StudySessions(ISaveService save, IStudySchedule schedule, IConfigService config)
    {
        this.save = save;
        this.schedule = schedule;
        this.config = config;
    }

    public bool TryGetNext(DateTime now, out StudySession session)
    {
        DateTime broken = FromInt(save.GetInt(BrokenKey));
        return schedule.TryGetNext(broken > now ? broken : now, out session);
    }

    public void Leave(DateTime now)
    {
        bool any = TryGetNext(now, out var s);
        save.SetInt(FromKey, any ? Math.Max(ToInt(now), ToInt(s.start)) : 0);   // left late: counts from now
        save.SetInt(EndKey, any ? ToInt(s.end) : 0);
    }

    public void Return(DateTime now)
    {
        int from = save.GetInt(FromKey), end = save.GetInt(EndKey), time = ToInt(now);
        if (end == 0) return;
        save.SetInt(EndKey, 0);                           // a session pays once
        if (time < from) return;                          // back before it started
        if (time < end && time - from < 20) return;       // back within 20 seconds: nothing is broken

        var r = new StudyResult { completed = time >= end, minutes = (Math.Min(time, end) - from) / 60 };
        if (r.completed)
        {
            r.coins = r.minutes * config.Economy.coinsPerStudyHour / 60;
            save.SetInt("coins", save.GetInt("coins") + r.coins);
        }
        else save.SetInt(BrokenKey, end);
        result = r;
        Returned?.Invoke();
    }

    public bool TryTakeResult(out StudyResult r)
    {
        r = result.GetValueOrDefault();
        bool any = result.HasValue;
        result = null;
        return any;
    }

    // Times are saved as seconds, because the save keeps ints
    static int ToInt(DateTime t) => (int)new DateTimeOffset(t).ToUnixTimeSeconds();
    static DateTime FromInt(int s) => DateTimeOffset.FromUnixTimeSeconds(s).LocalDateTime;
}
