# Cell Clicker

**Team:** Yoav Gershman
**Course:** Mobile Game Development, Shenkar

## The game in one sentence
In the game the player starts as a singular cell where he can create DNA by clicking on a Cell Hive, the meta progression will be that he will be able to increase the amount of DNA he gets by clicking,
Add Bigger units that can mine more DNA, give each unit upgrades and have boosters to increase the DNA further.

## How to open and build
1. Open the project in Unity 6000.6.7f1.
2. File → Build Profiles → Android → Switch Platform.
3. Build and run on an Android phone.
4. In the Editor, press Play from `Assets/Game/Scenes/Bootstrap.unity`.

## Repo map
| File | What it is |
| --- | --- |
| `pitch.md` | One-page pitch of the game |
| `DECISIONS.md` | Every real decision the team made, and why |
| `PERMISSIONS.md` | Every Android permission in the build, who added it and why |
| `INTEGRATION.md` | The ad SDK: version, setup steps, and what the sample code got wrong |
| `AGENTS.md` | Context for AI coding tools: architecture, rules, conventions |
| `CREDITS.md` | Fonts and other assets we didn't make, with their licences |
| `docs/` | Media for the README and course tasks: `diagrams/` (architecture), `screenshots/`, `videos/` |
| `Cell Clicker/` | The Unity project; our files are in `Assets/Game/` |

## On two screen shapes and on a phone (Milestone 2)
Device Simulator, two phones with different notches and aspect ratios. The safe area keeps the HUD clear of the notch.

<p>
  <img src="docs/screenshots/task2-simulator-1.png" alt="Level on a phone with a notch, 2.52K DNA" width="300">
  <img src="docs/screenshots/task2-simulator-2.png" alt="Level on a taller phone with a hole-punch camera, 4.88K DNA" width="300">
</p>

