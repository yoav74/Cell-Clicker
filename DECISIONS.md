# Decision log

## 2026-12-28 — Rewarded ad in the Level, paying 5 minutes of DNA/sec
Options: a DNA button in the Level / double Offline Earnings on Home / a Super-Booster
Chose: a "Watch ad" button in the Level, between the two shop buttons, that pays 5 minutes of the player's DNA/sec. It shows only while an ad is ready and the player has an Organism.
Why: it sits between the two shops, where players notice they're short of DNA. The reward grows with their income, so it stays useful. It's hidden when no ad is ready, so nobody taps a dead button.
AI: offered the three options, recommended the DNA button with 5 minutes of DNA/sec and built it. I chose it, and asked to hide the button when no ad is ready.
Who: Yoav Gershman

## 2026-12-28 — When we ask for notifications, and the reminder rule
Options (when to ask): on Home after the first Organism / in the Level when the first Organism is recruited / on the "While you were away" card
Options (when to remind): 24 hours after leaving / when Offline Earnings are full (2 hours)
Chose: our own "Want a reminder?" question on Home, the first time the player comes back from the Level with DNA/sec above 0, never at launch. Only "Yes" opens Android's permission dialog, "Not now" asks again after 3 days. The rule: one reminder, 2 hours after the player leaves (the Offline Earnings cap), moved to 09:00 if it falls between 21:00 and 09:00, because Android can deliver up to an hour late. Text: "Your Offline Earnings are full / +X DNA is waiting in your Hive", with the player's real number. It is cancelled when they come back, and if they ignore it nothing more is sent until they play again. Players with no Organisms get no reminder.
Why: by then the player has something earning for them, so the reminder means something, and Home is a calm moment that doesn't interrupt tapping. At 2 hours the message is true the moment it shows: the Hive has stopped collecting. The price is that someone who plays several times a day can get more than one reminder a day. The Reminders toggle in Settings turns it off.
AI: offered the options, recommended asking on Home and a 24-hour reminder and built it. I took the Home question and chose 2 hours instead.
Who: Yoav Gershman

## 2026-12-17 — Game Override: 2 DNA per tap for half the players
Options: test `tap_base_power` (DNA per tap) / `offline_rate` / `offline_max_hours` (the three Remote Config keys)
Chose: Game Override "Tap Power test" on `tap_base_power` in `development`: default 1, set to 2 for 50% of players (JEXL `true`, rollout 50%), running at least 7 days. The game sends the player's `assignmentId` and the value they got as `config_assigned`, so every other event can be split by group.
Why: the first minute decides whether a new player stays, and only DNA per tap changes it (the offline keys only matter to returning players). Hypothesis: at 2 DNA per tap the first Tap Power and the first Bacterium come twice as fast, so more new players reach their first Organism in their first session
AI: suggested `tap_base_power` as the key and the 1 → 2 values. I chose it.
Who: Yoav Gershman

## 2026-12-09 — Save conflicts: the save with the most progress wins
Options: last write wins / keep the most progress / ask the player / Cloud Save write lock
Chose: keep the most progress, measured as DNA/sec (it only grows as Organisms and Upgrades are bought), on a tie the newer save wins. `MostProgressRule` decides it on the first cloud sync of each session (and after logging in). the losing save is replaced, and if the phone's save wins it is uploaded.
Why: it's a one-player idle game with no trading or leaderboards, so the worst outcome is losing progress. With last write wins, a phone that played offline (or an old phone) could overwrite days of progress from another device. Asking the player would be one more screen for a rare case.
AI: listed the four options from the lesson and recommended most progress for an idle game. I chose it. It also suggested DNA/sec rather than the DNA total, because the total goes down when DNA is spent.
Who: Yoav Gershman

