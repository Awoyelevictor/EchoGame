# THE LAST SIGNAL — Narrative and Gameplay Direction

This document records the intended direction for the adaptation. It is a target design, not a claim that these story systems are already implemented.

## Core premise
A shy schoolboy often records things with his handheld video camera. Other students mock him for filming, but his older cousin supports him and encourages him not to give up. During a school prom/party, the boy and a small group of friends explore a strange underground tunnel in the woods behind the school.

At first, the tunnel seems like a dare: flashlights, strange noises, claw marks, and signs that something has been moving deeper underground. When the group tries to leave, a huge section of wall seals the entrance. They are trapped and must push farther into the darkness to find another way out.

The threat should remain mostly unseen early in the game. Build fear through sound, environmental clues, camera artifacts, and brief glimpses rather than showing the creature immediately.

## Point of view and presentation
- First-person found-footage presentation.
- The opening cinematic is seen through the boy's recorder; do not reveal his face.
- Keep the camera's recording UI restrained and readable, not a permanent cluttered HUD.
- A short AI-generated opening clip is a production asset, not a prerequisite for the game to launch. Keep it compressed or make it optional/downloadable so it does not inflate the base APK.

## Camera as a gameplay tool
The camera should be more than decoration:
- Reveal clues or markings that are difficult to see with the naked eye.
- Offer a limited night-vision/low-light mode.
- Have a finite battery so players must decide when to use it.
- Let players record evidence and use recordings to understand what happened.
- Allow the entity to appear briefly through the camera before it is clearly visible in the world.

## Gameplay pillars
1. **Exploration:** navigate the tunnel network, find routes, and identify environmental clues.
2. **Survival:** manage light, camera battery, hiding places, and noise.
3. **Cooperation:** the first release prioritizes offline single-player; local Wi-Fi co-op for up to four players is the next multiplayer milestone.
4. **Mystery:** reveal the history of the tunnel and the creature through evidence, not long exposition dumps.
5. **Escalation:** begin with unsettling sounds and traces, then introduce pursuit and more dangerous encounters.

## Adaptation principles
- Preserve a grounded school/woods/tunnel premise; do not revert to an unrelated research-lab or military-facility story.
- Do not lock the cousin's fate yet. Keep that character arc flexible until the playable opening and pacing are tested.
- Keep the base install lean. Avoid bundling long video files or optional chapters in the initial APK.
- Build the offline core loop first. Add LAN co-op only after movement, interactions, camera mechanics, and enemy behaviour are stable on Android.

## Current implementation gap
The selected Unity source is still the original Echo Protocol prototype: its relic objectives, voice/echo lighting, enemy logic, and menu flow have not yet been replaced with this story. The Android controls and title/menu groundwork are adaptation infrastructure only. Narrative and gameplay conversion remains a major development phase.
