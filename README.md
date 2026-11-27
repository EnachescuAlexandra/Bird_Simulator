# Blackbird: First Flight

Blackbird: First Flight is a Computer Science bachelor's thesis project exploring bird habitats and environmental challenges through the perspective of a common blackbird (*Turdus merula*). Its intended educational experience combines woodland exploration and interactive learning. The current prototype focuses on flight and one feeding mission; educational modules and environmental scenarios are future work.

**Author:** Alexandra-Maria Enăchescu · Group 3E1, Faculty of Computer Science, Alexandru Ioan Cuza University of Iași

## Demonstrations

**[Week 9 gameplay recordings — Google Drive](https://drive.google.com/drive/folders/1AuVQAdSvT0b8H74Cma8exRmAb-1h6rgX)**

- [Week 3 — Meta Quest](demos/video_Meta_week3.mp4)
- [Week 3 — Android](demos/video_android_week3.mp4)

### Week 9 — Gameplay Modes and Dynamic Food Checkpoint

**Progress:**

- Added the Blackbird: First Flight main menu, Free Exploration and Food for Survival, with platform-specific instructions and shared gameplay for Quest, Android and desktop Editor input.
- Implemented pause, resume, restart and return to menu, and reviewed the UI and session architecture using separation of responsibilities and SOLID principles.
- Added dynamic food placement using 20 editable candidate locations, normally selecting 5–7 available portions while retaining the objective of collecting three and returning to the refuge.
- Integrated the student's original animated Blender earthworm and preliminary static Blender blackbird, plus intermittent spatial blackbird ambience.
- The student reports the current application, randomized food and earthworm animation working in manual Editor testing. The latest bird presentation correction still needs focused visual testing; Quest and Android device acceptance remains pending.

**Demo Video:**

- [Week 9 gameplay recordings — Google Drive](https://drive.google.com/drive/folders/1AuVQAdSvT0b8H74Cma8exRmAb-1h6rgX) (partial-presentation recordings; the subsequent changes above do not yet have a linked video).

## Week 9 prototype

The player chooses Free Exploration or Food for Survival from the main menu. In Food for Survival, the player explores the woodland, collects three portions from a randomized distribution and returns to the refuge and lands to complete the mission. Normally 5–7 portions are available from 20 editable candidate locations; safe fallback behavior applies when insufficient locations pass validation. The compact HUD presents an introduction, the current objective, food progress from 0/3 to 3/3, and completion feedback. Restart resets the mission without reloading the scene. Return to Nest is a separate recovery action: it preserves food progress and does not itself satisfy the return objective.

The prototype implements takeoff, landing, steering, wingbeats, gliding and ground movement through one shared motor. On Quest, tracked head movement and bird-relative first- and third-person viewpoints support experiencing the environment from the bird's perspective. VR is used to explore embodied viewing and seated interaction; comfort and the effectiveness of the educational experience have not been established by a formal study.

### Controls and perspectives

| Platform | Implemented interaction | Validation scope |
| --- | --- | --- |
| Meta Quest standalone | Left joystick steering/speed; seated positional lean steering; two-controller wingbeat gestures or right-trigger fallback; passive glide and optional extended-arm support; first/third person and recenter | Physical Quest 2 use has been reported; the latest viewpoint alignment changes need a new headset test. |
| Android touch | On-screen steering, wingbeat, recovery and mission restart; non-VR bird-follow camera | Earlier basic flight was reported on a device. Current mission, simultaneous touch and interruption cases need device testing. |
| Unity Editor | Keyboard flight in non-VR mode; XR Device Simulator for Quest interaction | Useful for development and inspection; simulated input does not establish headset or touchscreen behavior. |

For keyboard debugging, focus Game view in non-VR mode: **A/D** steer, **W/S** control speed, **Space** takes off or triggers a wingbeat, **R** returns to the refuge, and **N** restarts the mission. The Quest joystick has priority over lean when actively used. A tracked head can look independently; held **X** recenters and calibrates seated lean, while right-controller **B** switches viewpoints. For detailed bindings and simulator setup, see the [flight quickstart](specs/002-flight-system/quickstart.md) and [setup guide](docs/manual-setup.md); earlier sections of those records describe historical stages.

### Woodland environment

`FlightPrototype` contains an editable terrain, imported trees and plants, rocks, food locations and a refuge. Project-authored graybox landmarks and gameplay anchors were retained while visible vegetation and rock placeholders were replaced or supplemented with Skog assets. Terrain, reachable tree trunks and selected rocks provide collision surfaces; foliage and decorative background are not all solid. A shared circular flight boundary limits access to the playable area. See the [integration record](specs/005-woodland-terrain/final-integration.md) and [collision policy and checks](specs/005-woodland-terrain/collision-cleanup.md).

The bird uses the student's original preliminary static Blender blackbird model. The previous primitive placeholder remains inactive as a reversible fallback; rigging and animation are future work. The model remains preliminary: the latest first-person presentation and shoulder/tail adjustments require visual refinement and device validation; a final rig and animations are planned.

## Architecture and project structure

The platform-independent `BirdMotor` and flight dynamics handle shared movement. Keyboard, Android touch and Quest adapters translate platform input into flight commands rather than duplicating movement rules. `FoodCollectible`, `FoodMission` and `MissionFeedback` handle detection, mission state and presentation separately from the motor. The bird's visual hierarchy is separate from the physics and gameplay root. `VRViewpoint` and Quest posture/input components handle the tracked rig, viewpoints and interaction.

```text
BirdLifeSimulator/
  Assets/Scenes/                 FlightPrototype and FoundationSmoke scenes
  Assets/Flight/                 Shared flight, input adapters and placeholder assets
  Assets/Gameplay/               Collectibles, mission logic and feedback
  Assets/Foundation/             Technical foundation, modes and build guard
  Assets/WoodlandVegetation/     Habitat integration and authoring assets
  Assets/Skog/                   User-supplied third-party woodland package
  Assets/Settings/Build Profiles/ AndroidTouch and QuestStandalone profiles
  Packages/                      Package manifest and lock file
  ProjectSettings/               Unity project configuration
docs/                            Setup, validation, attribution and AI disclosure
specs/                           Specifications, implementation plans and test ledgers
demos/                           Historical Week 3 recordings
tests/                           Focused Quest alignment regression snippet
```

## Technology and setup

- **Unity 6000.3.25f1**, C# and Universal Render Pipeline 17.3.0.
- Input System 1.20.0, XR Interaction Toolkit 3.3.2 and OpenXR 1.17.0; ProBuilder 6.1.4 supports editable prototype geometry.
- Meta Quest standalone is the primary target, Android touch the secondary target. The Windows Unity Editor supports keyboard and simulator testing; a standalone Windows build is not a current validated target.
- Blender was used for the preliminary blackbird model; rigging and animations are planned. Package versions and resolved dependencies are recorded in [manifest.json](BirdLifeSimulator/Packages/manifest.json) and [packages-lock.json](BirdLifeSimulator/Packages/packages-lock.json).

Install the matching Unity Editor and Android Build Support with its SDK, NDK and OpenJDK. Open `BirdLifeSimulator/` as the Unity project, then open `Assets/Scenes/FlightPrototype.unity`. `FoundationSmoke.unity` remains the technical reference scene. In the Editor, `StaticObservation`/`FoundationMode` selects the non-VR or Quest preview; keyboard input must be enabled for keyboard debugging. The [setup guide](docs/manual-setup.md) and [quickstart](specs/002-flight-system/quickstart.md) provide the mode and simulator details.

For a device build, stop Play mode, select **BirdLife > Select AndroidTouch** or **BirdLife > Select QuestStandalone**, wait for synchronization and use **BirdLife > Validate Active Profile**. In **File > Build Profiles**, check the matching profile and its enabled `FlightPrototype` scene before building. The profiles override the global scene list and require different XR policies; stop and investigate a validation error. Full setup, build paths and prerequisites are in the [manual guide](docs/manual-setup.md) and [build handoff](specs/002-flight-system/quickstart.md#user-build-handoff-t011-prepared-no-apk-built-by-codex).

## Verification and limitations

| Evidence | Result and limits |
| --- | --- |
| Editor and automated checks | Recorded compilation, scene-reference, mission, selected collision and boundary checks passed. The later viewpoint correction passed isolated simulated-pose regression checks; these do not establish real headset behavior. |
| Quest 2 | The student reported completing the three-food/refuge/restart loop with generally smooth flight and basic tree/rock collision in November 2026. The report predates the latest alignment correction. |
| Android | Earlier device use confirmed launch and basic touch flight; a full current-mission and multitouch/interruption regression remains pending. |
| Builds | An Editor log records `MetaQuestFeature Android` policy mismatch failures followed by a successful build on 20 November 2026. Neither that result nor older APKs prove the current source and profile settings build successfully. |

Physical acceptance remains necessary for Quest body/head alignment during lean and turns, recenter, perspective switching, tracking recovery and mission restart. Stereo UI readability, boundary/contact cases, measured frame timing, sustained thermal behavior and VR comfort remain open. The latest alignment correction is not a comfort certification. Earlier notes about pixelated edges and render settings describe a historical checkpoint; later woodland records report improved clarity but do not provide measured headset performance. Details and dated evidence are in the [validation report](docs/foundation-validation.md), [Week 9 tasks](specs/004-week9-gameplay/tasks.md) and [woodland integration record](specs/005-woodland-terrain/final-integration.md).

## Planned improvements

- Refine the preliminary blackbird model and add a rig and animations.
- Add educational elements, further missions and environmental feedback.
- Refine visuals and validate collision/readability on both target devices.
- Complete Quest comfort/performance and Android touch regression testing.

## Credits and documentation

The preliminary blackbird and animated earthworm models are the student's original Blender work. The placeholder bird, original graybox and gameplay layout are project-authored with Codex/Editor assistance. The user supplied the Skog vegetation package; its local documentation credits Emily Cornell (2025). Its acquisition and license record still requires confirmation; availability as a free package does not establish redistribution rights. The woodland ambience includes "Blackbird (isolated)" by richwise, listed as CC0 on its Freesound source page. Unity packages and samples retain their own notices. See [third-party attribution](docs/third-party-assets.md) and [Skog integration notes](specs/005-woodland-terrain/skog-integration.md).

Codex assisted with planning, implementation, debugging, testing workflows and documentation under the student's direction. The student made project decisions and performed the reported physical device tests. See the [AI assistance disclosure](docs/ai-usage.md) and [selected genuine interaction excerpts](docs/ai-evidence/selected-excerpts.md); automated checks and functional tests are not an independent code or license review.

- [Main Modules](https://docs.google.com/document/d/1s0xvUugMEB8GFLSb5C0Golx6jKGv3lgCni7PzFzqHis/edit?tab=t.0) · [State of the Art research](https://docs.google.com/document/d/18zvAq05GNr29XjrC6TAuxqI5UiN1kP1nkBq7VYK1ikQ/edit?tab=t.0#heading=h.bcldxwdefncd)
- [Week 9 specification](specs/004-week9-gameplay/spec.md) · [plan](specs/004-week9-gameplay/plan.md) · [task and evidence ledger](specs/004-week9-gameplay/tasks.md)
- [Technical setup](docs/manual-setup.md) · [validation and outstanding checks](docs/foundation-validation.md)
- Foundation [specification](specs/001-technical-foundation/spec.md), [plan](specs/001-technical-foundation/plan.md) and [tasks](specs/001-technical-foundation/tasks.md); the [dashboard](docs/dashboard.html) is an older snapshot.

The dated feature records preserve earlier development milestones and their original test scope; their historical pending statements should be read alongside later evidence, not treated as current results automatically.
