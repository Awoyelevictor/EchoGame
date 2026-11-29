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


## Android gameplay implementation added (not yet build-verified)
- Added `Assets/Scripts/Player/MobileTouchControls.cs`, compiled only for Android. It provides a left-thumb virtual movement pad, right-thumb camera look, and touch buttons for jump, sprint, echo, interact, drop, and pause.
- Wired the mobile movement/look/jump/sprint/echo inputs into `PlayerController.cs`; desktop keyboard/mouse code remains behind the non-Android path.
- Wired touch interact/drop buttons into `PlayerInteraction.cs`.
- Added an Android-first main menu in `LobbyMenuUI.cs` with **PLAY SOLO / HOST LAN**, LAN IP join, settings, and quit. Solo uses the existing local Tugboat host path, so it does not depend on Steam.
- Clamped menu card widths for narrow screens.

## Important verification status
These are source changes only. They have passed repository-level text checks for balanced C# braces and preprocessor directives, but **have not yet been compiled by Unity or tested on a phone**. Touch sensitivity, button hit targets, safe areas, pause-menu behavior, and portrait/landscape layout still need device QA. The existing Steam types and transport remain in the project; Android does not expose Steam lobby actions in its main menu, but a full Steam assembly split is still pending.


## Product identity and first asset-size audit
- Unity product name is now `THE LAST SIGNAL`.
- Repository tree currently contains 458 tracked blobs totaling approximately 1.77 MB. The largest tracked asset is the main scene at about 283 KB; no tracked blob currently exceeds 1 MB.
- This suggests the project is relying heavily on procedural/compact content rather than bundled high-resolution media. It does **not** predict APK size: Unity runtime, IL2CPP, shaders, native libraries, and package dependencies contribute substantial build size.
- Android main menu now presents the game as THE LAST SIGNAL and prioritizes solo/LAN entry rather than Steam.

- Excluded `Sandbox_Test.unity` from player builds while keeping it in the repository for development; `Dungeon_Main.unity` remains the production entry scene.
- Verified the Mobile quality tier is selected for Android and uses the mobile URP asset at 0.8 render scale, no MSAA, no opaque/depth texture requirement, and no additional-light shadows. These are configuration observations, not measured frame-rate results.

- Added a stable Unity `.meta` GUID for the new touch-control script.
- Improved Android waiting-room sizing for narrow screens and removed the desktop-only mouse/Escape pause hint; the touch overlay now supplies the pause entry point.
- Added a physical-device test checklist at `docs/ANDROID_DEVICE_QA.md`.
- Recorded the intended found-footage school/tunnel story and camera gameplay direction at `docs/LAST_SIGNAL_STORY_AND_GAMEPLAY.md`. The current relic/echo prototype has not yet been converted to that design.
