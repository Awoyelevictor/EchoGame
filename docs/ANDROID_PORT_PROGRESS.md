# Android Port Progress

Branch: `android-port`
Game working title: **THE LAST SIGNAL**
Unity version recorded by the project: `6000.6.5f1`

## Verified project configuration

- Product name: `THE LAST SIGNAL`.
- Android application identifier: `com.awoyelevictor.thelastsignal`.
- Default screen orientation: landscape; portrait and portrait-upside-down autorotation are disabled, both landscape directions are allowed.
- Android minimum SDK: 26.
- Android target architecture: ARM64.
- Android Internet permission is enabled for LAN networking.
- Mobile URP quality tier is selected for Android (0.8 render scale, no MSAA, no opaque/depth texture requirement, no additional-light shadows).
- `Dungeon_Main.unity` is the production entry scene; `Sandbox_Test.unity` is excluded from player builds.
- The app icon is **not yet assigned** to the Android Player Settings icon slots. A final icon asset still needs to be created, imported, and assigned.

These are project-setting checks only. They do not prove that Unity can compile or that the game runs correctly on a phone.

## Android groundwork present (not yet build-verified)

- `Assets/Scripts/Player/MobileTouchControls.cs` provides a left-thumb movement pad, right-thumb camera look, and touch buttons for jump, sprint, echo, interact, drop, and pause.
- `PlayerController.cs` routes Android movement/look/jump/sprint/echo input through the touch controller while retaining the desktop input path.
- `PlayerInteraction.cs` routes Android interact/drop actions through touch input.
- `LobbyMenuUI.cs` provides an Android-first menu with **PLAY SOLO / HOST LAN**, LAN address entry/join, settings, and quit.
- Solo and LAN use the existing Fish-Net Tugboat UDP transport; Android's menu does not expose Steam lobby actions.
- A physical-device checklist is maintained in `docs/ANDROID_DEVICE_QA.md`.

All of the above code changes remain uncompiled by Unity and untested on a physical Android device. Touch hit targets, safe areas, camera sensitivity, menu behavior, and actual landscape presentation still require device QA.

## Current build blocker: Steam is coupled to shared networking

The source audit confirms:

1. `NetworkSession.cs` directly imports Steamworks types, requires `SteamLobbyManager`, and subscribes to Steam lobby events.
2. `NetworkBootstrap.cs` directly references `SteamManager` and `FishySteamworks`, and its current transport setup uses Multipass with Tugboat and FishySteamworks.
3. `EchoProtocol.Networking.asmdef` references both `com.rlabrecque.steamworks.net` and `FishySteamworks`.
4. The generated `NetworkRig.prefab` serializes SteamManager, SteamLobbyManager, and FishySteamworks components.

Therefore, hiding Steam buttons in the Android menu is not enough. Simply removing the Steam package or excluding its assembly could break compilation, prefab loading, or shared Fish-Net networking. The Steam/desktop path must be separated from the platform-neutral session and Tugboat LAN path, and the generated network rig must be updated consistently.

## Implementation gates

1. Complete a platform-safe split between shared Fish-Net/Tugboat networking and desktop-only Steam lobby/transport code. Preserve desktop Steam support where possible.
2. Regenerate/update the network rig prefab and audit serialized references and all Steam type references.
3. Add and assign the final Android launcher icon, then audit graphics, audio, texture import settings, permissions, and Android Player Settings.
4. Open the project in Unity `6000.6.5f1` with Android Build Support, resolve actual compiler/import errors, and produce a development APK.
5. Install and test offline single-player on a physical Android device in landscape.
6. Test LAN host/join on two Android devices before considering internet multiplayer.

## Story conversion status

The source game is still the Echo Protocol relic/echo prototype. The intended school-party / woods-tunnel found-footage story, handheld camera evidence system, camera battery, and story-specific monster progression have **not** been implemented. The design direction is recorded in `docs/LAST_SIGNAL_STORY_AND_GAMEPLAY.md`; it remains a separate major gameplay/content milestone after the Android foundation is stable.

## APK size policy

Tracked source size is not a reliable APK estimate. Unity runtime, IL2CPP, shaders, native libraries, and packages contribute substantially. Measure the actual development and release APKs after a successful build; do not publish an estimated size as a measured result. Keep optional chapters and large cinematic media out of the base install where practical.
