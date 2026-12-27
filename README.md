# MUJAHED — RISE OF THE WARRIOR
Unity 6 starter project for an Android third-person action prototype.

## Open
Open this folder in Unity Hub using Unity 6.0.7f1 or a compatible Unity 6 version.
The project includes starter scripts only. Create a scene with a Plane, a Capsule named Player,
a Camera, and a few enemy Capsules; attach the scripts as described below.

## Scene setup
- Create a Plane for the ground.
- Create a Capsule named `Player`, tag it `Player`, add a CharacterController and PlayerController.
- Add a Camera and attach CameraFollow; drag Player into its target field.
- Create enemy Capsules and attach EnemyAI.
- Create an empty object named GameManager and attach GameManager.cs.
- For Android, switch Build Settings to Android and add your scene to Build Profiles.

This is a playable foundation, not a finished open-world game or production-ready APK.
