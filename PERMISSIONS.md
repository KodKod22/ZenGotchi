# Permissions

Every permission in the final merged manifest, and who added it.
Checked on 2026-12-20 in the packaged `AndroidManifest.xml` and in
`manifest-merger-debug-report.txt` (development build, min API 29, target API 36).

| Permission | Added by | Kind | Why the game needs it |
| --- | --- | --- | --- |
| `VIBRATE` | Me, in `Assets/Plugins/Android/AndroidManifest.xml` | Install-time | Haptics. `AndroidHaptics` calls the vibrator through JNI, so Unity can't see that it is needed |
| `INTERNET` | Unity, in its generated manifest | Install-time | Sign-in, Cloud Save, Remote Config and Analytics |
| `POST_NOTIFICATIONS` | The Mobile Notifications package 2.5.0 (`mobilenotifications.androidlib`) | Runtime, Android 13+ | The study reminder. Asked only after our own question, and the game works without it |
| `com.kodyagin.zengotchi.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` | `androidx.core` 1.9.0 | Signature, internal | Protects the app's own broadcast receivers from other apps. The player never sees it |

## Not in the manifest, on purpose

- `SCHEDULE_EXACT_ALARM`: a reminder can be late (Android gave it a window of up to an hour), so exact alarms stay off.
- `RECEIVE_BOOT_COMPLETED`: "Reschedule on Device Restart" is off. The price: a reminder is lost if the phone restarts before it shows.
