// IHapticsService.cs: short taps the player can feel. Screens say what happened, not which effect to play.

// Weakest first: when two happen in the same frame, the stronger one wins.
public enum Haptic { Tap, Hit, Buy, Win }

public interface IHapticsService
{
    void Play(Haptic kind);          // plays only if VibrationOn in Settings
}
