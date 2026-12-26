# Decision log

Add an entry every time the team makes a real choice: a tool, a design, a trade-off.
About 1–2 entries a week. Newest at the top. Write the reasoning yourselves; AI may fix the wording.

## Template

```
## YYYY-MM-DD — [The decision, in a few words]
Options: [A] / [B] / [C]
Chose: [what] — [why]
AI: [what the AI suggested, and what you did with it — or "not used"]
Who: [name(s)]
```

## Example

```
## 2026-11-20 — Save progress locally first
Options: PlayerPrefs / JSON file / Cloud Save
Chose: JSON file now, Cloud Save later
Why: works offline, easy to move later
AI: suggested a SQLite database — rejected, too heavy for one save file
Who: Yuval
```

---

<!-- Your entries start here -->

## 2026-12-27 — The rewarded ad: after a won level, 10 coins

Options: double the level's coins / a fixed 10 coins after every win / free coins in the shop
Chose: a "Watch ad +10" button on the window after a won level, once per win
Why: at the end of a level, so the ad doesn't hurt the study hours. A fixed amount, because the player can always earn coins and always has the option to watch an ad. Doubling pays only for new stars, so after all 9 stars there would be no ad
AI: recommended the end of a level over the shop. First suggested doubling, then found the 9-star limit in the code and suggested the fixed amount. I chose both. Claude wrote the ads service and the button, and I tested the ad on my phone
Who: Kody

## 2026-12-20 — When to ask for notifications, and the reminder rule

Options (asking): on first launch / after a level win / only in Settings
Options (reminder): the next level is waiting / the pet is hungry / the study time is over
Chose: ask after a win, only when study times are set, with our own question before Android's dialog. Not now waits 3 days
Reminder rule: one reminder, at the end of the next study session, only between 09:00 and 22:00. Set on pause, cancelled on return, with a toggle in Settings
Why (asking): a permission dialog on the first launch can make a new player leave the game. After a win they already know it and are in a good mood
Why (reminder): the goal is that the player concentrates on studying, so nothing should call them back to the game before the study time is over
AI: offered the three reminder texts and recommended the level one; I chose the study one, which needed the study system first. It also suggested asking only after a win and waiting 3 days — accepted
Who: Kody

## 2026-12-15 — Game Override on cake_price (12 vs 8)

Options: keep the cake at 12 / lower it to 8 for half of the players
Chose: Game Override "Cake price test" in development, JEXL true, rollout 50%: half the players get cake_price 8, the rest keep the Remote Config default 12. config_assigned sends assignment_id and cake_price, so purchases can be split by group
Goal metric: purchases per player (item_bought) go up in the 8 group
Guard metric: players keep growing their coins without the pet's fullness bar dropping (no fullness event yet, it comes with the fullness logic)
Why: maybe the cake is too expensive, so players don't buy it
AI: built the funnel and the override in the dashboard; turned off Unity's built-in A/B option because its goal metrics can't use our item_bought event
Who: Kody

## 2026-12-15 — A level map between Home and Hoops

Options: always continue the highest level / a map where the player picks a level / start every visit at level 1
Chose: a Map scene with the three levels on a winding path, bottom to top. Each open level shows its best stars, the next one is bigger with the pet egg beside it, locked levels are grey with a lock. Play on Home goes to the Map, and Next in the level-end window goes back to the Map. Levels already passed can be replayed to improve stars; the best stars are saved per level
Why: testing jumped straight to level 3 with no way to see or pick levels; the map shows progress, like other casual games
AI: drew mockups of the map first, built the scene after approval, and drew the lock icon (credited in CREDITS.md) since the Kenney packs have none
Who: Kody

## 2026-12-15 — Coins only for new stars

Options: pay coins on every win / pay only for stars above the level's best
Chose: only new stars pay (best 2 stars, then 3 stars: one star of coins)
Why: with replays, level 1 could be farmed for endless coins
AI: suggested it with the replay option — accepted
Who: Kody

## 2026-12-15 — Pause window in Hoops

Options: Resume only / Resume, Retry, Map / also Home
Chose: Resume, Retry and Map. Pause freezes the clock, the ball and the hoop (time scale 0). Leaving through Retry or Map counts as level_quit; pausing sends level_paused
Why: the Pause button had no logic; Map fits the new flow better than Home
AI: built it from an approved mockup
Who: Kody

## 2026-12-15 — Coins in the Hoops HUD, all in one row

