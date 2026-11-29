# THE LAST SIGNAL — Android Device QA Checklist

This checklist is for the first real Unity Android build. Do not mark a check complete until it has been performed on a physical device.

## Build gate
- [ ] Open the project with Unity 6000.6.5f1 and Android Build Support (SDK/NDK + OpenJDK) installed.
- [ ] Switch the active build target to Android.
- [ ] Confirm the Android package ID is `com.awoyelevictor.thelastsignal`.
- [ ] Confirm ARM64 is enabled and `Dungeon_Main.unity` is the first enabled build scene.
- [ ] Build a Development APK and save the complete Editor log.
- [ ] Install the APK on a physical Android phone; record APK size and first-launch download/install size.

## Offline play
- [ ] App launches without Steam installed or running.
- [ ] Android main menu shows THE LAST SIGNAL and offers solo/LAN entry.
- [ ] PLAY SOLO / HOST LAN enters the waiting room and starts a match.
- [ ] Player spawns with camera and flashlight/audio functioning.
- [ ] Left thumb pad moves in all directions without sticking after release.
- [ ] Right thumb drag rotates the camera smoothly without moving the player.
- [ ] Jump, sprint, echo, interact, drop, and pause controls respond.
- [ ] Pause menu can open, resume, and leave the match.
- [ ] No keyboard or mouse is required for the playable loop.
- [ ] No fatal exceptions, missing shader/pink materials, or persistent audio issues.

## LAN multiplayer
- [ ] Connect two Android devices to the same Wi-Fi network.
- [ ] Device A hosts a LAN match.
- [ ] Device B joins using Device A's LAN IP address.
- [ ] Both devices see the same players, monster, relics, and match state.
- [ ] Host leaving produces a clear client-side disconnect state.
- [ ] Repeat with four devices if available.

## Performance and size
- [ ] Record first-launch time, average frame rate, and worst observed frame rate.
- [ ] Check thermal behavior and memory use after a 15-minute session.
- [ ] Record the APK file size and installed app size separately.
- [ ] Repeat a Release build after Development build issues are resolved.
- [ ] Test on at least one lower/mid-range Android device before release.

## Evidence to retain
- Unity Editor build log.
- Android logcat from launch and from any crash.
- APK file size and installed size.
- Screen recording of movement, interactions, pause, and LAN join.
- Device model, Android version, and graphics API used.

**Release rule:** no Android release is considered complete until the build gate, offline play, and performance checks pass. LAN is a separate multiplayer milestone and must be verified independently.
