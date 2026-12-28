# Permissions

Every permission in the final merged manifest of the Android release build of 2026-12-28 (Milestone 8, target SDK 36, minimum SDK 29).

| Permission | Who added it | Why the game needs it | Does the player see a dialog? |
| --- | --- | --- | --- |
| `android.permission.INTERNET` | Unity, because the Unity Gaming Services packages (Authentication, Cloud Save, Remote Config, Analytics) make web requests | Sign-in, cloud save, Remote Config values, analytics events. The game still plays offline. | No (install-time) |
| `android.permission.ACCESS_NETWORK_STATE` | Unity, because our code reads `Application.internetReachability` (`UgsAuth`) | To know if the phone is offline, so signing in and accounts can say "No connection" instead of failing. | No (install-time) |
| `android.permission.VIBRATE` | Unity, because our code calls `Handheld.Vibrate()` (`AndroidHaptics`) | Haptics. The `VibrationEffect` calls through `AndroidJavaObject` need it too, but Unity can't see those (Java names are only strings), so it is the `Handheld.Vibrate()` fallback that brings the permission in. | No (install-time). *Vibration* in Settings turns it off. |
| `android.permission.POST_NOTIFICATIONS` | The Mobile Notifications package (`com.unity.mobile.notifications` 2.5.0) | The return reminder. | Yes, on Android 13+, only after the player says yes to our own "Want a reminder?" |
| `com.Xision.CellClicker.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` | AndroidX (`androidx.core:core:1.9.0`), a library Unity adds to every Android build | Not a phone permission: a private one the app declares for itself, so other apps can't send messages to its internal receivers. | No |

## What we don't ask for
- **`SCHEDULE_EXACT_ALARM` / `USE_EXACT_ALARM`:** "Schedule at exact time" is off in Project Settings > Mobile Notifications. A reminder can be a few minutes late.
- **`RECEIVE_BOOT_COMPLETED`:** "Reschedule on Device Restart" is off. If the phone restarts before the reminder shows, that reminder is lost, which is fine for a reminder a few hours ahead.
- **`AD_ID`:** no ads in the game yet.

## How to check it again
After an Android release build, in `Cell Clicker/Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/`:
- The final manifest: `intermediates/merged_manifests/release/processReleaseManifest/AndroidManifest.xml`, search for `uses-permission`.
- Who added each line: `outputs/logs/manifest-merger-release-report.txt`, the `ADDED from` line under each permission. `[:unityLibrary]` is Unity itself, `[:unityLibrary:mobilenotifications.androidlib]` is the notifications package.
