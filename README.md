# ZenGotchi

**Team:** kody agin peters
**Course:** Mobile Game Development, Shenkar

## The game in one sentence
Study with the app closed to feed your pet and earn coins, then take a short basketball
break in Hoops — and come back tomorrow because your pet is hungry on your study days
and grows with every study week.

## How to open and build
1. Open the project in Unity 6 LTS (the exact version is on Moodle).
2. File → Build Profiles → Android → Switch Platform.
3. Build and run on an Android phone.

## Architecture
![Architecture: scenes, services and init order](docs/architecture.png)

Bootstrap is the first scene. It starts the services in order and then loads Home:
1. `Ugs.StartAsync()`: Unity Gaming Services in the `development` environment, then anonymous sign-in
   (offline is fine: the game goes on with the local save)
2. `Services.Save = new CloudSaveService()`, then `LoadAsync()`: the cloud save if reachable, else the local file
3. `Ugs.LoadConfigAsync()`: Remote Config values on top of copies of the ScriptableObjects (the defaults)
4. `Services.Config`, then `Services.Settings` (needs Save)

Screens reach the services only through `Services`; details and rules in `AGENTS.md`.

## Backend (Milestone 6)
- **Sign-in:** anonymous at start; the Profile button adds a username + password to the same player,
  or signs in to an existing account. The Player ID is shown in Settings and in Profile.
- **Cloud Save:** `CloudSaveService` behind `ISaveService`. Every change is written to
  `save.json` at once; the whole save goes to Cloud Save under the key `progress` at checkpoints
  (level complete, purchase, app to background). A failed push stays dirty and is retried.
- **Remote Config:** `shots_per_level`, `level_seconds`, `apple_price`, `sandwich_price`,
  `cake_price`. The ScriptableObject value is the default when there is no network.
- **Conflicts:** the save with more progress (`coinsEarned`) wins. See `DECISIONS.md`.
- **Proof video** (reinstall → sign in → progress back): VIDEO_LINK_HERE

## Analytics (Milestone 7)
- **Events:** see `EVENTS.md`. Consent is set right after UGS starts. Screens call
  `Services.Analytics` (`IAnalyticsService`): `UgsAnalytics` online, `DebugAnalytics` offline.
- **Event Manager** (development): all six custom events, each with valid events sent from the game:
  ![Event Manager](docs/event-manager.png)
- **Event Browser** (development), the latest valid events:
  ![Event Browser](docs/event-browser.png)
- **Funnel** "First session to first purchase":
  ![Funnel](docs/funnel.png)
- **Game Override** "Cake price test": `cake_price` 8 for 50% of players (default 12).
  `config_assigned` sends `assignment_id` and `cake_price`. Goal and guard metrics in `DECISIONS.md`.

## When the phone interrupts (Milestone 8)
- **Survives a kill:** `AppLifecycle` saves on focus lost and on pause. Proof video (the list of my
  apps is blurred): [docs/survives-a-kill.mp4](docs/survives-a-kill.mp4)
- **Pause on return:** a call, Home or the notification shade freezes the level and opens the pause
  window. Level timers count game time.
- **Study time:** the player types study times. Time with the app closed pays 5 coins an hour,
  computed on return.
- **Return reminder:** one local notification when the study time ends. Asked after our own
  question, set on pause, cancelled on return.
- **Haptics:** `VibrationEffect` through JNI (`AndroidHaptics`): button, basket, purchase, level win,
  and a toggle in Settings.
- **Permissions:** every permission and who added it, in `PERMISSIONS.md`.

## Rewarded ad (Milestone 9)
- **The deal:** after a won level, "Watch ad +10" pays 10 coins (`adReward` in `EconomyConfig`), once
  per win. Video: [docs/rewarded-ad.mp4](docs/rewarded-ad.mp4)
- **Safe by design:** the button is off until an ad is ready, and the coins come only from the SDK's
  reward callback. When the ad closes, the next one loads.
- **Behind an interface:** screens use `IAdsService`. `AdMobAdsService` runs on Android,
  `DummyAdsService` in the Editor.
- **Test ads only:** Google's sample IDs. Setup steps and the AI mistake are in `INTEGRATION.md`,
  the new permissions in `PERMISSIONS.md`.

## Data flow
One save, from a win in Hoops to a new phone. Red: what happens offline.

```mermaid
flowchart TD
  subgraph P1["Phone 1"]
    A1["1. Win a Hoops level<br/>HoopsGame.End()"] --> A2["2. Coins + reward<br/>Services.Save.SetInt(coins), coinsEarned up"]
    A2 --> A3["3. Save<br/>CloudSaveService.SetInt: dirty = true"]
    A3 --> A4["4. Local file<br/>persistentDataPath/save.json<br/>instant, offline OK"]
    A4 --> A5["5. Push at a checkpoint<br/>PushAsync(): level end, purchase, app to background"]
  end
  A5 --> C[("Cloud Save · development<br/>player JU03…<br/>key progress")]
  subgraph P2["Phone 2, or after Clear data"]
    B6["6. Sign in<br/>AccountPanel.SignIn → Ugs.SignInAccountAsync"] --> B7["7. Same player<br/>PlayerId JU03…"]
    B7 --> B8["8. Load<br/>ReplaceWithCloudAsync: LoadAsync(progress)"]
    B8 --> B9["9. Home shows the coins<br/>Changed → CoinCounter.Show"]
  end
  C --> B8
  A5 -. offline .-> F5["Stays dirty, sent at the next checkpoint<br/>first push after offline runs the conflict rule"]
  B6 -. offline .-> F6["Error in AccountStatus<br/>back to the anonymous player"]
  B8 -. offline .-> F8["Empty save until online<br/>first push: cloud wins, more coinsEarned"]
  classDef fail fill:#fde2e2,stroke:#d33,color:#900;
  class F5,F6,F8 fail
```

## Economy
Every economy number lives in `Assets/Config/EconomyConfig.asset`, read through
`Services.Config`. The numbers come from the economy sheet:
[ZenGotchi economy sheet](https://docs.google.com/spreadsheets/d/1a0pGj1G0ExBrS3PheG2zJquY8BN0ihHaOKbcV0LCAM8/edit)

## Repo map
| File | What it is |
| --- | --- |
| `pitch.md` | One-page pitch of the game |
| `DECISIONS.md` | Every real decision the team made, and why |
| `AGENTS.md` | Context for AI coding tools: architecture, rules, conventions |
| `INTEGRATION.md` | How the ads SDK was installed, and what the AI got wrong |
| `docs/architecture.png` | Architecture diagram: scenes, services, init order |
| `CREDITS.md` | Sources and licenses of the art |
