using System;
using UnityEngine;

// ReminderQuestion.cs: our own question after a win, before Android's dialog. Android lets us ask only twice.
public class ReminderQuestion : MonoBehaviour
{
    const string AskAfterKey = "reminderAskAfter";
    const int DaysToWait = 3;

    [SerializeField] GameObject window;

    static int Today => (int)(DateTime.Now - new DateTime(2026, 1, 1)).TotalDays;

    public void AskIfNeeded()
    {
        if (Services.Settings.RemindersChosen) return;                        // on, or turned off in Settings
        if (Today < Services.Save.GetInt(AskAfterKey)) return;                // said Not now lately
        if (!Services.Sessions.TryGetNext(DateTime.Now, out _)) return;       // no study times to remind about
        window.SetActive(true);
    }

    public async void Yes()                  // On Click () → ReminderQuestion.Yes
    {
        window.SetActive(false);
        if (await Services.Notifications.AskAsync()) Services.Settings.RemindersOn = true;
        else Wait();
    }

    public void NotNow()                     // On Click () → ReminderQuestion.NotNow
    {
        window.SetActive(false);
        Wait();
    }

    void Wait() => Services.Save.SetInt(AskAfterKey, Today + DaysToWait);
}