Options: a second row under the cards / one row with the shots, time and hits cards
Chose: one row: the four cards share the space left of the Home and Pause buttons (a layout group, text that shrinks to fit)
Why: one row keeps the screen clean; a fixed size would overlap the Home button on taller phones like the Galaxy A72 (1080x2400)
AI: found the overlap on 1080x2400 and suggested the shared-width row; checked it on 1080x1920 and 1080x2400
Who: Kody

## 2026-12-15 — Funnel and the Game Override key

Options (funnel goal): finishing all three levels / earning coins and buying food
Chose: the player's goal is to earn coins so the pet stays full, so the funnel is game_started → level_started (level 1) → level_completed (level 1, won) → item_bought. The Game Override will change cake_price, and config_assigned sends the cake price each player got
Why: buying food is the core loop; cake_price connects the test to item_bought ("is the cake priced fairly?")
AI: suggested ending the funnel at the purchase and using cake_price — accepted. Noted that the fullness bar on Home has no logic yet
Who: Kody

## 2026-12-15 — Analytics events: what to measure and how

Options: one event per thing we want to count / a few events with parameters
Chose: a few events with parameters. 5 events that the game can send today:
- level_started (level_index:int, attempt:int): how many players try each level?
- level_completed (level_index:int, result:string won/lost, stars:int, hits:int, seconds_left:int, attempt:int): which level is too hard? how many reach 3 stars?
- level_quit (level_index:int, hits:int, seconds_left:int, attempt:int), sent from the HUD Home button (and Retry / Map in the pause window): where do players give up?
- level_paused (level_index:int, seconds_left:int, attempt:int), added once Pause was built: when do players stop mid-level?
- item_bought (item_id:string cake/apple/sandwich, price:int, coins_left:int): is the cake priced fairly?
- config_assigned (assignment_id:string + the overridden value): which test group is the player in?
Why: the attempt count and the 3-star question are parameters of level_completed, not separate events (one event, many values). Power-ups have no logic yet, so their event could never be sent; it waits until boosters are built.
AI: suggested folding attempts and stars into level_completed, using the HUD Home button for level_quit, and one item_bought for every shop item — accepted
Who: Kody

## 2026-12-15 — Study-time events planned, not sent yet

Options: build the study-time system now for more events / plan its events now, send them later
Chose: plan them in EVENTS.md now, build the system after the analytics work:
- study_schedule_set (study_days:int, hours_per_week:int): do players finish the setup?
- study_session_ended (minutes:int, coins:int, result:string completed/broken): do sessions get broken?
Why: the study-time system (setup screen, close time, coins on return, network time) is several hours of work; IAnalyticsService gets the methods now, so later it is only a call
AI: pointed out the study system is not in the code yet, so these events can't be sent — accepted
Who: Kody

## 2026-12-15 — Order of work: analytics first

Options: build boosters, Pause and the study-time system first / finish the analytics, then build what is missing
Chose: finish the analytics milestone first, then build boosters, Pause and the study-time system
Why: most of the milestone's points are analytics and the Game Override, due Dec 17
AI: listed the booster decisions still open (cost, seconds, effect on stars, the pitch promise that nothing in the shop affects difficulty) and suggested this order — accepted
Who: Kody

## 2026-12-12 — Faster ball return instead of stopping the clock

Options: stop the clock while the ball is in the air / make the ball come back faster / lower star thresholds per level
Chose: faster ball return: 2 floor bounces (was 4) and a 0.5 s fall (was 0.7); about 2.3 s per throw
Why: a throw took about 3.3 s, so 3 stars was almost impossible in level 3. Stopping the clock was tried first and made the levels too easy
AI: measured the throw time and offered the three options; recommended stopping the clock — tried it, rejected after playing
Who: Kody

## 2026-12-12 — Stars by time left when the target is reached

Options: stars by hits (1 at the target, 2 at 5, 3 at 6 of 6), no early end / stars by time left, the level ends at the target
Chose: time left. 1 star at the target, 2 with a third of the level time left, 3 with two thirds (20 and 40 of 60 s). Counted in the whole seconds the clock shows
Why: the level now ends at its target, so hit-based stars could never reach 3. Shares of the level time follow level_seconds from Remote Config. Comparing the clock's number fixed a level that showed 40 s but gave 2 stars
AI: suggested time-based stars, the shares and the rounding fix — accepted
Who: Kody

## 2026-12-12 — End-of-level window, early end and vibration

