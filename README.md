# Stickman VR: Quest Edition

An original, branching first-person VR adventure prototype for **Meta Quest 2**.

> This is an original fan-inspired project, not an official Henry Stickmin game. It does not include Henry Stickmin's copyrighted levels, dialogue, characters, music, or artwork. The mission framework is designed for original stick-figure characters and stories.

## Project status

This repository contains the Unity project foundation and gameplay systems. It is a **starter prototype**, not a finished game or a ready-to-install APK. Unity scenes, original art/audio, animation, and device testing still need to be created.

## Target setup

- Unity **2022.3 LTS** (recommended baseline)
- Android Build Support (SDK/NDK tools + OpenJDK)
- OpenXR Plugin
- XR Interaction Toolkit
- Input System
- Meta Quest 2 (standalone Android build)

Install the packages through **Window → Package Manager**. Enable OpenXR for Android and configure the Meta Quest / Touch controller interaction profiles. Follow current Meta Quest Unity setup documentation for the headset's required Android settings.

## Open the project

1. Clone this repository.
2. In Unity Hub, choose **Add → Add project from disk** and select the repository folder.
3. Open with Unity 2022.3 LTS.
4. Install the packages listed in `Packages/manifest.json` if Unity does not install them automatically.
5. Create a scene named `MainMenu` and add an empty GameObject with `MissionDirector`.
6. Create a mission scene and add a `MissionDirector`; configure its mission ID and choice list in the Inspector.
7. Add XR Origin (Action-based) from XR Interaction Toolkit and configure the Quest controller input actions.
8. Set Android as the active build platform, configure OpenXR, then build and test on Quest 2.

## Included systems

- Mission/branch/ending data model
- Mission director with choice selection and scene transitions
- XR grab interaction example
- XR locomotion setup notes
- Quest build checklist

## Controls

Use the Quest Touch controllers. The XR Interaction Toolkit action-based rig supplies controller tracking, teleportation, and grab input when configured in the Unity Editor. The sample scripts do not create a complete XR rig automatically.

## Roadmap

- [ ] Original character models, rigging, and animations
- [ ] Main menu and mission-select scenes
- [ ] Three original playable mission prototypes
- [ ] Voice acting, sound effects, and music with licensed/original assets
- [ ] Comfort options (teleport, snap turn, vignette, seated mode)
- [ ] Quest 2 profiling and APK validation

## License

Code is MIT licensed. Third-party packages and any subsequently added assets retain their own licenses. See [LICENSE](LICENSE).
