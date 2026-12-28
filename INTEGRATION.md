# Google Mobile Ads: how it's integrated

| | |
| --- | --- |
| Plugin | Google Mobile Ads for Unity (`com.google.ads.mobile`) **11.8.0**, from OpenUPM, pinned in `Packages/manifest.json` |
| Comes with it | External Dependency Manager (`com.unity.external-dependency-manager`) 2.1.1 |
| Android library | `com.google.android.gms:play-services-ads:25.6.0` |
| Unity | 6000.6.7f1, minimum SDK 29, target SDK 36 |
| Docs checked | [Set up](https://developers.google.com/admob/unity/quick-start) and [Rewarded ads](https://developers.google.com/admob/unity/rewarded), both last updated 2026-12-22, read on 2026-12-28 |
| IDs | Google's **test** IDs only. App ID `ca-app-pub-3940256099942544~3347511713`, rewarded unit `ca-app-pub-3940256099942544/5224354917`. |

## Steps
1. **Registry and package:** in `Packages/manifest.json`, the scoped registry OpenUPM (`https://package.openupm.com`, scope `com.google`) and `"com.google.ads.mobile": "11.8.0"`. Unity then wrote both packages into `packages-lock.json`. (In the Editor: Project Settings > Package Manager, then Package Manager > My Registries.)
2. **App ID:** Google's sample Android app ID in *Assets > Google Mobile Ads > Settings*, saved in `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset`.
3. **Service:** `IAdsService` in `Assets/Game/Scripts/Services/Ads/`, with `AdMobAdsService` on Android (the only file with Google's `using` lines) and `DummyAdsService` in the Editor. `Bootstrap` creates one of them as `Services.Ads` and calls `Initialize()`.
4. **Placement:** the *Watch ad* button in the Level (`RewardedAdUI`), added with **Cell Clicker > Add Rewarded Ad Button**. The reward (5 minutes of DNA/sec) is in `Assets/Game/Data/Rewarded Ad.asset`.
5. **First Android build:** the plugin and the dependency manager wrote these files. All of them are committed, so a clean pull builds:
   - `Assets/Plugins/Android/`: `mainTemplate.gradle`, `settingsTemplate.gradle`, `gradleTemplate.properties`
   - `Assets/GoogleMobileAds/link.xml`, `Assets/StreamingAssets/GoogleMobileAds/`
   - `ProjectSettings/AndroidResolverDependencies.xml`, `ProjectSettings/ExternalDependencyManager*`
6. **Permissions:** `PERMISSIONS.md` updated from the merged manifest of the release build.

**Not mentioned in Google's setup page:** the first build turns on custom Gradle templates by itself and adds the Android libraries to `mainTemplate.gradle`. No `.aar` files are copied into the project.

## How the service follows Google's rules
- **Start once:** `MobileAds.Initialize` runs once, from Bootstrap.
- **One ad, one show:** when an ad closes or fails to show, the old one is destroyed and the next one loads.
- **Reward only in the callback:** DNA is added only from `Show`'s reward callback. Closing the ad early pays nothing.
- **Main thread:** Google raises its events on a background thread, so each one goes into a queue that `Update` runs.
- **No endless loading:** after a failed load, 3 retries, 30 seconds apart, and one more try when the player comes back to the game.
- **The pause screen** (`PauseScreenUI`) doesn't open for an ad: Android pauses the game under the ad, but the player never left.

## What the sample code got wrong
**The lesson's sample `AdMobAdsService` keeps a loaded ad forever.** It loads a new ad only after a show or a failed load. Someone who taps the Hive for over an hour before watching an ad would be offered one that has expired.
- **The doc line that fixed it** ([Rewarded ads](https://developers.google.com/admob/unity/rewarded)): "Because ads expire after an hour, you should clear this cache and reload with new ads every hour."
- **Our fix:** `AdMobAdsService` remembers when the ad loaded and replaces it after 55 minutes.

**The sample also adds the service to the Bootstrap object** (`gameObject.AddComponent`). In our game Bootstrap's scene closes when Home opens, which would destroy the ads service before any ad is shown. Unity's `Object.DontDestroyOnLoad` keeps an object across scene loads, so `Bootstrap` puts the service on its own `Ads` object and calls that.
