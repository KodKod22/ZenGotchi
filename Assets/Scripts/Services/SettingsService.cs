// SettingsService.cs: settings stored through the save service, never PlayerPrefs directly
using UnityEngine;

public class SettingsService : ISettingsService
{
    const string SoundKey = "soundOn";
    const string MusicKey = "musicOn";
    const string SfxKey = "sfxOn";
    const string VibrationKey = "vibrationOn";
    const string RemindersKey = "remindersOn";

    readonly ISaveService save;

    public SettingsService(ISaveService save)
    {
        this.save = save;
        ApplySound();                                // correct from the first scene
    }

    public bool SoundOn
    {
        get => GetBool(SoundKey);
        set { SetBool(SoundKey, value); ApplySound(); }
    }

    public bool MusicOn
    {
        get => GetBool(MusicKey);
        set => SetBool(MusicKey, value);             // read by music players when they exist
    }

    public bool SfxOn
    {
        get => GetBool(SfxKey);
        set => SetBool(SfxKey, value);               // read by sound effects when they exist
    }

    public bool VibrationOn
    {
        get => GetBool(VibrationKey);
        set => SetBool(VibrationKey, value);
    }

    public bool RemindersOn                          // off until the player says yes
    {
        get => save.GetInt(RemindersKey, 0) == 1;
        set => SetBool(RemindersKey, value);
    }

    public bool RemindersChosen => save.GetInt(RemindersKey, -1) >= 0;

    bool GetBool(string key) => save.GetInt(key, 1) == 1;    // these settings default to on
    void SetBool(string key, bool value) => save.SetInt(key, value ? 1 : 0);

    void ApplySound() => AudioListener.volume = SoundOn ? 1f : 0f;
}