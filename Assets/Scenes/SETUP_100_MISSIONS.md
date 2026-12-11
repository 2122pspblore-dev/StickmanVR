# First playable 100-mission build

The museum hub and mission rooms are generated at runtime, so the starter campaign does not require 100 separate Unity scene files.

## Unity Editor setup
1. Open with Unity 2022.3 LTS and install the packages in Packages/manifest.json.
2. Create a scene named MissionArchive.
3. Add an XR Origin (Action-based) from XR Interaction Toolkit.
4. Add an XR Interaction Manager to the scene.
5. Add XR Ray Interactors to the controllers for mission tiles and choice stations.
6. Add XR Direct Interactors for close-range prop grabbing.
7. Create an empty GameObject named StickmanVRBootstrap and attach the StickmanVRBootstrap component.
8. Add MissionArchive to Build Settings.

## Gameplay
- The museum archive generates 100 physical mission tiles.
- Select any tile with a Quest controller to launch its mission.
- Select the contact or security character to hear their dialogue.
- Grab three mission props using XR Grab Interactable.
- Select one of three physical approach stations to trigger a different outcome.
- Use the return station to return to the archive.
- Mission completion is saved locally using PlayerPrefs.

## Current content scope
All 100 missions are selectable and playable through a reusable procedural mission-room system. Each has its own title, location/objective pairing, equipment set, and branching outcome text. They do not yet have 100 bespoke environments, voice tracks, hand-authored puzzles, or unique animation sequences. Stick figures and environment pieces are procedural placeholder geometry.

## Quest 2 setup
Enable OpenXR for Android and configure the Meta Quest Touch Controller Profile. Use teleportation and snap turning as comfort defaults. Build to Android and test on the actual headset; Editor Play mode alone does not establish Quest compatibility.
