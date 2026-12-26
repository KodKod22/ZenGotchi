# Permissions

Every permission in the final merged manifest, and who added it.
Checked on 2026-12-27 in the packaged `AndroidManifest.xml` and in
`manifest-merger-debug-report.txt` (development build, min API 29, target API 36).

| Permission | Added by | Kind | Why the game needs it |
| --- | --- | --- | --- |
| `VIBRATE` | Me, in `Assets/Plugins/Android/AndroidManifest.xml` | Install-time | Haptics. `AndroidHaptics` calls the vibrator through JNI, so Unity can't see that it is needed |
| `INTERNET` | Unity, in its generated manifest. The ad SDK asks for it too | Install-time | Sign-in, Cloud Save, Remote Config, Analytics and ads |
| `ACCESS_NETWORK_STATE` | Unity, in its generated manifest, since the ad SDK was added. The ad SDK asks for it too | Install-time | Checking if there is a network |
| `com.google.android.gms.permission.AD_ID` | The ad SDK (`play-services-ads-api` 25.6.0) | Install-time | Reading the phone's advertising ID |
| `ACCESS_ADSERVICES_AD_ID` | The ad SDK (`play-services-ads-api` 25.6.0) | Install-time | The advertising ID, through Android's own ad services |
| `ACCESS_ADSERVICES_ATTRIBUTION` | The ad SDK (`play-services-ads-api` 25.6.0) | Install-time | Measuring which ads led to an action |
| `ACCESS_ADSERVICES_TOPICS` | The ad SDK (`play-services-ads-api` 25.6.0) | Install-time | Topics of interest, for choosing ads |
| `WAKE_LOCK` | The ad SDK's libraries (`play-services-measurement-sdk-api` 20.1.2, `androidx.work` 2.7.0) | Install-time | Keeping the processor awake during a background task |
| `FOREGROUND_SERVICE` | The ad SDK's library `androidx.work` 2.7.0 | Install-time | Background tasks. Our code doesn't use it |
| `POST_NOTIFICATIONS` | The Mobile Notifications package 2.5.0 (`mobilenotifications.androidlib`) | Runtime, Android 13+ | The study reminder. Asked only after our own question, and the game works without it |
| `com.kodyagin.zengotchi.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` | `androidx.core` 1.10.1 | Signature, internal | Protects the app's own broadcast receivers from other apps. The player never sees it |

## Also added by the ad SDK

- `APPLICATION_ID` (meta-data): the app ID from the plugin's settings, Google's sample.
- `com.google.android.gms.ads.AdActivity`: the full-screen activity that shows the ad.

## Not in the manifest, on purpose

- `SCHEDULE_EXACT_ALARM`: a reminder can be late (Android gave it a window of up to an hour), so exact alarms stay off.
- `RECEIVE_BOOT_COMPLETED`: "Reschedule on Device Restart" is off. The price: a reminder is lost if the phone restarts before it shows.