Options: jump straight to Home at the end / a result window
Chose: a level ends when hits reach its target (3/4/5), or when shots or time run out; a window opens with win or lose, stars and coins earned; Home plus Next (won) or Retry (lost). The phone vibrates on a basket, through Settings so the Vibration switch still works
Why: the player sees the result and the reward, and can retry right away
AI: built the window in the scene in the same style as the Settings panel — accepted
Who: Kody

## 2026-12-12 — A basket only counts coming down through the rim

Options: any landing near the rim counts / only a ball that comes down through the rim
Chose: only through the rim from above: crossing the rim height on the way down, or falling from rim height or higher (also off the board). A weak throw that never reaches the rim never counts; near the rim it bounces off its front
Why: some baskets that went in were not counted, and weak throws that stayed below the rim were
AI: found both cases in the hit check and suggested the crossing rule — accepted
Who: Kody

## 2026-12-12 — A rubber ball without Unity physics

Options: Rigidbody2D + PhysicsMaterial2D / keep the scripted throw (fake depth) and animate the bounces
Chose: scripted throw with our own SurfaceMaterial (bounciness, friction) for the board, the rim and the grass; the ball falls back to its own row on the grass, growing to full size, and keeps its speed between parts of the throw
Why: the ball has no Rigidbody, so a physics material does nothing; 2D physics has no depth, so the ball would hit the rim like a wall; the scripted throw already worked
AI: explained why a PhysicsMaterial2D would not work and suggested SurfaceMaterial assets — accepted
Who: Kody

## 2026-12-12 — Unity AI Assistant packages stay local

Options: commit them / remove them / keep them on this computer only
Chose: keep them locally, out of git; their settings folder is in .gitignore, and commits leave out their lines in manifest.json, packages-lock.json and ProjectSettings
Why: added by mistake and not part of the game, but they run the Unity MCP connection used for development
AI: pointed out that removing them would also remove the MCP connection — accepted
Who: Kody

## 2026-12-09 — Save conflicts: the save with more progress wins

Options: last write wins / keep the most progress / ask the player / write lock
Chose: keep the most progress. Progress is measured by a new counter, coinsEarned: every coin the player ever earned (Hoops, study hours). When the phone has changes that are not in the cloud yet, CloudSaveService loads the cloud save and compares coinsEarned: if the cloud has more, the cloud save wins; otherwise (more or equal) this phone wins and is pushed. Checked when the game starts and on the first push after playing offline
Why: ZenGotchi is a one-player game, so the save where the player played more is the one they want. Coins go down when you buy, and the Hoops level (3) and the food upgrade (8) stop growing, so none of them can be compared; coinsEarned only goes up and never stops. A tie goes to the phone, so a purchase made offline is not lost. The price: the losing save is dropped whole, with no merge
AI: I first wanted to ask the player in a dialog; Claude estimated about 1.5 hours for it and offered "most progress" as the smaller change; I chose most progress and keep the dialog as a later idea. Claude suggested coinsEarned instead of the upgrade level, and changed the tie from "cloud wins" to "phone wins" so offline purchases survive; Claude wrote the code and the wording of this entry
Who: Kody

## 2026-11-28 — Frame rate: 30 fps on purpose

Options: 30 fps / 60 fps / 60 during animations and 30 when idle
Chose: 30 fps, set in Bootstrap.Awake with Application.targetFrameRate — most of the time nothing much changes on the home screen, so 30 saves battery and heat without a felt difference. Measured on a Samsung A72: the game's own work is a few ms per frame, so 60 would also fit, but there is no need for it
AI: Explained that Unity runs at 30 on Android by default, so before this the game ran at 30 only by accident. Offered 60 during animations or OnDemandRendering on idle screens — not used for now
Who: Kody

## 2026-11-25 — Shop button at the bottom, next to Play

Options: open the shop by tapping the coins (the 2026-11-07 decision) / a shop button at the top / a shop button at the bottom next to Play
Chose: a Shop button at the bottom next to Play, the same size; tapping the coins no longer opens the shop. Replaces "Home screen: one Play button, shop through the coins" from 2026-11-07
Why: one clear place for upgrades and buying, next to Play
AI: Claude suggested a shop panel opened by the coins, to keep Play as the only bottom button; I chose a bottom button instead. Claude wrote the shop code and the wording of this entry
Who: Kody

## 2026-11-18 — Study coins computed on return, not in the background

