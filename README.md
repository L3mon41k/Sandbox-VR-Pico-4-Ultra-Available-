# Sandbox VR

Standalone VR physics sandbox for **PICO 4**.

## Project status

This repository is being set up as a Unity project. The first milestone is a small standalone scene with:
- OpenXR-based VR runtime support;
- first-person head tracking and controller input;
- a simple test room;
- grabbable physics objects;
- Android APK builds through GitHub Actions.

The PICO-specific XR package and device validation will be added after the base Unity project is imported and the exact SDK version is pinned.

## Requirements

- Unity **2022.3 LTS** (exact patch: `2022.3.62f1`)
- Android Build Support, Android SDK & NDK Tools, and OpenJDK modules
- PICO 4 for device testing

## Open the project

1. Clone or download this repository.
2. In Unity Hub, choose **Add project from disk** and select the repository folder.
3. Install the Android modules if Unity Hub asks.
4. Open the project and allow Package Manager to resolve dependencies.

## Cloud APK builds

The workflow is in `.github/workflows/android-apk.yml`. It builds an Android APK and uploads it as a workflow artifact.

For Unity licensing, add a repository Actions secret named `UNITY_LICENSE` containing a valid Unity license file. The workflow cannot build until this secret is configured.

Run it from **Actions → Build Android APK → Run workflow**, or push a change to `main`.

## Important

A successful Android build is not proof of PICO 4 compatibility. We will verify OpenXR runtime startup, controller tracking, refresh rate, rendering and performance on the headset before calling a build playable.
