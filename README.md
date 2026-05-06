# DungeonRunner

DungeonRunner is a mobile-first dungeon runner for Android and iOS built with Unity.

## Current Direction

- Fast lane-based dungeon running with swipe controls.
- Short, replayable runs with escalating speed and score pressure.
- Modular dungeon segments so new rooms, traps, pickups, and themes can be added quickly.
- Android builds directly from Windows; iOS builds will use a Mac or cloud Mac later for signing and App Store packaging.
- AI-generated bitmap assets are preferred for custom characters, tiles, props, icons, splash art, and UI textures.

## Unity Setup

1. Install Unity Hub.
2. Install a Unity LTS editor.
3. Include these Android modules:
   - Android Build Support
   - Android SDK & NDK Tools
   - OpenJDK
4. Open this folder from Unity Hub.
5. Create a scene under `Assets/Scenes`, then add the starter scripts from `Assets/Scripts`.

## First Playable Goal

The first milestone is a simple vertical slice:

- Player runs forward automatically.
- Swipe left/right changes lanes.
- Swipe up jumps.
- Swipe down slides.
- Dungeon segments spawn ahead and despawn behind.
- Coins increase score.
- Hazards end the run.