Phone video: [YouTube Short](https://www.youtube.com/shorts/boJ_uWDqo5M)

## Architecture (Milestone 3)
![Cell Clicker architecture: scenes, services, init order and assemblies](docs/diagrams/architecture.png)

Editable source: [`docs/diagrams/architecture.svg`](docs/diagrams/architecture.svg).

- **Scenes:** Bootstrap → Home → Level. Bootstrap is first in the Scene List, runs once and never comes back.
- **Init order:** Bootstrap sets 60 FPS, then creates Settings → Auth → Save → Config → Sound → Haptics → Notifications → Analytics → Ads (Sound and Haptics read Settings, the Save needs Auth), goes online (see **Backend**), then opens Home.
- **Services:** screens and systems reach them through `Services.X`, never PlayerPrefs or files directly. Dashed boxes are planned services: Trusted Time (Analytics is real since Milestone 7, Notifications since Milestone 8, Ads since Milestone 9). (The diagram image predates Milestone 6; Auth and Cloud Save are now real, see **Backend**.)
- **Assemblies:** Game.Editor → Game → Services. Services never references Game.

## Economy (Milestone 4)
- **Economy sheet:** [Cell Clicker economy sheet](https://docs.google.com/spreadsheets/d/1eVmkNFCU8AGZUAolbHfTbk1OuyTBsEdRGJzb0rYiS4o/edit?gid=2000618970). Both checks say Yes.
- **Currency:** DNA. Sources: tapping the Hive, Organisms (DNA/sec), Offline Earnings. Sinks every session: Tap Power and Organism levels (Organisms shop).
- **Organisms:** each one costs ~12x the last and earns ~12x, so every new Organism multiplies income about 4x.
- **Big sink:** the Upgrades shop. Richer DNA (+25% all DNA per level, price 3,000 × 3^level, the sheet's curve), Stronger Taps (+50% DNA per tap, 1,000 × 3^level) and Cheaper Organisms (-5% Organism cost, 5,000 × 4^level), 10 levels each. Prices grow ×3 because income grows ~×4 with every new Organism.
- **Config:** every economy number lives in `Assets/Game/Data/Economy Config.asset` (it points at the Tap Power, Organism, Upgrade and Offline Earnings assets) and is read through `Services.Config`. Three of them can be overridden by Remote Config (see **Backend**).

## Backend (Milestone 6)
Unity Gaming Services, environment **`development`** (set in `Bootstrap`). Packages: Authentication, Cloud Save, Remote Config.

- **Sign-in:** anonymous, in Bootstrap, before Home. The Player ID is shown in **Settings** on the Home screen.
- **Account:** in Settings, a guest can *Log in* (switches to the account's player, signing out of the new anonymous one first, and brings its progress back) or tap *Register*, which opens a popup that adds a username and password to the same player. Logged in, Settings shows the username and *Log out*. *Delete save* (tap twice) erases the progress on the phone and in the cloud. Passwords follow Unity's rule: 8-30 characters with upper and lower case, a digit and a symbol.
- **Cloud Save:** `CloudSave` implements `ISaveService` on top of the local `JsonFileSave`, so no screen changed. The whole save is one key, `progress`. Local first: saved to the phone every 5 s; uploaded every 60 s while playing, and at once when the app goes to the background or the player leaves the Level.
- **Remote Config:** `tap_base_power`, `offline_rate`, `offline_max_hours`, fetched once in Bootstrap after sign-in. The ScriptableObject values are the defaults when offline.
- **Offline:** every network call is caught; Bootstrap waits at most 5 s, then plays with the local save. A failed upload keeps the save dirty and is retried at the next checkpoint (sign-in is retried too). Settings shows *Cloud save: synced HH:mm:ss* (or *waiting to upload*), and opening Settings is a checkpoint too, so the sync can be seen when the network comes back.
- **Conflicts:** most progress (DNA/sec) wins; see `DECISIONS.md`.
- **Backups:** Android Auto Backup is off (`DisableAndroidBackup` sets `allowBackup="false"` at build time), so a reinstall never restores an old save file; the cloud save is the only backup. Logged-in players also stay logged in offline: the phone remembers the username (never the password).
- **Video (reinstall → sign in → progress back):** https://youtube.com/shorts/vv4K7gJyPGM

### Data flow v2
```mermaid
flowchart LR
    subgraph Phone
        Tap["Tap / buy<br/>DnaHive, ShopRowUI"] --> Systems["DnaBank, TapPower,<br/>OrganismRoster, UpgradeSystem"]
        Systems --> SaveSystem["SaveSystem<br/>Store + Flush every 5 s"]
        SaveSystem --> CloudSave["CloudSave : ISaveService"]
        CloudSave --> File[("save.json<br/>persistentDataPath<br/>instant, offline OK")]
        Boot["Bootstrap"] --> Auth["UgsAuth<br/>anonymous / username + password"]
        Boot --> RC["UgsRemoteConfig<br/>3 values, SO = default"]
        Home["Home: Settings popup<br/>AccountUI, Player ID"] --> Auth
    end
    subgraph UGS["Unity Gaming Services · development"]
        AuthSvc["Authentication<br/>Player ID"]
        CS[("Cloud Save<br/>player · key 'progress'")]
        RCS["Remote Config<br/>published keys"]
    end
    Auth -- "sign in<br/>(fails offline: keep playing)" --> AuthSvc
    RC -- "fetch once after sign-in" --> RCS
    CloudSave -- "push at checkpoints:<br/>every 60 s, pause, leave Level<br/>(fails offline: stay dirty, retry)" --> CS
    CS -- "pull on first sync per player;<br/>MostProgressRule picks the winner" --> CloudSave
```
Reinstall or new phone: the token is gone, so Bootstrap signs in as a new anonymous player. **Sign in** in Settings → same Player ID as before → `CloudSave` pulls `progress` → the cloud save has more DNA/sec, so it replaces the phone's → Home shows the old DNA.

## Analytics and Game Override (Milestone 7)
UGS Analytics, environment **`development`**. The event plan (6 custom events, their parameters and the question each answers, and the funnel) is in [`EVENTS.md`](EVENTS.md).

- **Consent:** set to Granted in `Bootstrap` right after sign-in, before the first event (a "Share analytics" toggle in Settings comes in the privacy lesson).
- **Wrapper:** `IAnalyticsService` / `UgsAnalytics` in `Services/Analytics/`, one event class per event in `Services/Analytics/Events/`. Screens and systems call only `Services.Analytics` (`TapPowerBought`, `OrganismLevelledUp`, `UpgradeBought`…); the Game assembly doesn't reference the Analytics SDK at all.
- **Game Override:** `Tap Power test` on the Remote Config key `tap_base_power`: 50% of players get 2 DNA per tap instead of 1. Bootstrap sends the player's `assignmentId` (and the value they got) as `config_assigned`. Hypothesis: see `DECISIONS.md`.

**Event Browser** (development): our events arriving as valid events.

![Event Browser with Cell Clicker's custom events](docs/screenshots/m7-event-browser.png)

**Funnel** (Analytics → Funnels): `gameStarted → play_pressed → tap_power_bought → organism_level_up (Bacterium) → upgrade_bought`.

![Cell Clicker funnel in the UGS Dashboard](docs/screenshots/m7-funnel.png)

## When the phone interrupts (Milestone 8)
- **Survives a kill:** `SaveSystem` writes the save when the game loses focus (`OnApplicationFocus(false)`) and when it is paused (`OnApplicationPause(true)`), as well as every 5 s and when leaving the Level. Focus loss saves only to the phone; pause also starts the cloud upload.
- **Pause on return:** coming back to the Level from the background shows a *Paused* screen until the player taps *Resume* (`PauseScreenUI`, `Time.timeScale = 0`). DNA/sec counts game time (`Time.deltaTime`), so nothing runs behind the pause screen. The time away is paid once, as Offline Earnings.
- **Return reminder:** one local notification when Offline Earnings are full (2 hours after leaving), only between 09:00 and 22:00 (Android can deliver up to an hour late, so anything after 21:00 moves to 09:00), cancelled when the player comes back (`ReturnReminder`, `INotificationService` / `AndroidNotifications`, channel *Reminders*). The game asks "Want a reminder?" on Home after the first Organism, and only "Yes" opens Android's permission dialog. Settings has a *Reminders* toggle. The rule and the reasons: `DECISIONS.md`.
- **Haptics:** `IHapticsService` / `AndroidHaptics` calls Android's `VibrationEffect` through `AndroidJavaObject`. *Vibration* in Settings turns all of it off.

| Moment | Strength | Vibration |
| --- | --- | --- |
| Hive tap, Settings toggles, Resume, "Yes, remind me" | Light | 12 ms, soft |
| Organism Level, Tap Power or Upgrade bought | Medium | 25 ms |
| New Organism recruited | Heavy | 45 ms, full strength |

- **Permissions:** every permission in the final manifest and who added it: [`PERMISSIONS.md`](PERMISSIONS.md).

**Video (survives a kill, 25 s):** https://youtube.com/shorts/fRsRuHwFWsA ([file](docs/videos/m8-survives-kill.mp4)). Recruit Volvox (3.11K → 34.6K DNA/sec), swipe the game away, open it again: the DNA and the Organism are still there.

<img src="docs/screenshots/m8-notification.png" alt="The return reminder on a phone" width="300">

## A rewarded ad (Milestone 9)
Google Mobile Ads 11.8.0, with Google's **test** IDs only. Setup steps and what the sample code got wrong: [`INTEGRATION.md`](INTEGRATION.md).

- **The offer:** a *Watch ad* button in the Level, between the two shop buttons, that pays 5 minutes of the player's DNA/sec. It shows the exact amount, and is there only while an ad is loaded and the player has an Organism. With no internet the game plays as usual.
- **The reward:** paid only in the SDK's reward callback, then saved at once. Closing the ad early pays nothing. The next ad loads when the last one closes.
- **Service:** `IAdsService`, created in Bootstrap: `AdMobAdsService` on Android (the only file that uses Google's SDK), `DummyAdsService` in the Editor (waits 2 seconds, then pays).
- **Tuning:** the reward is in `Assets/Game/Data/Rewarded Ad.asset`.
- **Permissions:** what the ad SDK added is in [`PERMISSIONS.md`](PERMISSIONS.md).

**Video (watch an ad, 26 s):** https://youtube.com/shorts/SR97X1KQfnI ([file](docs/videos/m9-rewarded-ad.mp4)). Tap *Watch ad* with 101M DNA, watch the test ad to the end, close it: +12.1M DNA (5 minutes at 40.3K DNA/sec), 114M in total.
