using UnityEngine;

// LogHaptics.cs: used in the Editor, which has no Android Java. Shows every haptic moment in the Console.
public class LogHaptics : IHapticsService
{
    public void Play(Haptic kind)
    {
        if (Services.Settings.VibrationOn) Debug.Log("Haptic: " + kind);
    }
}
