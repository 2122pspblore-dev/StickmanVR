# Quest 2 setup — Unity 6.4

## What is already in the repository
- Procedural 100-mission museum/mission prototype.
- XR Interaction Toolkit 3.4.1 package pin.
- The bootstrap creates an XR Interaction Manager if the scene does not already contain one.
- Mission props use XRGrabInteractable; mission tiles, dialogue hitboxes and choice stations use XRSimpleInteractable.

## Required scene setup (one-time)
1. Open `Assets/Scenes/MissionArchive.unity`.
2. Keep the `StickmanVRBootstrap` GameObject with its script enabled.
3. In the Hierarchy, use **GameObject > XR > XR Origin (VR)** (or **XR Origin (Action-based)** if that is the option shown).
4. Ensure the XR Origin contains a tracked Main Camera and left/right controller objects. Do not add a second Audio Listener or Main Camera.
5. Add **XR Interaction Manager** only if one is not already present; the bootstrap also creates one at runtime.
6. In Package Manager > XR Interaction Toolkit > Samples, import **Starter Assets**. In the Input Action Manager on the XR Origin, add the Starter Assets input action asset. Assign the Starter Assets action references to the left/right controller and ray/direct interactor components using the sample's documented defaults.
7. Add a ray interactor to each controller for distant mission tiles and choice stations. Add a direct interactor to each controller for nearby props. Make sure each controller has a matching XR Controller (Action-based) or XR Controller component and the appropriate input action references from Starter Assets.
8. Add a **Teleportation Provider** to the XR Origin's locomotion system and a **Teleportation Area** to the museum floor. Configure a ray interactor to use the teleportation interaction layer.
9. Add a **Snap Turn Provider** to the XR Origin's locomotion system and assign the Starter Assets turn action. Optionally add a **Continuous Move Provider** and assign the move action; teleportation and snap turn are the comfort defaults.
10. Save the scene.

## Android / Quest 2
1. Install Android Build Support, Android SDK & NDK Tools, and OpenJDK from Unity Hub for the exact Unity Editor version.
2. In Project Settings > XR Plug-in Management > Android, enable OpenXR.
3. In OpenXR Android settings, enable the Oculus Touch Controller Profile.
4. In Project Settings > Player > Other Settings, set Active Input Handling to **Input System Package (New)**.
5. In Build Profiles, select Android, set Scripting Backend to IL2CPP, Target Architectures to ARM64, and make sure the MissionArchive scene is included in the build scene list.
6. Build an APK and test on a physical Quest 2. Android emulators such as MuMuPlayer do not provide Quest head tracking or Touch controller tracking.

## Known prototype limitations
This is not a finished 100-level production game. The 100 missions are generated from reusable location/objective data and currently use placeholder geometry and text outcomes. The scene still needs the XR Origin, controller action bindings and locomotion components described above. A successful desktop Play-mode test or APK compilation does not prove headset tracking/interactions work; test on the headset.
