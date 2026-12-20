using UnityEngine;
using UnityEngine.Android;

// AndroidHaptics.cs: Android's predefined vibration effects (API 29+, our minimum), called through JNI.
// The names in quotes are Java names: the compiler can't check them, a typo fails only on the phone.
// Needs the VIBRATE permission: Assets/Plugins/Android/AndroidManifest.xml
public class AndroidHaptics : IHapticsService
{
    readonly AndroidJavaObject vibrator;     // looked up once, not on every tap
    readonly AndroidJavaClass effects;
    readonly bool simpleMotor;               // can't play the predefined effects: too short to feel
    readonly AndroidJavaObject gameUsage;    // tells Android this is a game, not a touch on the keyboard
    int lastFrame = -1;
    Haptic lastKind;

    public AndroidHaptics()
    {
        var activity = AndroidApplication.currentActivity;
        vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
        simpleMotor = !vibrator.Call<bool>("hasAmplitudeControl");
        effects = new AndroidJavaClass("android.os.VibrationEffect");

        var audio = new AndroidJavaClass("android.media.AudioAttributes");
        using var builder = new AndroidJavaObject("android.media.AudioAttributes$Builder");
        builder.Call<AndroidJavaObject>("setUsage", audio.GetStatic<int>("USAGE_GAME"));
        gameUsage = builder.Call<AndroidJavaObject>("build");
    }

    public void Play(Haptic kind)
    {
        if (!Services.Settings.VibrationOn) return;

        // A new effect cancels the one before it. The last basket is also the win, and buying is
        // also a button tap: in the same frame, a weaker effect never replaces a stronger one.
        if (Time.frameCount == lastFrame && kind <= lastKind) return;
        lastFrame = Time.frameCount;
        lastKind = kind;

        using var effect = simpleMotor ? Pulse(kind) : Predefined(kind);
        vibrator.Call("vibrate", effect, gameUsage);
    }

    AndroidJavaObject Predefined(Haptic kind) =>
        effects.CallStatic<AndroidJavaObject>("createPredefined", effects.GetStatic<int>(EffectName(kind)));

    // One pulse, long enough for a simple motor to spin up. -1 = the phone's default strength.
    AndroidJavaObject Pulse(Haptic kind) =>
        effects.CallStatic<AndroidJavaObject>("createOneShot", PulseMs(kind), -1);

    static long PulseMs(Haptic kind) => kind switch
    {
        Haptic.Tap => 40,
        Haptic.Win => 150,
        _ => 70,
    };

    static string EffectName(Haptic kind) => kind switch
    {
        Haptic.Tap => "EFFECT_TICK",
        Haptic.Win => "EFFECT_HEAVY_CLICK",
        _ => "EFFECT_CLICK",
    };
}
