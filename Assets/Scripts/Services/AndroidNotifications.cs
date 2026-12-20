#if UNITY_ANDROID
using System;
using System.Threading.Tasks;
using Unity.Notifications.Android;

// AndroidNotifications.cs: local notifications. Android keeps them and shows them, also after a kill.
public class AndroidNotifications : INotificationService
{
    const string Channel = "reminders";

    public AndroidNotifications() =>         // no channel = nothing shows
        AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel(
            Channel, "Study reminders", "When your study time ends", Importance.Default));

    public async Task<bool> AskAsync()
    {
        var request = new PermissionRequest();
        while (request.Status == PermissionStatus.RequestPending) await Task.Yield();
        return request.Status == PermissionStatus.Allowed;
    }

    public void ScheduleStudyEnd(DateTime end)
    {
        CancelAll();                         // never two reminders
        if (!Services.Settings.RemindersOn) return;
        AndroidNotificationCenter.SendNotification(new AndroidNotification
        {
            Title = "Study time is over!",
            Text = "Your coins are waiting for you",
            FireTime = AwakeHours(end),
            SmallIcon = "icon_0",            // Project Settings → Mobile Notifications
        }, Channel);
    }

    public void CancelAll() => AndroidNotificationCenter.CancelAllNotifications();

    // 09:00-22:00 only: a session that ends at night waits for the morning
    static DateTime AwakeHours(DateTime t) =>
        t.Hour < 9 ? t.Date.AddHours(9) :
        t.Hour >= 22 ? t.Date.AddDays(1).AddHours(9) : t;
}
#endif
