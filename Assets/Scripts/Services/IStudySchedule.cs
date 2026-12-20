using System;

// IStudySchedule.cs: the weekly study times, a few sessions a day.
public struct StudySession
{
    public DateTime start, end;
}

public interface IStudySchedule
{
    int Slots { get; }                                                  // rows per day
    bool TryGet(DayOfWeek day, int slot, out int from, out int to);     // minutes from midnight
    bool TrySet(DayOfWeek day, int slot, int from, int to);             // false: empty or overlaps another row
    void Clear(DayOfWeek day, int slot);
    void CopyToAllDays(DayOfWeek day);                                  // replaces what the other days had
    int MinutesOn(DayOfWeek day);
    bool TryGetNext(DateTime now, out StudySession session);            // the one running now, or the next one
}
