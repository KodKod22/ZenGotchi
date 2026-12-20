using System;
using System.Threading.Tasks;

// INotificationService.cs: one reminder, when the study time ends.
public interface INotificationService
{
    Task<bool> AskAsync();                   // the system permission (Android 13+). true = allowed
    void ScheduleStudyEnd(DateTime end);     // replaces the reminder before it
    void CancelAll();
}
