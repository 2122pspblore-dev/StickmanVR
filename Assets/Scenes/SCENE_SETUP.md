# Scene setup

Unity scene files are editor-generated and are not included yet.

## MainMenu
- Add an XR Origin (Action-based).
- Add an EventSystem with XR UI Input Module.
- Create a world-space Canvas with title and mission buttons.
- Add a MissionDirector only if the menu also hosts mission selection.

## Mission_01_Museum
- Add XR Origin (Action-based), floor colliders, lighting, and simple low-poly environment.
- Add a MissionDirector and configure choices in the Inspector.
- For each choice, add a world-space UI Button with ChoiceButton; assign the director and matching choice ID.
- Make sure every referenced next-scene name is included in Build Settings.

## Comfort
Offer teleport locomotion and snap turning as defaults. Smooth locomotion should be optional, with adjustable movement speed and a comfort vignette. Provide a seated mode and recenter option.
