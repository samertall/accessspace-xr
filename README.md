# AccessSpace XR
Design beyond the screen — an educational spatial inclusion lab.

## Current status
This repository contains a tested browser prototype and Unity C# source intended for integration into an official PICO OS 6 Unity XR template. It is **not** a verified native PICO build. No APK, emulator footage, SDK installation or PICO CLI execution is claimed. No runtime AI service or account is needed by the lesson logic.

## Instant preview
Open `preview/index.html` in a modern desktop browser. The preview is a conceptual representation, not an XR runtime. Use the three stations, apply a fix, select the sample, and check progress. Reset starts a new session. All assets are local.

## Native project setup
1. Confirm eligibility and create a PICO developer account; join the program Discord. Follow the current official setup at https://picospaceprogram.com/setup/unity.md on a supported Windows/macOS machine. Accept applicable licenses yourself and record actual versions.
2. Use the official OS 6 Unity XR sample project with working XR rig, camera, Android build and emulator. Run its smoke test first. Do not use a legacy PICO 4 SDK. This package is a source overlay, not a complete standalone Unity project.
3. Copy `unity/Assets/AccessSpace` into that project's `Assets` folder. Open the sample scene. Remove sample-specific interactive objects only after preserving the XR rig. Set the camera tag to MainCamera or assign the active XR camera explicitly.
4. Choose **AccessSpace > Install lab in current scene**, save the scene, and ensure it is included in the build profile. Keep the official loader and Android settings. For desktop fallback, select Both or Input Manager for Active Input Handling; the application also compiles without desktop input when the legacy input manager is disabled.
5. Play-test. In editor desktop mode, use mouse selection, 1 (previous), 2 (toggle), 3 (next), Space (select sample), R (recenter). In XR, the code attempts right-controller pose and trigger input using Unity XR. Confirm that the actual emulator exposes these input features; if not, adapt input to the current official SDK's supported interaction system rather than assuming compatibility.
6. Build the Android APK with the SDK's verified build procedure and run it in the official emulator. Complete every test in `docs/TEST_PLAN.md`. Inspect native text scale, actual input mapping, rendering, and reach placement before release. Capture authentic emulator video. Publish the completed Unity project (not just this overlay), APK release, and license in GitHub.

## Architecture
- `AccessSpaceLab.cs`: runtime scene assembly, station state, world-space sample geometry, raycast selection, progress.
- `InstallLab.cs`: editor-only scene installation.
- `preview/index.html`: self-contained interactive browser preview.
- `docs/`: Devpost draft, tests, demo script, release checklist, AI workflow notes.
- `assets/`: browser preview captures, clearly labeled as such.

## Design boundaries
Contrast ratios describe specified sRGB colors, not calibrated headset output. Reach distances are nominal scene depth, not ergonomic guarantees. Target sizes are educational examples, not normative XR requirements. No medical data, analytics or external requests are collected.

## License
MIT for original source files, subject to your ownership review; official Unity and PICO SDK components retain their respective terms. No third-party brand or music assets are bundled.

## Demo video
https://www.youtube.com/watch?v=jGoalTWkxjY

## Hosted browser prototype
https://accessspace-xr.vercel.app
