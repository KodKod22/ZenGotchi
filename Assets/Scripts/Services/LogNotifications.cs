using System;
using System.Threading.Tasks;
using UnityEngine;

// LogNotifications.cs: used in the Editor. Shows in the Console when a reminder would be set.
public class LogNotifications : INotificationService
{
    public Task<bool> AskAsync() => Task.FromResult(true);

    public void ScheduleStudyEnd(DateTime end)
    {
        if (Services.Settings.RemindersOn) Debug.Log($"Reminder: study ends {end:ddd HH:mm}");
    }

    public void CancelAll() { }
}
