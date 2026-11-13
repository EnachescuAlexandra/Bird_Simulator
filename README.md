# BirdLife Simulator

## Project Overview

BirdLife Simulator is an educational simulation being developed as a Computer Science
bachelor's thesis project. It aims to introduce bird habitats and environmental challenges
through the perspective of a blackbird, combining habitat exploration with interactive learning.
The Week 9 prototype implements a three-portion feeding mission, shared flight/ground movement,
Quest seated lean/wingbeats/glide, a compact mission HUD and a dressed woodland graybox.
Educational modules and higher-quality forest assets remain future work.

## Current Demo Videos

These historical videos show the Week 3 prototype, before the Week 9 mission and visuals:

- [Meta Quest demonstration](demos/video_Meta_week3.mp4)
- [Android demonstration](demos/video_android_week3.mp4)

## Author

**Alexandra-Maria Enăchescu** · Group **3E1**

Faculty of Computer Science, Alexandru Ioan Cuza University of Iași

## Documentation

- [Main Modules](https://docs.google.com/document/d/1s0xvUugMEB8GFLSb5C0Golx6jKGv3lgCni7PzFzqHis/edit?tab=t.0)
- [State of the Art — research document](https://docs.google.com/document/d/18zvAq05GNr29XjrC6TAuxqI5UiN1kP1nkBq7VYK1ikQ/edit?tab=t.0#heading=h.bcldxwdefncd)

**AI assistance disclosure:** Codex assisted with design review, planning, implementation,
debugging and documentation. The student directed decisions and performed the reported
Editor/Quest/Android tests. Read the [public disclosure](docs/ai-usage.md) and
[genuine interaction excerpts](docs/ai-evidence/selected-excerpts.md). Unity samples retain
separate attribution; functional testing does not imply independent code review.

- [Technical setup and reproduction guide](docs/manual-setup.md)
- [Validation report and remaining checks](docs/foundation-validation.md)
- [Spec Kit specification](specs/001-technical-foundation/spec.md), [implementation plan](specs/001-technical-foundation/plan.md) and [tasks](specs/001-technical-foundation/tasks.md)
- [Public AI disclosure and authentic excerpts](docs/ai-usage.md)
- [Third-party asset sources and licenses](docs/third-party-assets.md)

## Planned Features

The following are development goals, not implemented functionality:

- Further missions and learning modules beyond the implemented three-portion feeding loop.
- Environmental scenarios and educational feedback.

## Platforms & Technologies

- **Meta Quest 2 standalone** — primary platform.
- **Android touch** — secondary platform.
- **Unity 6.3 LTS** (6000.3.25f1), **C#**, **OpenXR** and **XR Interaction Toolkit**.
- **Blender** — planned for 3D modelling.
- **Windows Unity Editor** — existing XR simulator and optional keyboard debugging;
  standalone Windows is an optional later extension, not a current milestone.

## Current Development Status

The [Week 9 specification](specs/004-week9-gameplay/spec.md),
[plan](specs/004-week9-gameplay/plan.md) and [task/evidence ledger](specs/004-week9-gameplay/tasks.md)
are authoritative for the current milestone. The [dashboard](docs/dashboard.html) is an older
snapshot; earlier feature-002/003 records remain historical baselines.

Implemented in the same `FlightPrototype.unity` scene:

- Automatic mission introduction, ground-only collection of three distinct food portions,
  shared 0/3–3/3 progress, physical grounded return to refuge, completion and scene-free restart.
  Return to Nest preserves progress and does not complete a return objective by teleporting.
- Shared flight motor with separate keyboard, Android touch and Quest input adapters.
  Quest positional lean and joystick coexist (active joystick has priority); two-controller
  wingbeats and right trigger coexist without duplicate propulsion. Optional extended-arm
  support reduces descent; relaxed-arm passive glide remains available.
- Immediate bird-yaw following through XR Origin, independent tracked head pose, first/third
  person and held-X recenter/lean calibration. Configurable comfort follow remains available.
- Compact mission HUD, six-second introduction and VR Objective replay/completed-only guarded
  Restart button. Quest Y and existing keyboard/touch restart controls remain separate from recovery.
- Natural URP palette, confirmed trunk-base collision corrections, visual-only background
  forest with single oval crowns, static clouded daytime sky, one warm sun and sparse
  disableable leaf/mote effects. Playable area remains 60 x 60m with the same food/refuge anchors.

**User-reported physical Quest 2 test (13 November 2026):** the latest APK's mission and most
immersive controls generally appear functional. During seated lean the tracked HMD can move
away from the small bird body in first person; tree/terrain/object edges also look pixelated.
The tested APK hash/settings were not captured, so this is partial user evidence, not exhaustive
acceptance of every current source setting. Earlier Android/simulator observations are recorded
in the task ledger; no new physical Android result is inferred.

**Submission limitations:** first-person body association during physical lean remains unresolved.
Current view following preserves natural HMD translation instead of pinning the camera/body
at every frame. Recenter restores the reference at that moment; it does not prevent subsequent
physical translation. No last-minute XR/tracking/body-visibility change was applied without a
repeat physical test. Use small seated movements or the existing joystick/third-person fallback
as practical options; comfort is not certified.

The current Quest profile uses `Mobile_RPAsset` / `Mobile_Renderer` (Forward), Render Scale **0.8**
and MSAA **1 sample/off**, with no camera post-process AA. Camera dynamic resolution and Android
OpenXR dynamic-resolution/foveation features are off. These are plausible causes of jagged
silhouettes; actual headset eye-buffer dimensions and runtime frame times were not measured.
No quality/performance settings were changed for submission. Details, future conservative A/B
trials and remaining tests are in the [validation report](docs/foundation-validation.md).

Focused automated compilation-health, isolated behavior and scene/reference checks passed;
these do not establish interactive simulator behavior, stereo readability, graphics quality,
Quest frame rate or comfort. **T015 and physical acceptance remain open.** The final pass made
no runtime/scene/render-setting changes and created no APK. No further physical test is
available before submission; ship this as an implemented prototype with declared limitations.

## Historical Development Progress

These dated records describe earlier checkpoints; the current Week 9 milestone is summarized above.

| Week | Verified progress |
| --- | --- |
| Week 1 · 19–25 October 2026 | Technical foundation completed as a local checkpoint: Editor checks, two APK builds and reported basic device tests. Performance/comfort, fresh reproduction and remaining acceptance reviews are still pending. |
| Week 2 · 26 October–1 November 2026 | **IMR grayboxing assignment completed**, with Main Modules and physical Quest testing. Deliverables and remaining validation are described above. |
| Week 3 · 2–8 November 2026 | **Requested prototype functionality implemented:** T019 ground movement, T020 seated-first viewpoints/recenter/turn-follow and one reusable food collectible (003), extending the graybox/flight baseline. Editor/simulator tests and Quest APK launch/viewpoint observations recorded above; known issues and physical comfort/device validation remain open. Objectives and broader feeding missions are future work. |
| Week 4 · 9–15 November 2026 | **Planned:** integration, testing and demonstration; no completion or validation implied. |

## Getting Started

Use Unity **6000.3.25f1** with Android Build Support and its bundled SDK, NDK and OpenJDK.
Open the Unity project in `BirdLifeSimulator/`; package dependencies are recorded in its
manifest and lock files. Open `Assets/Scenes/FlightPrototype.unity` for the weekly prototype; FoundationSmoke remains the technical reference.

Follow the [full setup and reproduction guide](docs/manual-setup.md) for Editor controls,
XR simulation, profile selection, optional Codex MCP tooling and build instructions.
