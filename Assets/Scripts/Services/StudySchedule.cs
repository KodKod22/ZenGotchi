using System;

// StudySchedule.cs: up to three study sessions a day. Each is saved as one int: from * 10000 + to, in minutes.
public class StudySchedule : IStudySchedule
{
    const int DayMinutes = 1440;
    readonly ISaveService save;

    public StudySchedule(ISaveService save) => this.save = save;

    public int Slots => 3;

    static string Key(DayOfWeek day, int slot) => $"study{(int)day}Slot{slot}";

    public bool TryGet(DayOfWeek day, int slot, out int from, out int to)
    {
        int value = save.GetInt(Key(day, slot));
        from = value / 10000;
        to = value % 10000;
        return value != 0;
    }

    public bool TrySet(DayOfWeek day, int slot, int from, int to)
    {
        if (from == to) return false;
        if (to < from) to += DayMinutes;                  // 23:00 to 02:00 ends on the next day
        for (int i = 0; i < Slots; i++)
            if (i != slot && TryGet(day, i, out int f, out int t) && from < t && f < to) return false;
        save.SetInt(Key(day, slot), from * 10000 + to);
        return true;
    }

    public void Clear(DayOfWeek day, int slot) => save.SetInt(Key(day, slot), 0);

    public void CopyToAllDays(DayOfWeek day)
    {
        for (int d = 0; d < 7; d++)
            if (d != (int)day)
                for (int i = 0; i < Slots; i++)
                    save.SetInt(Key((DayOfWeek)d, i), save.GetInt(Key(day, i)));
    }

    public int MinutesOn(DayOfWeek day)
    {
        int total = 0;
        for (int i = 0; i < Slots; i++) if (TryGet(day, i, out int from, out int to)) total += to - from;
        return total;
    }

    public bool TryGetNext(DateTime now, out StudySession session)
    {
        session = default;
        bool found = false;
        for (int ahead = -1; ahead <= 7; ahead++)         // -1: yesterday's session may end after midnight
        {
            DateTime date = now.Date.AddDays(ahead);
            for (int i = 0; i < Slots; i++)
            {
                if (!TryGet(date.DayOfWeek, i, out int from, out int to)) continue;
                DateTime start = date.AddMinutes(from), end = date.AddMinutes(to);
                if (end <= now || (found && start >= session.start)) continue;
                session = new StudySession { start = start, end = end };
                found = true;
            }
        }
        return found;
    }
}
