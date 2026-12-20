using UnityEngine;

// AppLifecycle.cs: what the app does when Android interrupts it.
// Bootstrap adds it to its own object (DontDestroyOnLoad) once the services are ready.
// Android can kill the game in the background without a message, so we save on the way out.
public class AppLifecycle : MonoBehaviour
{
    // The notification shade, a dialog, the keyboard: maybe the start of leaving
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) Services.Save.SaveNow();
    }

    // Home, a call, another app: the last message we can count on
    void OnApplicationPause(bool paused)
    {
        if (!paused) return;
        Services.Save.SaveNow();             // the phone first: no network needed
        _ = Services.Save.PushAsync();       // then the cloud, if there is time
    }
}
