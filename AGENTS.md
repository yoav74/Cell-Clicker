# AGENTS.md — context for AI coding tools

AI tools read this file before working on the repo. Keep it short, true and up to date.
If you use Claude Code, also add a `CLAUDE.md` containing one line: `@AGENTS.md`.

## The game
**Cell Clicker** is a hybrid-casual idle tap game for Android, played in portrait with one thumb. Everything in this section is in the game now; planned features are in **TO-DO** below.
- The player starts as a single cell and taps the DNA Hive to earn DNA. Every tap gets instant feedback: squish, glow, "+DNA" popups, a burst, a sound and a short vibration.
- DNA is spent in two shops. **Organisms** popup (button bottom-left): **Tap Power** (more DNA per tap) and **Organisms** (Bacterium, Amoeba, Paramecium, Euglena, Volvox) that generate DNA/sec on their own and level up. Each new Organism costs ~12x the last and earns ~12x, while a level adds only 20% of its first level, so every unlock multiplies income about 4x (unlocks at ~0.6, 5, 16 and 30 minutes of play).
- **Upgrades** popup (button bottom-right), the big sink: Richer DNA (+25% all DNA per level, 3,000 × 3^level, the economy sheet's curve), Stronger Taps (+50% DNA per tap per level, 1,000 × 3^level) and Cheaper Organisms (-5% Organism cost per level, multiplied, 5,000 × 4^level). 10 levels each.
- **Offline Earnings:** DNA keeps coming in at 25% of DNA/sec for up to 2 hours while the app is closed; the Home screen shows it in a "While you were away" card.
- **Home screen** before the Level: DNA total, DNA/sec, "Last visit: +X DNA" (the loop's reward after playing), a Settings button (popup: Sound, Vibration and Reminders toggles, Player ID, account sign-up/sign-in), Play.
- **Return reminder:** after the first Organism, Home asks "Want a reminder?"; if yes, one notification when Offline Earnings are full (2 h after leaving, 09:00-22:00 only), cancelled when the player comes back.
- **Rewarded ad:** a *Watch ad* button in the Level, shown only while an ad is ready (from the first Organism on), pays 5 minutes of DNA/sec. Google's test ads only.
- **Pause screen:** coming back to the Level from the background shows "Paused" until Resume.
- **Economy sheet** (linked in the README): DNA per 2-minute session, sinks and the DNA Upgrade curve; both checks say Yes.
- Progress is saved on the phone and survives closing the app, and is backed up to the cloud (UGS Cloud Save). Players sign in anonymously; adding a username and password keeps their progress after a reinstall or on a new phone.
- Three economy values (`tap_base_power`, `offline_rate`, `offline_max_hours`) come from UGS Remote Config, with the ScriptableObject values as offline defaults.
- Sessions can be a quick minute or a long tapping session. The fun comes from fast-growing numbers and effects that sell the feeling of making lots of DNA.

## TO-DO (not in the game yet)
Planned, in no fixed order. Don't treat these as existing code; when one is built, move it up into **The game** and **Architecture**.
- More **Upgrades**: per Organism, unlocked by Milestones, and unique ones per Evolution Stage (`UpgradeDefinition.evolutionStage` exists; the shop doesn't filter by it yet). **Abilities**.
- A big "new Organism" moment (flash, banner with the DNA/sec jump) when a tier is recruited.
- **Boosters:** 3 free Super-Boosters a day (+300% generation), more by watching rewarded ads; a skill booster that grows with the number of taps in the 5 seconds after activating it.
- **Achievements** (total DNA earned, most DNA held, DNA/sec records) that grant generation multipliers.
- **Evolution:** at DNA/sec milestones the hive's theme evolves: cell → microscopic creatures → bugs → animals → humans (maybe space and aliens).
- Seeing all of the player's units on screen.
- **Services:** Trusted Time (so daily boosters can't be cheated by changing the clock). Each one becomes a new service in `Services/<Name>/` (see the README diagram).
- Real art and audio in place of the code-drawn placeholders; a better look for the Sound/Haptics buttons.
- Maybe later: a prestige-style reset (see `DECISIONS.md`).

## Tech
- Engine: Unity 6000.6.7f1, C#
- Target: Android (portrait)
- UI: uGUI + TextMeshPro (in `com.unity.ugui` 2.6; TMP Essential Resources in `Assets/TextMesh Pro/`), URP 17.6, Input System 1.20
- Unity Gaming Services (environment `development`, set in `Bootstrap`): Authentication 3.9, Cloud Save 3.4, Remote Config 4.3, Analytics 6.3. Only the `Services` assembly references them.
- Mobile Notifications 2.5 (local notifications, inexact scheduling; no exact alarms, so no extra permission).
- Google Mobile Ads 11.8.0 from OpenUPM (setup, test IDs and files it generates: `INTEGRATION.md`). Test IDs only: never commit a real AdMob ID. Its Gradle templates are in `Assets/Plugins/Android/`.
- Every permission in the build is in `PERMISSIONS.md`; update it when a package adds one. No other SDKs.

## Architecture

### Project layout
- Unity project lives in `Cell Clicker/`. Everything the team makes is in `Assets/Game/`: `Art/`, `Data/` (tunable ScriptableObjects), `Scenes/`, `Scripts/`. Script paths below are relative to `Assets/Game/Scripts/`.
- The rest of `Assets/` belongs to Unity and packages; leave it alone unless asked: `Settings/Rendering/` (URP assets, renderers, volume profiles), `Settings/PlayMode/` (Play Mode scenario that starts from Bootstrap), `TextMesh Pro/` (TMP resources), `InputSystem_Actions.inputactions`, and the ad SDK's `GoogleMobileAds/`, `Plugins/Android/`, `StreamingAssets/GoogleMobileAds/`.
- Outside Unity, `docs/` at the repo root holds media for the README and course tasks: `diagrams/`, `screenshots/`, `videos/` (keep clips short; link long videos instead of committing them).

### Start-up, scenes and assemblies
- Scene List: **Bootstrap** → **Home** → **Level** (`Assets/Game/Scenes/`).
- **Bootstrap** scene: the default camera and light, a `Services` object with `Bootstrap` (Core), and a `Loading Canvas` (`LoadingScreenUI`: background, pulsing cell, "Connecting...") seen after Unity's splash while Bootstrap goes online. `Bootstrap` sets 60 FPS, creates the services in this order: **Settings → Auth → Save → Config → Sound → Haptics → Notifications → Analytics → Ads** (Sound and Haptics read Settings; the Save needs Auth), creates the `Return Reminder` object and `Ads` objects (kept across scenes), then in `Start` goes online (sign in → analytics consent → Remote Config + `config_assigned` → Cloud Save sync, at most `onlineTimeout` seconds) and loads Home. It holds the `EconomyConfig` asset in a field and hands it to the Config service. Nothing else creates services. Always press Play from Bootstrap.
- **Home**: title, DNA total, "While you were away" card, Settings button (top-right) opening the Settings popup, Play. **Level**: the hive. `ScreenFlow` (UI) has `Play()` / `Back()`; Level has a Home button top-left.
- Three assemblies (plus tests), dependencies point one way: **Game.Editor → Game → Services**.
  - `Services` (`Assets/Game/Scripts/Services/Services.asmdef`, namespace `CellClicker.Platform`): references only the UGS packages, Mobile Notifications and Google Mobile Ads (its DLLs are auto-referenced). Never reference Game code from here.
  - `Game` (`Assets/Game/Scripts/Game.asmdef`): everything in `Scripts/` except `Services/` and `Editor/`. References Services, TextMeshPro, uGUI, Input System.
  - `Game.Editor` (`Assets/Game/Scripts/Editor/Game.Editor.asmdef`, Editor only): menus and scene builders. Never in the APK.
  - `Game.Tests` (`Assets/Game/Scripts/Editor/Tests/`, Editor only): EditMode unit tests for plain logic (`ReminderTimeTests`, `RewardedAdSettingsTests`).
  - A script that needs a new package → add it to that assembly's references.
- Scripts by feature: `Core/{Dna,Save,OfflineEarnings,Economy,Upgrades,Reminders,Ads}`, `Hive/{Feedback,TapPower}`, `Organisms`, `UI/{Hud,TapEffects,Shop,Screens,Settings,Reminders,Ads,Placeholders}`, `Services/{Auth,Save,Settings,Config,RemoteConfig,Sound,Haptics,Notifications,Analytics,Ads}`, `Editor/{SceneBuilders,Defaults,Tools,Tests}`. Namespaces `CellClicker.Core/Hive/Organisms/UI/Platform/EditorTools` (by top folder, not subfolder).

### Services (`Services` assembly)
- `Services` is a static class with one property per service, set only by `Bootstrap`. Screens and systems use `Services.X`, never PlayerPrefs, files or platform APIs directly. Calls that can run without Bootstrap use `?.` (e.g. `Services.Sound?.Play(...)`).
- **Auth** – `IAuthService` / `UgsAuth`: starts UGS with the environment name and signs in anonymously (`EnsureSignedInAsync`, retried at every cloud checkpoint while offline). `SignUpAsync` adds a username/password to the same player; `SignInAsync` signs out and switches to the account's player; `SignOutAsync` forgets the account on the phone and starts a new anonymous player. Both return null or a message for the player. `PlayerId`, `Username`, `Changed`.
- **Save** – `ISaveService`: `Load(key)` / `Store(key, json)` / `Flush()` / `DeleteAll()` / `LastSavedUtc` / `SyncAsync()` (cloud checkpoint) / `Replaced` (a cloud save replaced the one in memory). `JsonFileSave`: `save.json` in `Application.persistentDataPath`, read once at start-up and kept in memory for every scene; `SaveFileStore` writes a temp file and keeps a `.bak` backup. `CloudSave` (the one Bootstrap uses) wraps `JsonFileSave`: local first, uploads the whole `SaveFile` to Cloud Save key `progress` every `cloudPushInterval` s and at checkpoints; the first sync per player pulls the cloud copy and an `ISaveConflictRule` (`MostProgressRule` in Core/Save: higher DNA/sec wins, tie = newer) picks the winner.
- **Settings** – `ISettingsService` / `PlayerPrefsSettings`: `SoundOn`, `HapticsOn` (default on), `RemindersOn` (default off), `ReminderAskAfterUtc`, `AccountUsername` (the account last signed in on this phone, never the password; `UgsAuth.Username` reads it so the logged-in state shows offline), `Changed` event. The only class that touches PlayerPrefs. Settings belong to the device, not the save.
- **Config** – `IConfigService` / `ScriptableObjectConfigService`: `Get<T>()` returns a config asset by type (generic, so Services never references Game types). Game code reads `Services.Config.Economy()` (extension in `Core/Economy`).
- **Remote Config** – `IRemoteConfigService` / `UgsRemoteConfig`: fetched once in Bootstrap after sign-in (not a `Services` property: nothing else reads it). `EconomyConfig.WithRemoteValues` builds runtime copies of the assets with the remote values on top (never edit the assets at runtime: Play-mode changes stick in the Editor); keys are constants on the definitions. New remote value = a key constant + one line in that definition's `WithRemoteValues`, and the key on the Dashboard (Publish).
- **Sound** – `ISoundService` / `AudioSourceSound`: `Play(clip, volume, pitch)` on a pool of 8 AudioSources that survives scene changes; silent while Sound is off.
- **Haptics** – `IHapticsService` / `AndroidHaptics`: `Pulse(HapticStrength.Light/Medium/Heavy)` via Android `VibrationEffect`; does nothing in the Editor or while Vibration is off (the toggle's name in Settings). Light = tap, toggles, Resume; Medium = a purchase; Heavy = a new Organism. The VIBRATE permission comes from the `Handheld.Vibrate` fallback, so keep it.
- **Notifications** – `INotificationService`: `RequestPermissionAsync()` (system dialog, or the phone's notification settings once Android won't show it any more), `Schedule(title, text, localTime)`, `CancelAll()`. `AndroidNotifications` on the phone (channel `reminders`, never rename it), `LogNotifications` in the Editor (says in the Console what the phone would do). Game code never calls `AndroidNotificationCenter`.
- **Analytics** – `IAnalyticsService` / `UgsAnalytics`: one method per custom event (`PlayPressed`, `TapPowerBought`, `OrganismLevelledUp`, `UpgradeBought`, `OfflineEarningsCollected`, `ConfigAssigned`), one `Unity.Services.Analytics.Event` subclass per event in `Services/Analytics/Events/`; `SetConsent` (Granted in Bootstrap). Skips quietly before UGS starts. The event plan is `EVENTS.md`; a new event = a row there, an Event class, a method, and the event defined + enabled in Event Manager (`development`). Game code calls `Services.Analytics?.X`, never the SDK.
- **Ads** – `IAdsService`: `IsRewardedReady`, `IsShowing`, `ShowRewarded(onReward)`. `AdMobAdsService` on the phone (the only file with Google's `using` lines), `DummyAdsService` in the Editor (pays after 2 s). Both are components on the `Ads` object. AdMob keeps one ad loaded: reloads after a show and after 55 minutes (ads expire after an hour), 3 slow retries after a failed load. Google's callbacks come on another thread: always go through its `mainThread` queue.
- New service = interface + implementation in its own `Services/<Name>/` folder, a property on `Services`, one line in `Bootstrap` in the right order.

### Game systems
- `DnaBank` (Core) owns the DNA total; everything earns through `Add()` and spends through `TrySpend()`, UI listens to `Changed` (fires every frame while DNA/sec flows, so listeners must be cheap).
- DNA/sec: anything that produces it implements `IDnaSource`; `DnaGenerator` sums the sources, multiplies by `IDnaModifiers.AllDnaMultiplier` and adds the DNA each frame. UI reads the total from `DnaGenerator`. `DnaBank.Earned` fires with every amount earned.
- Economy numbers: `EconomyConfig` (`Assets/Game/Data/Economy Config.asset`) points at the Tap Power, Organism, Upgrade, Offline Earnings and Rewarded Ad assets. `TapPower`, `OrganismRoster`, `UpgradeSystem`, `OfflineEarningsCollector` and `HomeScreenUI` read it through `Services.Config`, never through scene references. No economy numbers in scripts.
- Upgrades: `UpgradeDefinition` ScriptableObjects in `Assets/Game/Data/Upgrades` (name, tint, Evolution Stage, `CostAt(level)` = base × growth^level rounded, same as the sheet, max level, amount per level). Each subclass is one effect and multiplies it into `DnaModifiers`: `AllDnaUpgradeDefinition`, `TapPowerUpgradeDefinition`, `OrganismCostUpgradeDefinition`. `UpgradeSystem` (Core, on Game Systems) owns the player's `Upgrade`s, buys levels, is `ISaveable` (`upgrades`, matched by `saveId`) and implements `IDnaModifiers`, read by `DnaGenerator`, `TapPower` and `OrganismRoster` (`CostOf(organism)`). New Upgrade = new asset in the Economy Config's list; new kind of effect = new subclass (+ a multiplier in `DnaModifiers`/`IDnaModifiers` if it changes something new).
- Organisms: `OrganismDefinition` ScriptableObjects (name, tint, cost curve, DNA/sec per Organism Level) in `Assets/Game/Data/Organisms`; `OrganismRoster` owns the player's `Organism`s, levels them up and is an `IDnaSource`. New Organism = new asset, added to the Economy Config's list.
- Saving: `SaveSystem` (Core, on Game Systems in Level) restores every `ISaveable` from `Services.Save` at start-up and stores + flushes them every 5 s, on focus loss (local only), on pause/quit and in `OnDestroy` (scene change). It also calls `Services.Save.SyncAsync()` on pause/quit/leaving the Level, and on `Replaced` stops saving and reloads the Level. Anything with state implements `ISaveable` (own `SaveKey` + JSON) and is added to the SaveSystem's `saveables`; `DnaBank`, `TapPower`, `UpgradeSystem`, `OrganismRoster` and `ProgressSummary` (DNA, DNA/sec and the DNA earned this visit, for the Home screen) do now. Never rename a `SaveKey` or an Organism's `saveId` after release. **Cell Clicker > Delete Save** resets the local save in the editor (not in Play mode); the cloud copy stays, so the next sign-in pulls it back. In the game, Settings > Delete save erases both. `CloudSave.DeleteAll` uploads the empty save too.
- Return reminder: `ReturnReminder` (Core/Reminders, made by Bootstrap, lives across scenes) cancels everything on start, pause and return, and on pause schedules one notification for when Offline Earnings are full (`ReminderTime` keeps it in 09:00-22:00: nothing is planned after 21:00, because Android can deliver an hour late). `ReminderConsent` holds the player's answer: `ReminderPromptUI` (Home, only after coming back from the Level with DNA/sec above 0) and `RemindersToggleUI` both go through it. Never call the permission request without the player's yes.
- Rewarded ad: `RewardedAdUI` (on the Hive Canvas) offers `RewardedAdSettings.Reward(DNA/sec)` (`Assets/Game/Data/Rewarded Ad.asset`, 5 minutes), shown only while an ad is ready and that is above 0. DNA is paid only in the reward callback, then saved at once; never on the tap.
- Pause: `PauseScreenUI` (on the Hive Canvas) shows the pause screen and sets `timeScale` 0 on `OnApplicationPause(true)`, except under an ad (`IAdsService.IsShowing`). Level logic must use `Time.deltaTime`; unscaled time is only for UI that must move while paused (popups) and the autosave.
- Tap Power: `TapPower` (Hive, on Game Systems) owns the Tap Power level, buys levels with DNA and is `ISaveable`; the numbers live in the `TapPowerDefinition` asset `Assets/Game/Data/Tap Power.asset` (reached through the Economy Config). Its `Value` includes the all-DNA and Tap Power Upgrade boosts.
- `DnaHive` (Hive) is a uGUI Image; tapping it (`IPointerDownHandler`) adds `TapPower.Value` and raises `Tapped(HiveTap)`. It does nothing visual.
- Tap feedback = subclasses of `HiveTapFeedback` (subscribe to `Tapped`): `HiveSquish`, `HiveAura` (glow + rays, tap "energy"), `FloatingTextSpawner` ("+1" popups), `TapBurstFeedback` (ring + particles), `HiveTapSound` (blip, random pitch), `HiveTapHaptics` (Light pulse). New effect = new subclass; don't touch `DnaHive`.
- Offline Earnings: `OfflineEarningsSettings` asset (`Assets/Game/Data/Offline Earnings.asset`: 25% of DNA/sec, max 2 h, min 60 s). `OfflineEarningsCollector` (Level) pays it on load and on resume; `HomeScreenUI` previews it via `ProgressSummaryReader(Services.Save)` (read-only, never writes the save).

### UI
- `DnaCounterUI` (rolling total, flashes on tap), `DnaRateUI` (DNA/sec), `HintPrompt`, `BackgroundMotes` (UI).
- Popups: `PopupPanel` is a bottom sheet (slide up, dim backdrop, closes on backdrop/X/Android back). The Organisms popup = `PopupPanel` + a `TapPowerRowUI` at the top + `OrganismShopUI` (one `OrganismRowUI` per Organism, cloned from a template row). The Upgrades popup = `PopupPanel` + `UpgradeShopUI` (one `UpgradeRowUI` per Upgrade). Shop rows subclass `ShopRowUI` (shared look, buy button, punch, buy sound + Medium haptic, overridable with `BuyHaptic`: recruiting an Organism is Heavy). Shop buttons subclass `ShopButtonUI` (opens its popup, badge + pulse while something is affordable): `OrganismShopButton` bottom-left, `UpgradeShopButton` bottom-right, both below the play area.
- Text: TextMeshPro only (`TextMeshProUGUI`; scripts reference `TMP_Text`). Font: Lilita One (`Assets/Game/Art/Fonts/LilitaOne-Regular.ttf`, OFL licence) as a dynamic `LilitaOne SDF` asset with LiberationSans as fallback. Styles are TMP material presets in `Assets/Game/Art/Fonts/` (DNA Glow, Popup, Soft Shadow) on the Mobile SDF shader. `Editor/Tools/TmpSetup.cs` creates the font asset and presets. Fade text with `canvasRenderer.SetAlpha`, not `color` (no mesh rebuild). Don't use uGUI `Outline`/`Shadow` on TMP.
- Settings popup (Home): a `PopupPanel` with `AccountUI` (Player ID, status; a guest sees username/password + Log in + Register, a logged-in player sees "Logged in as X" + Log out) and the toggles. Register opens a second `PopupPanel` with `RegisterUI`. Both forms subclass `AccountFormUI` (status line, click feedback, one server call at a time). Log out refuses while the save isn't in the cloud, then starts a new guest and erases the phone's save. `CloudSyncStatusUI` shows "Cloud save: synced HH:mm:ss" or waiting to upload (`ISaveService.LastSyncedUtc`, `HasUnsyncedChanges`), refreshed every second, and opening Settings is a sync checkpoint. `DeleteSaveUI` (Delete save, second tap confirms) erases the save on the phone and in the cloud (online only). Both account popups are tall (`AccountSheetHeight`) with the fields at the top, above the phone's keyboard; input fields use `shouldHideMobileInput` so the text shows while typing. `HomeScreenUI` refreshes on `Services.Save.Replaced`.
- Settings toggles: `SettingToggleUI` (button + ON/OFF label + colour, click sound + Light haptic) with `SoundToggleUI`, `HapticsToggleUI` ("Vibration") and `RemindersToggleUI` subclasses. New setting toggle = new subclass.
- Placeholder art and sound are made in code: `ProceduralSprites` (cached) + `ProceduralImage` (sets `overrideSprite`, also in edit mode, never saved); `ProceduralSounds` (Tap, Buy, Click blips, cached). Every sound user has an `AudioClip` field that replaces the placeholder; resolve the clip once (Awake/setup), not per play.
- Input: new Input System only (`InputSystemUIInputModule` on the EventSystem).

### Editor tools (menu **Cell Clicker**)
- **Build Hive Scene** (`Editor/SceneBuilders/HiveSceneBuilder.cs`, with `OrganismShopBuilder` and `UpgradeShopBuilder` on top of the shared `ShopPopupBuilder`, the `Editor/Defaults` assets and the `UiFactory` helpers) builds and wires the open scene (rerun replaces it); use it in Level.
- **Build Home Scene** (`HomeSceneBuilder.cs`) rebuilds `Home.unity` and sets the Scene List to Bootstrap, Home, Level.
- **Apply Visual Polish** and **Add Sound and Haptics** add to an existing Level without deleting anything (safe to rerun).
- **Build Loading Screen** (`LoadingScreenBuilder.cs`) opens the Bootstrap scene and (re)builds its `Loading Canvas` (safe to rerun).
- **Add Pause and Reminder UI** (`InterruptionUiBuilder.cs`) adds the pause screen to Level and the reminder question and toggle to Home without rebuilding them (safe to rerun).
- **Add Rewarded Ad Button** (`RewardedAdBuilder.cs`) adds the Watch ad button to Level without rebuilding it (safe to rerun).
- **Create Notification Icon** (`Editor/Tools/NotificationIconTool.cs`) draws the white small icon and sets it in Project Settings > Mobile Notifications (safe to rerun; needs the Android build target).
- **Create App Icon** (`Editor/Tools/AppIconTool.cs`) draws the DNA Hive on the game background into `Assets/Game/Art/Icons/App Icon.png` and sets it as the Default Icon (safe to rerun).
- **Set Up Economy Config** (`Editor/Tools/EconomySetup.cs`) creates `Economy Config.asset` if needed and assigns it to Bootstrap in the Bootstrap scene (safe to rerun).
- **Delete Save**, **Open Save Folder**, **Apply Portrait Settings** (`Editor/Tools/`).
- `DisableAndroidBackup` (`Editor/Tools/`, runs on every Android build): sets `android:allowBackup="false"`, so a reinstall never restores an old `save.json`; the cloud save is the backup.

### Layout and mobile
- Layout: portrait 1080x1920 reference, scaled by width (Match 0, not the course's 0.5, so tall phones keep the full 1080 width). Buttons at least 140x140 (`UiFactory.MinTapSize`). `SafeArea` holds Header (top: helix icon + DNA total, Tap Power / DNA/sec pill), Play Area (hive fits inside via AspectRatioFitter) and a bottom strip (Organisms button bottom-left, Upgrades button bottom-right, between them the Hint, later the Watch ad button). Nothing tappable overlaps the Play Area.
- Mobile perf: hive, aura, header, motes and effects each have their own nested Canvas; popups, burst pieces and sound voices are pooled; `Bootstrap` sets 60 FPS; camera renders nothing (UI is overlay).
- Orientation: portrait only, set via **Cell Clicker > Apply Portrait Settings** (`Editor/Tools/MobileProjectSettings.cs`).

## Before writing any code
Review the planned change against this checklist first, then write it. In the reply, briefly say how it holds up (and what you changed because of it).

1. **Correct**
   - Does it actually work in Unity 6000.6 with this project's setup (new Input System only, URP, uGUI)?
   - Edge cases covered: null references, 0 or huge numbers (DNA is `double`), multi-touch, app pause/resume.
   - Compiles with no new errors or warnings (apart from CS0649 on `[SerializeField]` fields).
2. **Readable**
   - Clear names, small methods, one class per file, and the file is named after the class.
   - Short comments that explain *why*, not *what*. No dead code or leftover debug logs.
   - Values a designer would tune are `[SerializeField]` with sensible defaults, not magic numbers.
3. **SOLID**
   - **S**ingle responsibility: one job per class (e.g. `DnaBank` stores DNA, `DnaHive` handles taps, UI only displays).
   - **O**pen/closed: add features by adding classes or data (ScriptableObjects for upgrades, units and boosters), not by growing `if`/`switch` chains.
   - **L**iskov: subclasses and interface implementations must be drop-in replacements.
   - **I**nterface segregation: small, focused interfaces (e.g. `IDnaSource`), not one big manager.
   - **D**ependency inversion: depend on events and interfaces. Systems never reach into UI; UI listens to events. Avoid singletons and `Find` at runtime.
4. **Fun**
   - Does the change make the game feel better within the first seconds? Every player action gets instant feedback (motion, numbers, popups, sound or haptics).
   - Keep the progression curve rewarding: the next goal should always be visible and reachable soon.
   - If a cheap tweak would add "juice" (squish, bounce, particles, number punch), suggest it or add it.
5. **Mobile**
   - Portrait, one thumb: tap targets at least about 120 px at the 1080x1920 reference, with key buttons in the lower half of the screen.
   - No per-frame allocations, `Find` or `GetComponent` in `Update`. Pool anything spawned often.
   - Keep things that change often on their own nested Canvas.

## Rules for AI
- Follow the existing folder structure and naming. New game files go under `Assets/Game/`; don't create new folders at the root of `Assets/`.
- Don't invent APIs. If unsure about an SDK or Unity API, say so and point to the docs.
- Don't change Player Settings, package name, API levels or build settings unless asked.
- Keep changes small and explain what you changed and why.
- Never commit secrets (keystores, passwords, API keys).
- `DECISIONS.md` belongs to the team. Touch it only when the user explicitly asks in that request. Even then, only add new text (e.g. a new entry or a formatting fix they asked for). Never change or delete text the team wrote. Otherwise, suggest decisions worth logging in chat.
- Use the terms in `GLOSSARY.md` in code, UI text and docs.

## Conventions
- **Where scripts go:** by feature under the top folders above (e.g. a new booster's logic in `Core/Boosters/`, its button in `UI/Boosters/`). Platform/outside-world code (storage, audio, vibration, network) goes in `Services/<Name>/`.
- **Naming:** PascalCase types and methods, camelCase private fields (no `_` or `m_`), `I` prefix for interfaces. UI components end in `UI` (`DnaRateUI`), definitions in `Definition` (`OrganismDefinition`), tap effects in what they do (`HiveSquish`, `HiveTapSound`).
- **Fields:** `[SerializeField] private` with a `[Tooltip]` for anything a designer tunes; read-only state as `{ get; private set; }`. Public fields only in plain `[Serializable]` save-data classes (JsonUtility needs them).
- **Code style:** one class per file named after the class, block `namespace { }`, Allman braces, 4 spaces, `var` only when the type is obvious. XML `<summary>` on every class.
- **Data:** tunable numbers live in ScriptableObjects in `Assets/Game/Data/`, each with a `Defaults` creator in `Editor/Defaults/`. Editor tools get folders from `ProjectPaths` (`Editor/Tools/`), never hard-coded strings.
- **Git:** one feature per branch (`feature/…`, `docs/…`, `chore/…`), merged through a pull request whose description ends with *what the AI did / what I checked*. Commit `.meta` files with their assets; move scripts together with their `.meta`.
