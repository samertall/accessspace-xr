# Release verification

## Browser checks (automated)
- initial station and progress 0/3; baseline selection must not complete a station
- fix selection increments exactly once; repeated selection is idempotent
- next/previous and direct navigation; baseline restored on entering a station
- all three stations complete, reset clears progress
- keyboard selection and navigation; mobile overflow; no JavaScript page errors

See `BROWSER_TEST_RESULTS.txt` for actual execution results.

## Native tests — NOT RUN
| ID | Scenario | Acceptance |
|---|---|---|
| N01 | Official PICO sample | Smoke test runs on official emulator |
| N02 | Overlay compilation | No C# compilation errors |
| N03 | APK installation | Install and cold launch without crash |
| N04 | Scene origin | Main panel is readable and in front of XR user |
| N05 | Selection | Native XR ray and supported trigger select all buttons |
| N06 | Contrast | Baseline/fix rendering differs; text visible in both modes |
| N07 | Reach | Far sample visible outside main panel, near sample selectable; no occlusion |
| N08 | Target | Small and large samples selectable; geometry visually distinct |
| N09 | State | Baseline selection does not complete; fixed selection completes exactly once |
| N10 | Completion | Three stations complete; no false completion after navigation |
| N11 | Performance | Observe frame timing and logs, record actual emulator/device settings |
| N12 | Lifecycle | Relaunch, pause/resume and repeat test without failures |
| N13 | Recording | Authentic emulator footage, less than 3 minutes, no copyrighted assets |

Record exact Unity, PICO SDK and CLI versions, OS, emulator version, APK SHA-256, test date and results. Do not mark pass without observed evidence. Native target color/lighting, controller pose origin, ray input support and font rendering require verification.