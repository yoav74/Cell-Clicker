# Permissions

Every permission in the final merged manifest of the Android release build of 2026-12-28 (Milestone 9, target SDK 36, minimum SDK 29).

| Permission | Who added it | Why the game needs it | Does the player see a dialog? |
| --- | --- | --- | --- |
| `android.permission.INTERNET` | Unity, because the Unity Gaming Services packages (Authentication, Cloud Save, Remote Config, Analytics) make web requests. The ad SDK asks for it too. | Sign-in, cloud save, Remote Config values, analytics events, loading ads. The game still plays offline. | No (install-time) |
| `android.permission.ACCESS_NETWORK_STATE` | Unity, because our code reads `Application.internetReachability` (`UgsAuth`) | To know if the phone is offline, so signing in and accounts can say "No connection" instead of failing. | No (install-time) |
| `android.permission.VIBRATE` | Unity, because our code calls `Handheld.Vibrate()` (`AndroidHaptics`) | Haptics. The `VibrationEffect` calls through `AndroidJavaObject` need it too, but Unity can't see those (Java names are only strings), so it is the `Handheld.Vibrate()` fallback that brings the permission in. | No (install-time). *Vibration* in Settings turns it off. |
| `android.permission.POST_NOTIFICATIONS` | The Mobile Notifications package (`com.unity.mobile.notifications` 2.5.0) | The return reminder. | Yes, on Android 13+, only after the player says yes to our own "Want a reminder?" |
| `com.Xision.CellClicker.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` | AndroidX (`androidx.core:core:1.10.1`), a library Unity adds to every Android build (the ad SDK raised its version) | Not a phone permission: a private one the app declares for itself, so other apps can't send messages to its internal receivers. | No |
| `com.google.android.gms.permission.AD_ID` | **Ad SDK** (`play-services-ads-api:25.6.0`) | Lets the SDK read the phone's advertising ID, used to choose ads and measure them. Google Play's Data safety form asks about it. | No (install-time). The player can delete the ID in the phone's settings. |
| `android.permission.ACCESS_ADSERVICES_AD_ID` | **Ad SDK** (`play-services-ads-api:25.6.0`) | The same advertising ID, through Android's Privacy Sandbox. | No (install-time) |
| `android.permission.ACCESS_ADSERVICES_ATTRIBUTION` | **Ad SDK** (`play-services-ads-api:25.6.0`) | Privacy Sandbox: measures if an ad led to an install or a purchase. | No (install-time) |
| `android.permission.ACCESS_ADSERVICES_TOPICS` | **Ad SDK** (`play-services-ads-api:25.6.0`) | Privacy Sandbox: broad interest topics from the phone, used to choose ads. | No (install-time) |
| `android.permission.WAKE_LOCK` | **Ad SDK** (`play-services-measurement-sdk-api:20.1.2`, which it brings in) | Keeps the phone awake for a moment while the SDK finishes background work. Our code doesn't use it. | No (install-time) |
| `android.permission.FOREGROUND_SERVICE` | **Ad SDK** (`androidx.work:work-runtime:2.7.0`, which it brings in) | Part of Android's WorkManager library, which runs the SDK's background jobs. Our code never starts a foreground service. | No (install-time) |

## What else the ad SDK added to the manifest
Not permissions, but in the same merged manifest. "Ad SDK" is the Google Mobile Ads plugin 11.8.0 and the Android libraries it brings in.

| Entry | Added by | What it's for |
| --- | --- | --- |
| `meta-data` `com.google.android.gms.ads.APPLICATION_ID` | The plugin (`GoogleMobileAdsPlugin.androidlib`), from *Assets > Google Mobile Ads > Settings* | The AdMob app ID. Google's sample ID, not a real one. Without it the app crashes at launch. |
| `meta-data` `com.google.unity.ads.UNITY_VERSION` | The plugin (`GoogleMobileAdsPlugin.androidlib`) | Tells the SDK the Unity version. |
| `meta-data` `…ads.flag.OPTIMIZE_INITIALIZATION`, `…ads.flag.OPTIMIZE_AD_LOADING` | `play-services-ads-api` | Start the SDK and load ads off the main thread. |
| `activity` `com.google.android.gms.ads.AdActivity` | `play-services-ads-api` | The full-screen ad. |
| `activity` `…ads.OutOfContextTestingActivity`, `…ads.NotificationHandlerActivity` | `play-services-ads-api` | The SDK's own testing and notification screens. We don't open them. |
| `provider` `…ads.MobileAdsInitProvider`, `service` `…ads.AdService` | `play-services-ads-api` | The SDK's start-up and background work. |
| `queries` (web links, custom tabs, calendar, SMS, phone, `com.android.vending`) | `play-services-ads-api`, `com.google.android.play:hsdp` | Lets the SDK see which apps can open an ad's link, including Google Play. |
| `activity` `…play.core.hsdp.service.HsdpShimActivity` | `com.google.android.play:hsdp` | Google Play screens opened from an ad. |
| `activity` `…gms.common.api.GoogleApiActivity`, `meta-data` `com.google.android.gms.version` | `play-services-base`, `play-services-basement` | Google Play services basics. |
| `androidx.work.*` services and receivers | `androidx.work:work-runtime` | WorkManager, the SDK's background jobs. |
| `provider` `androidx.startup.InitializationProvider`, with `androidx.work.WorkManagerInitializer` | `androidx.work:work-runtime` | Starts WorkManager when the app opens. Other AndroidX libraries in the build use the same provider. |
| `service` `androidx.room.MultiInstanceInvalidationService` | `androidx.room:room-runtime` | WorkManager's small database. |
| `uses-library` `android.ext.adservices`, `org.apache.http.legacy` | `androidx.privacysandbox.ads`, the plugin's `googlemobileads-unity.aar` | Optional system libraries the SDK uses when the phone has them. |

## What we don't ask for
- **`SCHEDULE_EXACT_ALARM` / `USE_EXACT_ALARM`:** "Schedule at exact time" is off in Project Settings > Mobile Notifications. A reminder can be a few minutes late.
- **`RECEIVE_BOOT_COMPLETED`:** "Reschedule on Device Restart" is off. If the phone restarts before the reminder shows, that reminder is lost, which is fine for a reminder a few hours ahead. WorkManager (from the ad SDK) asks for it too, but Google's ads library removes it again (the `REJECTED` line in the merge report).

## How to check it again
After an Android release build, in `Cell Clicker/Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/`:
- The final manifest: `intermediates/merged_manifests/release/processReleaseManifest/AndroidManifest.xml`, search for `uses-permission`.
- Who added each line: `outputs/logs/manifest-merger-release-report.txt`, the `ADDED from` line under each permission. `[:unityLibrary]` is Unity itself, `[:unityLibrary:mobilenotifications.androidlib]` is the notifications package, `[com.google.android.gms:…]` is the ad SDK. WorkManager and Room (`[androidx.work:…]`, `[androidx.room:…]`) come in with the ad SDK.
