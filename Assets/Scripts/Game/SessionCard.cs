using System;
using TMPro;
using UnityEngine;

// SessionCard.cs: the card under the bars on Home: when is the next study session?
public class SessionCard : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    float nextShow;

    void Update()
    {
        if (Time.unscaledTime < nextShow) return;
        nextShow = Time.unscaledTime + 1f;                // once a second is enough
        label.text = Text(DateTime.Now);
    }

    static string Text(DateTime now)
    {
        if (!Services.Sessions.TryGetNext(now, out var s)) return "Set your study times";
        if (now >= s.start) return "Study time! Close the app";
        int minutes = (int)Math.Ceiling((s.start - now).TotalMinutes);
        int d = minutes / 1440, h = minutes / 60 % 24, m = minutes % 60;
        return d > 0 ? $"Next session in {d}d {h:00}:{m:00}" : $"Next session in {h:00}:{m:00}";
    }
}
