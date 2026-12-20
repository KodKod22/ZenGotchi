using System;
using UnityEngine;

// AppLifecycle.cs: what the app does when Android interrupts it.
// Bootstrap adds it to its own object (DontDestroyOnLoad) once the services are ready.
// Android can kill the game in the background without a message, so we save on the way out.
public class AppLifecycle : MonoBehaviour
{
    void Awake() => Back();                  // started again: maybe after a kill in the background

    // The notification shade, a dialog, the keyboard: maybe the start of leaving
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) Services.Save.SaveNow();
    }

    // Home, a call, another app: the last message we can count on
    void OnApplicationPause(bool paused)
    {
        if (!paused) { Back(); return; }
        Services.Sessions.Leave(DateTime.Now);
        if (Services.Sessions.TryGetNext(DateTime.Now, out var s)) Services.Notifications.ScheduleStudyEnd(s.end);
        else Services.Notifications.CancelAll();
        Services.Save.SaveNow();             // the phone first: no network needed
        _ = Services.Save.PushAsync();       // then the cloud, if there is time
    }

    static void Back()
    {
        Services.Notifications.CancelAll();  // the player is back: the reminder isn't true anymore
        Services.Sessions.Return(DateTime.Now);
        _ = Services.Save.PushAsync();
    }
}
