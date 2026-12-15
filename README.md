# Sandbox VR

Standalone first-person physics sandbox for **PICO 4**.

## Current prototype

The repository now includes an initial XR scene bootstrap and runtime prototype:
- HMD pose is expected to be driven by the active OpenXR runtime;
- left/right controller 6DoF position and rotation are read from Unity XR InputDevices;
- two colored physics cubes spawn in front of the player;
- temporary low-poly hand proxies follow the controllers;
- button-driven finger curl prototype:
  - thumb: primary 2D-axis click;
  - index: trigger;
  - middle: grip;
  - ring: primary face button;
  - little finger: secondary face button.

The hand proxies are temporary. The FAB hand pack is rigged and includes Albedo, but its FBX/texture files are not included in this repository yet. Import the pack into Unity, then the proxy visuals can be replaced with its rigged prefabs/meshes. The current finger-input prototype rotates simple finger pivots; it is not yet wired to the FAB skeleton's actual bone transforms.

## Create the initial scene

In Unity Editor, open **Tools → Sandbox VR → Create Initial XR Scene**. This creates Assets/Scenes/InitialXRScene.unity and sets it as the first build scene.

## Requirements

- Unity **2022.3 LTS** (2022.3.62f1)
- Android Build Support, Android SDK & NDK Tools, and OpenJDK
- PICO XR SDK/OpenXR configuration for Android
- PICO 4 for device validation

The PICO SDK/OpenXR loader still needs to be imported and enabled in the Unity project settings. Until that is done, controller tracking and headset runtime startup are not confirmed on-device.

## Cloud APK builds

The workflow is in .github/workflows/android-apk.yml. It builds an Android APK and uploads it as a workflow artifact.

Add a repository Actions secret named UNITY_LICENSE containing a valid Unity license file. The workflow cannot build until this secret is configured.

Run it from **Actions → Build Android APK → Run workflow**, or push a change to main.

## Validation status

The scene bootstrap and C# prototype have been committed, but have not yet been compiled in Unity or tested on PICO 4. A successful Android build alone does not prove PICO compatibility.