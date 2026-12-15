# Event plan

Custom analytics events for ZenGotchi (Unity Gaming Services Analytics, `development` environment).
Names are past tense, snake_case. Every event is defined in Event Manager with the same name and parameter types.
The screens never call the SDK: they call `Services.Analytics` (`IAnalyticsService`).
`userID`, `sessionID`, platform, time and version are added by UGS.

## Events sent by the game

| event | when it's sent | parameters (type) | question it answers |
|---|---|---|---|
| `level_started` | a Hoops level opens | `level_index` (int, from 1), `attempt` (int) | How many players try each level? |
| `level_completed` | the level-end window opens (won or lost) | `level_index` (int), `result` (string: `won` / `lost`), `stars` (int, 0-3), `hits` (int), `seconds_left` (int), `attempt` (int) | Which level is too hard? How many tries does it take? How many players reach 3 stars? |
| `level_quit` | the player leaves a level before it ends (HUD Home button, or Retry / Map in the pause window) | `level_index` (int), `hits` (int), `seconds_left` (int), `attempt` (int) | Where, and how far into a level, do players give up? |
| `level_paused` | the player taps Pause in a level | `level_index` (int), `seconds_left` (int), `attempt` (int) | How often, and when, do players stop in the middle of a level? |
| `item_bought` | a shop purchase succeeds | `item_id` (string: `cake` / `apple` / `sandwich`), `price` (int), `coins_left` (int) | Is the cake priced fairly? Which food do players buy? |
| `config_assigned` | after the Remote Config fetch in Bootstrap | `assignment_id` (string), plus the value of the key the Game Override changes (int) | Which test group is the player in? |

`attempt` counts the tries of one level, starting at 1, saved on the device. It goes up on every `level_started` of that level.

## Funnel

Goal: the player earns coins in Hoops and spends them on food, so the pet stays full.

`gameStarted` (standard event) → `level_started` (`level_index` = 1) → `level_completed` (`result` = `won`) → `item_bought`

Saved in the dashboard as "First session to first purchase". The dashboard allows only three parameter filters in this funnel, so step 3 filters by `result` only; step 2 already limits it to players who started level 1.

- gameStarted → level_started: do players find Play?
- level_started → level_completed (won): is level 1 too hard? (`level_quit` and `attempt` tell why)
- level_completed → item_bought: players have coins but don't buy: price or shop problem?

## Planned (not sent yet)

These features are not built yet. The events are planned now so they are ready when the feature is.

| event | when it's sent | parameters (type) | question it answers |
|---|---|---|---|
| `study_schedule_set` | the player saves the study times | `study_days` (int), `hours_per_week` (int) | Do players finish the study setup? |
| `study_session_ended` | the player opens the app after a study session | `minutes` (int), `coins` (int), `result` (string: `completed` / `broken`) | Do study sessions get broken by opening the app? |

Also waiting for its feature: a booster-used event (boosters have no logic yet).
