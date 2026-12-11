# Stickman VR: Quest Edition

An original branching stick-figure VR adventure prototype for Meta Quest 2.

This is an original fan-inspired project, not an official Henry Stickmin game. It does not reproduce Henry Stickmin's copyrighted characters, levels, dialogue, artwork, or music.

## Current prototype

- 100 selectable original mission scenarios generated from location/objective combinations.
- Procedural 3D museum archive with 100 physical mission tiles.
- Reusable mission rooms with three physical branching-choice stations.
- Primitive interactive stickman NPCs with selectable dialogue.
- Three grab-able mission props per mission using XR Grab Interactable.
- Local mission-completion tracking.
- Quest 2/OpenXR project foundation.

All 100 scenarios are accessible from the start. They currently share a reusable procedural room structure, with distinct location/objective combinations, equipment sets, and branching outcome text. This is a playable systems prototype, not 100 bespoke cinematic levels. Stick figures and props are placeholder geometry; bespoke art, animation, audio, puzzles, and unique mission mechanics remain future work.

## Unity version

- **Target editor: Unity 6.4.1f1 (6000.4.1f1)**
- The project version file is set to Unity 6.4.1f1.
- XR Interaction Toolkit 3.0.7, OpenXR 1.12.1, XR Plug-in Management 4.4.0, and Input System 1.7.0 are pinned in Packages/manifest.json to keep the existing prototype APIs stable. Unity may resolve package dependencies when the project first opens.

## Requirements

- Unity 6.4.1f1
- Android Build Support (SDK/NDK tools + OpenJDK)
- OpenXR Plugin, XR Interaction Toolkit, Input System
- Meta Quest 2

## Quick start

1. Clone this repository and open it in Unity Hub using Unity 6.4.1f1.
2. Let Unity resolve/import the packages. If Package Manager reports an error, open Window > Package Manager and check the Console for the specific package failure.
3. Create a scene named MissionArchive.
4. Add an XR Origin (Action-based), XR Interaction Manager, XR Ray Interactors, and XR Direct Interactors.
5. Create an empty GameObject and attach StickmanVRBootstrap.
6. Add the scene to Build Profiles / Build Settings.
7. Enable OpenXR for Android and configure the Meta Quest Touch Controller Profile.
8. Build to Android and test on the headset.

See Assets/Scenes/SETUP_100_MISSIONS.md for scene setup details.

## Compatibility note

The project configuration now targets Unity 6.4.1f1. The code and package resolution still need to be compiled and tested in that editor; this repository update does not claim a verified Quest 2 APK build.

## License

Code is MIT licensed. Third-party packages and subsequently added assets retain their own licenses.
