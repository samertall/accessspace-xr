# AccessSpace XR — Native PICO Android Preview

## Build evidence (December 2, 2026)

Unity Cloud Build #4 completed successfully according to the build history screenshot (28m 56s). The supplied APK was inspected as a ZIP archive and every entry passed CRC validation. The copied release file matches the supplied original byte for byte.

- Proposed release tag: `v0.1.0-pico-test`
- APK filename: `AccessSpace-XR.apk`
- Size: 47,232,560 bytes
- SHA-256: `88902dc382a764dcbaae1cd8f8adfed1da1675ea78be392e1e6071a425b97950`
- Native architecture: ARM64-v8a
- Detected libraries include libunity.so, libil2cpp.so, libopenxr_loader.so and PICO platform libraries.
- Intended source revision: `94483c851e5c1f010c59eb7a8ace982a826b391d` (confirm against Build #4 logs if needed).

## Testing instructions

Use PICO Space Pro or the official PICO OS 6 emulator on a compatible host. Download the signed test APK from the published release once available, compare its SHA-256 with the committed checksum, and install using the official emulator and supported developer tools. Launch AccessSpace XR. Confirm the XR display, head tracking and selection operate correctly. Review all three stations (Contrast, Reach, Target Size), apply each inclusive fix and select its target. Confirm the completed count reaches 3/3, test previous/next navigation, and record an actual native walkthrough. Record the emulator version, logs and any rendering/input problems. Do not claim runtime success without these checks.

Official setup: https://picospaceprogram.com/setup/unity.md
Emulator installation: https://developer.picoxr.com/document/spatial-toolkit/install-pico-emulator/

Browser prototype (separate from native validation): https://accessspace-xr.vercel.app
Preliminary browser demo: https://www.youtube.com/watch?v=jGoalTWkxjY

## Release state

APK compiled and inspected; public binary upload, native installation, runtime testing and native demonstration footage remain pending. This is a test preview, not a verified final competition release. No paid resources were purchased. No Devpost submission has been made.
