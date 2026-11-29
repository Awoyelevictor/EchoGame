# Android Port Progress

Branch: `android-port`
Game working title: **THE LAST SIGNAL**

## Completed
- Added the Android porting plan and compatibility audit.
- Changed the Android application identifier to `com.awoyelevictor.thelastsignal`.
- Enabled the Android Internet permission, required for UDP/LAN networking.
- Confirmed Android minimum SDK is 26 and ARM64 is selected.
- Confirmed a Mobile URP asset/quality tier exists and is selected as the Android default.
- Confirmed Fish-Net Tugboat local/LAN host and join methods already exist.

## Verified blockers (not yet fixed)
1. **Steam is coupled to shared networking.** `NetworkSession.cs` directly imports Steamworks types and requires `SteamLobbyManager`; `NetworkBootstrap.cs` directly references `SteamManager` and `FishySteamworks`. The shared networking asmdef also references both Steam assemblies. Removing the Steam plugin or excluding its assembly without refactoring these dependencies would break compilation or the networking rig.
2. **Touch bindings are only partial input plumbing.** The Input System asset contains Touchscreen bindings, but `PlayerController.cs` still gates look input on a locked desktop cursor and reads Escape/left mouse directly. There is no verified on-screen virtual joystick, look surface, or mobile action-button UI wired into the controller.
3. **No Android build has been produced or device-tested.** Existing ARM64/mobile quality settings do not prove the project compiles or performs on Android.

## Implementation order
1. Decouple Steam lobby/session code behind a platform-neutral session interface while retaining Fish-Net and Tugboat on Android. Keep Steam-only code available for supported desktop builds.
2. Add touch controls that feed the existing movement/look/action logic; preserve keyboard/mouse controls on desktop.
3. Audit scene/prefab references, Android permissions, graphics APIs, texture/audio import settings, and mobile quality settings.
4. Build a development APK, resolve compile/build errors, then test offline single-player on a physical Android device.
5. Test LAN host/join on two Android devices. Only after LAN is stable should an Android-compatible internet transport be selected.

## Size policy
The source repository's tracked files are not a useful APK-size estimate. Measure the actual development and release APKs after the first successful Android build. Keep optional chapters and large cinematic media out of the base install where practical. Do not claim a final size until a real build is measured.
