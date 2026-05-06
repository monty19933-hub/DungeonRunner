# DungeonRunner

DungeonRunner is a mobile-first endless runner for Android and iOS built with Unity.

The game stars a Martian scout sprinting through different parts of planet Earth, collecting as much data as possible before returning home.

## Current Direction

- Fast lane-based running with swipe controls.
- Short, replayable runs with escalating speed and score pressure.
- Modular Earth biome segments so new regions, hazards, samples, and themes can be added quickly.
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

- Martian scout runs forward automatically.
- Swipe left/right changes lanes.
- Swipe up jumps.
- Swipe down slides.
- Earth biome segments spawn ahead and despawn behind.
- Data samples increase score.
- Hazards end the run.

## Originality Note

This project can use other mobile runners as broad genre references, but it should not copy another game's assets, code, branding, characters, level layouts, or exact presentation. The playable identity here is original: a Martian field mission across Earth.
