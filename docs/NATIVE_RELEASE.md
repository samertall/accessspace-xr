# Native release checklist — AccessSpace XR

Status: browser prototype published; native overlay available; native build and testing not performed.

## Prerequisites
- Supported Windows or Apple-silicon macOS host; check current emulator hardware and free-space requirements at https://developer.picoxr.com/document/spatial-toolkit/install-pico-emulator/.
- Follow https://picospaceprogram.com/setup/unity.md. Resolve compatible current Unity editor, Android modules, PICO CLI, OS 6 SDK and standalone emulator. The setup guide specifies Unity 6.6; verify actual SDK/template compatibility rather than substituting older PICO hardware SDKs. Accept account/licenses yourself.
- Complete official template smoke test on emulator first. The repository is an overlay, not a standalone Unity project. Use official OS 6 XR template and retain its loader, rendering and Android settings.
- Check official emulator ABI and SDK/plugin ABI before building. Do not assume a generic Android build is compatible.
- Confirm eligible legal residency or eligible team representative, Discord membership and PICO developer registration.

## Integrate and build
1. Clone https://github.com/samertall/accessspace-xr.
2. Copy unity/Assets/AccessSpace into the official template's Assets folder. Open the intended XR scene and retain its camera and interaction rig.
3. Choose AccessSpace > Install lab in current scene; assign the actual XR camera and save the scene. Validate current SDK input: the overlay's generic XR right-controller path is not yet proven on OS 6. Implement compatible hand/gaze selection with the documented SDK interaction rig where required.
4. Run Editor checks; fix compilation errors, text scale, selection, and scene placement.
5. Switch to the official Android profile, then choose AccessSpace > Build test APK. The new menu validates basic scene/package prerequisites, builds an APK with existing project settings, and logs its SHA-256. It does not configure the SDK, verify the emulator, or guarantee a successful build.
6. Install and launch using the official emulator and documented CLI operations; confirm all native cases in TEST_PLAN.md and collect logs. Record actual editor/SDK/emulator/CLI versions, build ABI, SHA-256, and evidence. Do not claim success based on the browser.
7. Publish the completed native Unity project source, excluding generated Library/Temp and secrets. Check third-party SDK licensing before bundling.
8. After verification, create a GitHub release (e.g. v1.0.0-pico) with the tested APK and checksum. Use the exact resulting public asset URL for Devpost; keep the asset unchanged through winner announcement.
9. Record an authentic emulator walkthrough under three minutes showing all three stations, successful selections, progress, and AI-assisted development evidence. Publish it publicly and replace the preliminary browser-video URL in Devpost.
10. Verify APK download, install instructions, public repository, live links and eligibility before final submission.

## Existing links
- Browser preview: https://accessspace-xr.vercel.app
- Repository: https://github.com/samertall/accessspace-xr
- Preliminary browser video: https://www.youtube.com/watch?v=jGoalTWkxjY

## Official rules
https://pico-space-program.devpost.com/rules

An APK and native footage are mandatory. The optional social award requires a qualifying public post tagging PICO and including #PICOSpaceProgram. The existing video description is not yet configured for that award.
