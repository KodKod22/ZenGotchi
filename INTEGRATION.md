# Google Mobile Ads integration

Plugin: Google Mobile Ads for Unity 11.8.0 (OpenUPM), External Dependency Manager 2.1.1.
Checked on 2026-12-27 against Google's pages:
[setup](https://developers.google.com/admob/unity),
[RewardedAd reference](https://developers.google.com/admob/unity/reference/class/google-mobile-ads/api/rewarded-ad),
[migration](https://developers.google.com/admob/unity/migration).

## Steps
1. Added the OpenUPM scoped registry (`com.google`) and installed the package.
2. Enabled auto-resolution. The resolver wrote the Android libraries into the Gradle templates in
   `Assets/Plugins/Android`.
3. Set Google's sample app ID in Assets → Google Mobile Ads → Settings.
4. Built once: the game started, and the app ID was in the final manifest.
5. Added `IAdsService`, `AdMobAdsService` (Android) and `DummyAdsService` (Editor), started in `Bootstrap`.
6. Added the "Watch ad +10" button to the level result window.

## Test IDs only
Google's sample app ID and test rewarded unit. No AdMob account and no real IDs in the repo.

## What the AI got wrong
Claude said that a missing Google class means the libraries were never downloaded, because nobody
ran Force Resolve. In this version the resolver only lists them in `mainTemplate.gradle`, and Gradle
downloads them during the build. Google's setup page names the same file for adding them by hand:
the `dependencies` block of `Assets/Plugins/Android/mainTemplate.gradle`.
So the Gradle templates must be committed.

## Changed from the lesson code
Closing an ad also calls `OnApplicationPause(false)`, where the service tries to load again. The
`showing` flag stops that reload from destroying the ad before its reward arrives.
