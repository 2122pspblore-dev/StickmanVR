# Stickman VR: Quest Edition

An original branching stick-figure VR adventure prototype for Meta Quest 2. It takes inspiration from the broad idea of humorous choice-driven adventures, while using original characters, settings, dialogue, props, and outcomes. It is not an official Henry Stickmin game and does not include Henry Stickmin copyrighted content.

## Included

- Runtime-generated 100-mission archive with selectable tiles.
- Ten locations and ten objectives combined into a replayable campaign.
- Three choice stations per mission, each with a different ending.
- Procedural stick-figure characters and mission props.
- XR controller selection and grab interactions.
- Local completion tracking with PlayerPrefs.
- No external art assets required for the prototype.

## Unity / Quest setup

- Unity **6000.4.1f1**
- Android Build Support, Android SDK & NDK Tools, OpenJDK
- XR Interaction Toolkit 3.4.1, OpenXR 1.12.1, XR Plug-in Management 4.4.0
- Target headset: Meta Quest 2

1. Open the repository in Unity Hub using Unity 6000.4.1f1.
2. Let Unity resolve Packages/manifest.json.
3. Create a scene named `MissionArchive`.
4. Add an **XR Origin (Action-based)** and an **XR Interaction Manager**.
5. Configure left/right controller ray interactors and direct interactors using XR Interaction Toolkit.
6. Create an empty GameObject named `StickmanVRBootstrap` and add the `StickmanVRBootstrap` component from `Assets/Scripts/StickmanVRBootstrap.cs`.
7. Add the scene to Build Profiles.
8. Switch the build platform to Android, enable OpenXR, and add the Meta Quest Touch Controller Profile.
9. Build and run on the Quest 2.

The bootstrap generates the archive and mission room at runtime. The project needs to be opened and compiled in the stated Unity editor, then tested on a headset before treating an APK as verified. This is a systems prototype: its 100 missions use reusable procedural room layouts rather than 100 individually authored cinematic levels.
