// ISettingsService.cs: what the game can ask about player settings
public interface ISettingsService
{
    bool SoundOn { get; set; }       // master switch for all audio
    bool MusicOn { get; set; }
    bool SfxOn { get; set; }
    bool VibrationOn { get; set; }   // read by the haptics service
    bool RemindersOn { get; set; }   // off until the player says yes
    bool RemindersChosen { get; }    // the player turned reminders on or off at least once
}