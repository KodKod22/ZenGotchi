// AnalyticsEvents.cs: one class per event in EVENTS.md.
// Names and parameter types must match Event Manager letter by letter.
// Written as Unity.Services.Analytics.Event in full: UnityEngine also has an Event class.

public class LevelStartedEvent : Unity.Services.Analytics.Event
{
    public LevelStartedEvent() : base("level_started") { }
    public int LevelIndex { set => SetParameter("level_index", value); }
    public int Attempt    { set => SetParameter("attempt", value); }
}

public class LevelCompletedEvent : Unity.Services.Analytics.Event
{
    public LevelCompletedEvent() : base("level_completed") { }
    public int LevelIndex  { set => SetParameter("level_index", value); }
    public string Result   { set => SetParameter("result", value); }      // "won" / "lost"
    public int Stars       { set => SetParameter("stars", value); }
    public int Hits        { set => SetParameter("hits", value); }
    public int SecondsLeft { set => SetParameter("seconds_left", value); }
    public int Attempt     { set => SetParameter("attempt", value); }
}

public class LevelQuitEvent : Unity.Services.Analytics.Event
{
    public LevelQuitEvent() : base("level_quit") { }
    public int LevelIndex  { set => SetParameter("level_index", value); }
    public int Hits        { set => SetParameter("hits", value); }
    public int SecondsLeft { set => SetParameter("seconds_left", value); }
    public int Attempt     { set => SetParameter("attempt", value); }
}

public class LevelPausedEvent : Unity.Services.Analytics.Event
{
    public LevelPausedEvent() : base("level_paused") { }
    public int LevelIndex  { set => SetParameter("level_index", value); }
    public int SecondsLeft { set => SetParameter("seconds_left", value); }
    public int Attempt     { set => SetParameter("attempt", value); }
}

public class ItemBoughtEvent : Unity.Services.Analytics.Event
{
    public ItemBoughtEvent() : base("item_bought") { }
    public string ItemId { set => SetParameter("item_id", value); }        // "cake" / "apple" / "sandwich"
    public int Price     { set => SetParameter("price", value); }
    public int CoinsLeft { set => SetParameter("coins_left", value); }
}

public class ConfigAssignedEvent : Unity.Services.Analytics.Event
{
    public ConfigAssignedEvent() : base("config_assigned") { }
    public string AssignmentId { set => SetParameter("assignment_id", value); }
    public int CakePrice       { set => SetParameter("cake_price", value); }
}

// Planned: sent once the study-time system exists
public class StudyScheduleSetEvent : Unity.Services.Analytics.Event
{
    public StudyScheduleSetEvent() : base("study_schedule_set") { }
    public int StudyDays    { set => SetParameter("study_days", value); }
    public int HoursPerWeek { set => SetParameter("hours_per_week", value); }
}

public class StudySessionEndedEvent : Unity.Services.Analytics.Event
{
    public StudySessionEndedEvent() : base("study_session_ended") { }
    public int Minutes    { set => SetParameter("minutes", value); }
    public int Coins      { set => SetParameter("coins", value); }
    public string Result  { set => SetParameter("result", value); }       // "completed" / "broken"
}