## 2026-12-02 — 60 FPS, set in code
Options: 30 FPS (the slides' suggestion for idle games and menus) / 60 FPS / the phone's full refresh rate (90–120 Hz)
Chose: `Application.targetFrameRate = 60`, set once in `Bootstrap` from a field (`targetFrameRate`), for every scene.
Why: This game is built upon good visuals and feedback for the users so i think the baseline of satisfying visuals is 60 fps at minimum, at 30 the game loses its feel on the first second. The Profiler on a Galaxy S25+ shows the real work is only a few ms of the 16.7 ms budget, so 60 costs little heat or battery. 90–120 FPS would double the work for an idle game where little moves.
AI: checked the Profiler numbers with me, explained that most of the 16.3 ms frame is VSync waiting for the 60 FPS cap, and suggested 60 for the Level. It also suggested drawing the Home screen less often (`OnDemandRendering.renderFrameInterval`), which we left for later.
Who: Yoav Gershman

## 2026-11-25 — Upgrade prices grow x3 per level
Options: x1.5 per level (the course example) / x2.5 / x3 (x4 for Cheaper Organisms)
Chose: x3 for Richer DNA (base 3,000) and Stronger Taps (base 1,000), x4 for Cheaper Organisms (base 5,000), 10 levels each
Why: every new Organism multiplies income about x4, so at x1.6 all 30 Upgrade levels were maxed too fast and didn't drive the player to push towards, at the rate of x3, the upgrades take meaningful time to reach.
AI: simulated 10 to 30 sessions of play with the new Organism curve and found that x1.6 maxed out too early. It compared x1.6, x2.5, x3, x3.5 and x4 and recommended x3. I picked x3.
Who: Yoav Gershman

## 2026-11-16 — Settings in PlayerPrefs, progress in the save file
Options: store Sound and Haptics inside save.json through `ISaveService` / store them in PlayerPrefs behind their own `ISettingsService`
Chose: PlayerPrefs behind `ISettingsService` (`PlayerPrefsSettings`, the only class that touches PlayerPrefs); progress stays in save.json
Why: the player keeps their preferences even if they delete their save.
AI: offered both options and recommended PlayerPrefs, because settings belong to the device and a future cloud restore wouldn't overwrite them. I went with it.
Who: Yoav Gershman

## 2026-11-16 — Get each sound clip once, not on every play
Options: call `ProceduralSounds.Get` every time a sound plays / get the clip once when the component starts (`Awake`)
Chose: get the clip once in `Awake` and keep it in a field (`ShopRowUI` does it in `ListenToBuyButton`, because its subclasses have their own `Awake`)
Why: looking up the sound on every tap is work the game doesn't need to repeat; getting it once is simpler and cleaner.
AI: wrote the first version that called `Get` on every play. When I questioned it, it explained the lookup itself is cheap but the first tap was generating the clip, which could cause a small hitch, and made the change. It also explained why `AudioSourceSound` must keep setting clip, volume and pitch on every play (the voices are shared), so I left that as it is.
Who: Yoav Gershman

## 2026-11-16 — Save goes through an ISaveService interface
Options: SaveSystem writes save.json directly / screens use PlayerPrefs / everything goes through `ISaveService` (in the Services assembly)
Chose: `ISaveService`, implemented by `JsonFileSave` (save.json kept in memory, temp file + .bak backup), created by Bootstrap; screens only use `Services.Save`
Why: a modular system where I can swap the pieces I work with without breaking and changing every piece of code that uses a service. Cloud saving comes later, and I want adding it to be seamless.
AI: suggested routing the existing JSON save through the interface and explained why JSON fits progress better than PlayerPrefs (DNA is a double, structured Organism data, one safe write, easy cloud upload). I kept JSON for progress and put the settings in PlayerPrefs behind their own service.
Who: Yoav Gershman

## 2026-11-11 — Home screen before the Level
Options: open straight into the Hive / Home screen first, then the Level
Chose: Home screen first (DNA total and the "While you were away" card), Play goes to the Level 
Why: the player sees their DNA total and Offline Earnings before playing, and has a calm place to come back to while rewarding returning users.
AI: suggested to separate into a Home screen and the play scene
Who: Yoav Gershman

## 2026-11-11 — Package name and minimum Android version
Options: Xision/YoavG/Gershboy for company name and CellClicker already decided as game name.
Chose: company "Xision", package com.Xision.CellClicker, minimum Android SDK 29 (Android 10)
Why: SDK 29 is the minimum shown in class; Xision is my gamer tag, so it became the company name.
AI: not used, Xision is my Gamer tag so i made that the company name and Cell Clicker was the name chosen for the game
Who: Yoav Gershman

## 2026-11-05 — Saves: local first, optional Account with Cloud Save
Options: local save only / local save + optional Account with Cloud Save / Account required
Chose: local save (JSON file, autosave every few seconds and when the app is paused or closed), plus an optional Account that backs progress up to the cloud. Linking an Account unlocks an Achievement.
Why: the game must work offline and with no sign-up; the Achievement rewards players who make an Account, so their progress is safe.
AI: suggested local JSON only. I added the optional Account + Cloud Save and the Achievement to encourage it.
Who: Yoav Gershman

## 2026-11-05 — Offline Earnings: 25% of DNA/sec, up to 2 hours
Options: full rate / reduced rate with a cap
Chose: 25% of DNA/sec for up to 2 hours, shown in a "While you were away" popup. Numbers may change after playtesting.
Why: gives a reason to come back without making active play pointless.
AI: suggested the numbers; accepted for now until playtesting.
Who: Yoav Gershman

## 2026-11-05 — Rewarding in both short and long sessions
Options: design for short sessions only / for long sessions only / for both
Chose: both. Every session, short or long, should reach something (an Upgrade, an Organism, a Booster, Evolution Progress).
Why: the game should feel addictive whether someone plays for one minute or thirty.
AI: suggested 1–3 minute sessions (the course target) as the main design goal. I want long sessions to feel rewarding too.
Who: Yoav Gershman

## 2026-11-05 — No reset when evolving (for now)
Options: keep progress / prestige-style reset with a permanent multiplier
Chose: no reset. A prestige system may be added later if development goes smoothly.
Why: simpler to build and balance; prestige is a stretch goal.
AI: debated between a prestige system to increase longevity and staying within scope and not going too far forward. I decided to focus on the main loop and, if development goes well, consider it.
Who: Yoav Gershman

## 2026-11-04 — Game idea: Cell Clicker
Options: Idle Tap game, match 3, jump tilt game
Chose: an idle tap game where you start as a single cell and tap a DNA Hive for DNA; the meta progression (stronger taps, organisms, upgrades, boosters) is written in the pitch file.
Why: I like Idle games and their addicting nature.
AI: not used
Who: Yoav Gershman