Options: code that runs in the background while the app is closed / save the close time and compute the coins on return
Chose: save the close time and compute on return; returning before the session ends breaks it, with no coins
Why: Android limits running code in the background
AI: the lecturer's feedback suggested computing on return; Claude wrote the pitch wording, the rule for a broken session is mine
Who: Kody

## 2026-11-17 — Settings screen: a panel over Home, not a new scene

Options: a separate Settings scene / a panel that opens over Home in the same scene
Chose: a panel over Home, opened by the gear button and closed with an X
Why: saves another scene in the game, and in mobile games settings are usually a floating window over the current screen
AI: offered both options; I chose the panel. Claude then built the panel in the Home scene file and wrote the SettingToggle script, and I reviewed and tested it in Play mode
Who: Kody

## 2026-11-10 — Boosters in Hoops: three design-only placeholders

Options: no boosters / boosters earned only by studying / design-only placeholder buttons, logic decided later
Chose: three placeholder booster buttons at the bottom of the Hoops screen: extra shot, extra time, freeze time; design only, no logic yet
Why: boosters help the player reach a higher score in the mini-game
AI: offered the three options and drew the booster icons in the same style as the rest of the art; I chose the placeholders and picked the three boosters myself
Who: Kody

## 2026-11-10 — Minimum API Level 29

Options: API 26 (Unity default) / API 29 / a higher level
Chose: API 29
Why: only a small share of users is left out
AI: set the value in Player Settings; the choice and the reason are mine
Who: Kody

## 2026-11-07 — Home screen: one Play button, shop through the coins

Options: three equal bottom buttons (study times / games / shop) / a game-selection screen before Hoops / one big Play button straight to Hoops
Chose: one big Play button with a ball icon at the bottom, going straight to Hoops; the study-times button moved to the top next to the coins; the shop opens by tapping the coins; the game-selection screen was dropped
Why: matches the lecturer's home-screen pattern; the MVP has only one mini-game, so a selection screen adds a tap for nothing
AI: compared the screens to the lecturer's template and suggested making one button primary and letting the coins open the shop — accepted. Also suggested and built a game-selection screen with locked "coming soon" games — tried, then dropped
Who: Kody

## 2026-11-07 — Hoops screen layout

Options: the pet throws the ball / only the ball appears; basketball-court background / same grass-and-sky as home
Chose: only the ball, at the bottom center, with the hoop above it; HUD at the top: shots left, time left, hits vs target (e.g. 3/6) and a pause button; same grass and sky as the home screen with the same white cards; a blinking up-arrow above the ball instead of hint text; 6 shots per level, and the level also ends when the timer runs out
Why: the swipe starts where the thumb already is; one visual world across screens; no throw animation per evolution stage (an egg can't throw)
AI: suggested showing the pet small in a corner as a spectator — not used. Pointed out that 6 shots conflicts with the pitch's targets (6/8/10 of 15) — targets still open. Changes the pitch: 15 shots → 6, "pet shoots" → only the ball, timer added
Who: Kody

## 2026-11-07 — Showing the pet's state

Options: status bars / icons / speech bubble from the pet
Chose: bars and a speech bubble together: fullness and mood bars always at the top, the bubble pops up only on events. At the Egg stage there is no bubble: the egg wiggles when touched and cracks show progress toward hatching; the bubble starts at Baby. The pet sleeps at night (floating Zzz)
Why: bars are read in half a second, the bubble makes the pet feel alive; an egg can't talk, and cracks show progress without numbers
AI: offered the three options and suggested splitting them (bars = constant state, bubble = events) — accepted. Suggested cracks as the progress display — accepted
Who: Kody

## 2026-11-07 — Home screen layout and world

Options: buttons at the top above the pet / info at the top and actions at the bottom
Chose: grass background with the pet centered; info at the top (coins, settings in the opposite corner, the status bars, a study-session card: "next session in…" / "study time! close the app"); sky follows the device clock (morning / evening / night); scenery: tree, bush, flowers, drifting clouds; no explanatory text on screen
Why: one-thumb portrait game, the top of the screen is hard to reach; the session card puts the core loop (study hours) on the home screen
AI: suggested moving the buttons to the bottom and offered a list of additions (session card, time-of-day sky, scenery, idle animation, shop cosmetics on screen) — took the session card, sky and scenery. Mockup made with Claude: https://claude.ai/artifact/CWmsaMCG2uSXSVmo74ngaW
Who: Kody
