using System;

// IStudySessions.cs: turns time with the app closed into coins.
public struct StudyResult
{
    public bool completed;                   // false: came back before the end
    public int minutes, coins;
}

public interface IStudySessions
{
    bool TryGetNext(DateTime now, out StudySession session);   // skips a session that was broken
    void Leave(DateTime now);                                  // the app goes to the background
    void Return(DateTime now);                                 // the app is back, or started again
    bool TryTakeResult(out StudyResult result);                // the last result, once
    event Action Returned;                                     // there is a new result
}
