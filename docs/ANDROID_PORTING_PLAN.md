# Android Port Plan — THE LAST SIGNAL

This document tracks the Android conversion of the EchoGame Unity 6 vertical slice. The existing `main` branch is preserved; Android work belongs on `android-port`.

## Product targets

- Platform: Android phones, portrait-independent landscape gameplay.
- Modes: offline solo first; local Wi-Fi/LAN co-op next; online co-op after Android transport is proven.
- Performance: scalable URP settings, stable frame pacing, conservative memory use, touch-first controls.
- Distribution: arm64 APK for testing; AAB for Google Play when ready.
- Content strategy: small base install with optional downloadable chapters/assets only if needed.

## Size budget (engineering targets, not measured build results)

- Initial playable APK target: 150–250 MB if the content allows; stretch target below 150 MB after profiling.
- Avoid shipping duplicate texture/audio formats, editor/test assets, unused shaders, and desktop-only libraries.
- Use ASTC where supported with an ETC2 fallback; choose texture sizes per asset rather than globally.
- Compress long ambience and voice lines to mono/stereo Vorbis at sensible bitrates; use short compressed effects.
- Keep music and optional chapter content out of the base install when practical.
- Measure the actual APK/AAB and install footprint after every release build. Do not promise a final size before a real build.

## Porting sequence

1. Audit project scenes, scripts, packages, platform defines, and existing tests.
2. Make Steamworks references editor/desktop-only so Android can compile without the Steam SDK.
3. Keep Fish-Net gameplay/network authority where viable; validate Tugboat LAN on physical Android devices.
4. Treat online Android multiplayer as a separate transport milestone. Steamworks/Steam Relay is not assumed to work on Android; select and test a supported Android transport before promising online play.
5. Add mobile input: virtual movement stick, look drag, interact/use, crouch/sprint, camera/record controls, and safe-area UI.
6. Add Android quality tiers, capped frame rates, scalable shadows, baked/static lighting where possible, and conservative post-processing.
7. Profile CPU, GPU, RAM, thermal behaviour, network traffic, and package size on a mid-range Android device.
8. Build and smoke-test an arm64 APK; run the existing EditMode/PlayMode tests where supported.

## Scope guardrails

- Do not remove microphone-driven gameplay without a deliberate design decision; provide a touch-accessible fallback if microphone permissions or hardware are unavailable.
- Do not bundle Unity Editor, test assemblies, Steam binaries, or desktop-only assets in the player build.
- Do not replace the current story or environment in this porting phase. The found-footage school/tunnel story is the planned creative direction for the game, to be layered onto a technically working mobile vertical slice.
- Never mark Android, LAN, or online multiplayer as complete until a real device build has passed the corresponding test.

## Current verified baseline

- Unity Editor version recorded in `ProjectSettings/ProjectVersion.txt`: 6000.6.5f1.
- URP 17.6.0, Input System 1.20.0, Fish-Net from Git, and Steamworks.NET from Git are declared in `Packages/manifest.json`.
- README describes a Windows/Steam-oriented vertical slice with Fish-Net LAN and Steam P2P.
- No Android APK build has yet been verified from this repository.
