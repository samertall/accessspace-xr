# AccessSpace XR — Devpost draft

**Status:** review and adapt this draft after verifying the native APK. Do not submit the browser preview as the required PICO demo.

## Project name
AccessSpace XR — Design Beyond the Screen

## Elevator pitch
An interactive spatial accessibility lab that helps creators discover inclusive XR design through three hands-on challenges: contrast, reachability and target size. Compare a baseline with an improved interaction, validate the change and build better spatial experiences.

## Inspiration
Accessibility is often treated as a checklist late in development. Spatial computing creates a new set of interaction challenges: controls can be hard to see, too far away, or too small to reliably select. AccessSpace XR turns these principles into a hands-on learning experience, so creators can explore alternatives before committing to a design.

## What it does
The prototype presents three learning stations. Users compare low and high contrast, move controls closer to a seated user, and enlarge a small target. Each station is completed by selecting the improved example. A progress counter shows completion across all three challenges. Examples are educational rather than a medical simulation or accessibility certification.

## How we built it
The source uses Unity and C# to construct a spatial scene with world-space geometry, text labels, selectable targets, and a simple state machine. Controller-ray selection uses Unity's XR input API, with optional desktop controls for development. A separate HTML/CSS/JavaScript browser preview demonstrates the lesson flow. ChatGPT (GPT-6.2) assisted with concept development, source generation, documentation and browser test design. The native source must be imported into the current official PICO OS 6 Unity XR project and verified using the official emulator. Update this section with actual PICO CLI version, Unity version, SDK version, agent workflow, and test results after running the build. Do not claim use of tools or hardware that was not verified.

## Challenges
Spatial depth and target placement must be tested with actual input and rendering; a browser preview cannot validate native reach or hand/controller behavior. We separated learning state from the platform integration and kept the prototype independent of external APIs.

## Accomplishments
The browser preview implements the three stations, keyboard-accessible navigation, baseline/fix switching, and idempotent completion tracking. Native Unity scene and interaction source is provided for integration; native build status remains unverified.

## What we learned
Accessible spatial design requires more than applying flat-screen design rules. Viewing angle, distance, target dimensions, visual clarity, and input modality all influence the experience. The prototype makes these trade-offs visible without claiming that three examples cover all accessibility requirements.

## What's next
Validate native input and usability with participants, add adjustable viewing distance and seated/standing modes, support additional input modalities, add a guided review summary, and expand to a reusable accessibility pattern library. Optional future AI coaching would explain observations in plain language without presenting them as formal compliance findings.

## Track
Unity Track. Consider Best Use of Agentic Workflow only after recording the actual PICO CLI/agent development and build process; do not claim Frontier Models because no model runs inside the current application.

## Built with
Unity, C#, Unity XR input, HTML, CSS, JavaScript, ChatGPT (GPT-6.2). Add PICO SDK and PICO CLI only after integration.

## Links to complete
- GitHub repository: publish the package on your own account; include the license.
- APK: attach the verified APK to a GitHub release.
- Demo: public YouTube video under 3 minutes, showing actual official PICO emulator footage.
- Optional social post: tag PICO XR and include #PICOSpaceProgram.

## Eligibility
Official rules section 3 requires legal residency in an eligible jurisdiction for independent entry and prizes. Jordan is not listed. Confirm qualifying legal residency or participate through an eligible team representative; non-eligible members cannot receive prizes.