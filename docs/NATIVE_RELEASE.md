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

## Reproducible setup and headless build

From a Windows clone of this repository, run the setup script with a new project path:

```powershell
.\scripts\Prepare-PicoProject.ps1 -Destination 'D:\SpaceProgram\AccessSpaceXR'
````

The script copies the official PICOXR template at commit `efae9a630179730a8b3bd52aaa3e569f7b19a23d` and the AccessSpace overlay. The template declares Unity 6000.3.25f1; the program guide specifies 6000.6, so resolve the compatible program-recommended editor and confirm import/build compatibility. Transitive packages following branches still need to be resolved and locked. No Unity installation, license activation or emulator setup is performed by this script.

After opening, configuring and saving the lab scene in a licensed compatible Unity installation with Android support, close the editor for that project. To build headlessly, set the actual paths in the following PowerShell example:

```powershell
$unity = 'C:\path\to\Unity.exe'
$project = 'D:\SpaceProgram\AccessSpaceXR'
$env:ACCESSSPACE_SCENE = 'Assets/Scenes/SampleScene.unity'
$env:ACCESSSPACE_APK = 'D:\SpaceProgram\builds\AccessSpace-XR-test.apk'
$log = 'D:\SpaceProgram\accessspace-build.log'
$p = Start-Process -FilePath $unity -ArgumentList @('-batchmode','-quit','-buildTarget','Android','-projectPath',('"' + $project + '"'),'-executeMethod','AccessSpace.BuildLabBatch.Build','-logFile',('"' + $log + '"')) -Wait -PassThru
if ($p.ExitCode -ne 0 -or -not (Test-Path $env:ACCESSSPACE_APK) -or -not (Test-Path ($env:ACCESSSPACE_APK + '.sha256'))) { throw 'Build failed; inspect log.' }
```

These scripts have been authored but have not run on Unity or PICO hardware/emulator. Do not publish an unverified test APK as a qualifying competition build.

## Unity Build Automation (cloud-only)

Configure the existing AccessSpace-XR-Android target: main branch, project subfolder unity, manual Unity 6000.6 selection (confirm patch availability and compatibility), Windows Micro free tier, APK output (AAB and split binary disabled), debug keystore, bundle ID com.samertall.accessspacexr, automatic builds off. SDK 35 is provisional pending build logs. In Advanced settings set **Pre-build script** to `scripts/uba-prepare.sh` (repository-relative), check **Mark build as failed if pre-build script has a non-zero exit code**, and leave pre-export and scenes empty. The hook assembles the pinned official PICOXR template in the temporary cloud checkout before launching Unity; its original XR scene and metadata are preserved. No third-party assets are republished in the public repository. The checked-in manifest is a bootstrap manifest only and is replaced by the official template manifest with pinned Git dependencies. The template declares 6000.3.25f1 while the program specifies 6000.6; import compatibility is not yet tested. CloudSceneIntegration adds the AccessSpace lab to the Android build scene and checks the tagged XR camera. Retain template ARM64 settings pending official emulator ABI verification. Confirm no paid overage is enabled and remaining free usage before manual build. Do not start a build automatically.

Reference: https://docs.unity.com/en-us/build-automation/advanced-build-configuration/run-custom-scripts-during-the-build-process

Status: source and configuration static inspection only. Cloud pre-build hook execution, Unity import, SDK licensing/compatibility, compilation, APK artifact, and PICO emulator verification all remain unverified. No build has been triggered.

### Build #1 remediation (2026-12-02)
Cloud logs showed the configured `scripts/uba-prepare.sh` could not be found, so the template assembly was skipped. UBA appeared to resolve the hook under the Unity subfolder in this run despite the documented repository-relative convention. The same relative entry now exists in both repository root and `unity/` and delegates to the canonical hook. Keep the configured path `scripts/uba-prepare.sh` and failure-on-nonzero enabled. The bootstrap manifest now includes `com.unity.modules.androidjni` to address CS1069. A build guard rejects a cloud Android build without the template completion marker and enabled sample scene. Require the assembly success line in the next build log. No Unity build has validated this patch yet.

### Build #2 remediation (2026-12-02)
Build #2 confirmed the pre-build hook, official template assembly and Android JNI resolution. The native compilation failed in SpatialAdapter 6.3.0 exporter sources with seven distinct CS0619 errors on GetInstanceID and objectReferenceInstanceIDValue in Unity 6000.6.11f1. The API updater also logged assembly resolution failures. AccessSpace uses the immersive PICO XR player, not SpatialAdapter export; PICO XR 6.3.2 package.json does not depend on SpatialAdapter. The cloud hook now removes SpatialAdapter, glTF and USD exporter dependencies and the unused SpatialAdapter settings asset from the temporary checkout, and removes the upstream package lock to resolve the changed manifest. XR provider configuration, official XR SDK pin, Android JNI and Unity scene integration are preserved. A cloud guard rejects a remaining SpatialAdapter dependency. Use a clean build for the next attempt to avoid restoring incompatible assemblies from Build #2; verify remaining free allowance and no paid overages first. Require fresh logs. The API updater issue might persist independently; no new Unity compilation or emulator test has occurred yet.

### Build #3 remediation (2026-12-02)
Build #3 ran the template hook, resolved Android JNI, and passed the previously blocking SpatialAdapter compiler errors. The actual blocking errors were four CS0104 ambiguous PackageInfo references across CloudSceneIntegration, BuildLabApk and BuildLabBatch. All four calls now explicitly qualify UnityEditor.PackageManager.PackageInfo; unused namespace imports were removed. The three obsolete FindFirstObjectByType calls were replaced with FindAnyObjectByType. Review covered all five AccessSpace C# source files. The log still contains SDK missing-asset metadata warnings and the runner restored a Library cache despite requesting a clean build. Those warnings are not the demonstrated cause of this failure. Do not claim successful compilation until another cloud build completes. Keep the same Android target and verify remaining free usage; no purchases or paid overages.

### Build #4 success (2026-12-02)
Unity Cloud build history reports a successful Android build (28m 56s). The supplied APK passed ZIP CRC verification and contains ARM64 Unity, IL2CPP, OpenXR and PICO native libraries. The 47,232,560-byte artifact has SHA-256 `88902dc382a764dcbaae1cd8f8adfed1da1675ea78be392e1e6071a425b97950`. See [Build #4 release notes and test instructions](BUILD_4_RELEASE.md) and [checksum](../release/AccessSpace-XR.apk.sha256). APK binary publication and native runtime validation are pending. No additional build is needed unless testing identifies an issue.
