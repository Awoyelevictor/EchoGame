# Android Compatibility Audit

Audit date: 2026-11-29
Target branch: android-port
Source baseline: main

## Confirmed strengths

- Unity project version: 6000.6.5f1.
- The main gameplay scene is registered: Assets/Scenes/Dungeon_Main.unity.
- The project already contains a Mobile URP asset and a Mobile quality tier.
- Android's default quality tier is set to Mobile.
- The Input System asset includes some Touchscreen bindings.
- LAN/local play is implemented through Fish-Net Tugboat and the host/join APIs exist.
- The project contains an offline sandbox guard and PlayMode offline tests.
- The repository is predominantly source/configuration and procedural content; the current tracked tree is about 1.75 MB of blobs. This is NOT the eventual installed game size.

## Android blockers / work required

### 1. Steam dependency is wired into the shared networking assembly

`Assets/Scripts/Networking/EchoProtocol.Networking.asmdef` references both Steamworks.NET and FishySteamworks. Shared files `NetworkBootstrap.cs` and `NetworkSession.cs` directly reference Steam types. The Steam files are mixed into the same assembly as cross-platform LAN code. This needs a deliberate assembly/platform split or conditional compilation before an Android player build can be considered safe.

### 2. Touch input is not yet a usable mobile control scheme

The Input System asset contains Touchscreen bindings, but `PlayerController.cs` still gates looking on a locked desktop cursor and checks Keyboard/Mouse directly for menu/click behaviour. There is no verified on-screen joystick/look area/action-button UI in the audited player controller. A proper touch control layer is required.

### 3. Android identity is still Unity's template identifier

`ProjectSettings/ProjectSettings.asset` currently has Android application identifier `com.UnityTechnologies.com.unity.template.urpblank`. It must be changed to a unique production package ID before distribution.

### 4. Build configuration needs release validation

The project currently has Android ARM64 selected and IL2CPP configured, but no verified Android build is present. Build settings, signing, minimum/target SDK, stripping, managed code stripping, and release compression must be validated in Unity.

### 5. Multiplayer milestones must be separated

- Offline solo: should not require any network service or Steam initialization.
- Local Wi-Fi/LAN: validate Tugboat host/join on two real Android devices on the same Wi-Fi/hotspot.
- Online: Steam P2P is desktop-oriented in this project. Choose and integrate an Android-supported transport/service only after LAN is stable; do not represent it as working yet.

## Package-size strategy

- Keep the initial build to one polished vertical-slice map.
- Do not add large cinematic video files to the APK; stream/download the intro or use a highly compressed short clip where appropriate.
- Prefer procedural/low-poly geometry and carefully budgeted textures over large high-resolution asset packs.
- Use compressed audio, remove unused samples/test content from player builds, and strip unused code/shaders after confirming compatibility.
- Keep optional chapters and high-resolution extras downloadable separately if needed.
- Record APK and installed size from actual release builds; Git repository size is not a proxy for either.

## Recommended implementation order

1. Split Steam-only code from shared Fish-Net/LAN networking without disabling LAN on Android.
2. Add a mobile touch input layer and remove desktop cursor assumptions from mobile.
3. Set the game's package identity and Android player settings.
4. Add mobile graphics/performance presets and validate the Mobile URP configuration.
5. Build arm64 APK and fix compile/runtime issues.
6. Test offline solo on device, then two-device LAN, then decide online transport.

No Android build or physical-device test has been completed as part of this audit.
