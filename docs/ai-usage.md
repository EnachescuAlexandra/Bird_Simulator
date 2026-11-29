# Public AI assistance disclosure

## Current project summary

OpenAI Codex assisted with planning, implementation and review using repository inspection, command-line tools and Unity Editor/CLI workflows. I developed the project concept, research and design, selected and approved stages, created the original blackbird and animated earthworm in Blender, and performed the reported Editor and device tests and recordings. The detailed entries below preserve historical evidence and its original scope; later results supersede earlier pending statements only where explicitly confirmed.

| Area | AI assistance and my role |
| --- | --- |
| Research and planning | I worked on the State of the Art and Main Modules; Codex assisted with Spec-Driven Development, specifications, plans and task records. |
| Unity setup | Codex assisted with package and profile setup, foundation scene wiring, build guards and verification. I configured Quest OpenXR and operated the devices; not every serialized setting has established authorship. |
| Flight and input | Codex drafted and edited shared movement, ground locomotion, separate Quest/touch/keyboard adapters and wingbeat handling. I directed the design and reported Editor and device observations. |
| VR interaction | Codex implemented and investigated seated lean, viewpoints, recentering, head/body alignment and yaw-follow. I supplied physical Quest feedback and tested the current application. |
| Mission, menu and food | Codex assisted with collection, mission state, menus, gameplay modes, input gating and randomized distribution, including focused tests. I chose the gameplay and manually tested both modes on Android and Quest. |
| Woodland and visuals | Codex assisted with graybox and habitat integration, collision cleanup and bird presentation. I supplied Skog and created the preliminary blackbird and animated earthworm in Blender; the bird corrections remain preliminary. |
| Documentation and Git | Codex maintained evidence, attribution and documentation, reviewed repository changes and prepared explicitly requested commits. Scoped scans are not a guarantee that all secrets or licensing issues have been found. |

On 29 November 2026, manual Android and Quest tests confirmed the main gameplay and mission flows, while an Android menu button positioning issue and an occasionally off-center Quest pause menu remained. Tracking recovery, multitouch interruptions, complete profile validation, measured performance and formal comfort remain open. See [feature 006 tasks](../specs/006-gameplay-modes/tasks.md), [feature 007 tasks](../specs/007-dynamic-food-distribution/tasks.md) and [validation](foundation-validation.md).

The available records and selected excerpts identify Codex; they do not establish a separate contribution by another AI tool or a complete record of every interaction. No missing prompts, results or authorship percentages are reconstructed. Unity/XRI samples and Skog retain their separate provenance as described in [third-party assets](third-party-assets.md).

## Week 9 planning — 2026-11-13

Focused placeholder refinement: Codex adjusted only 96 existing background-tree visual
transforms (asymmetric crown proportions/rotations, height, visual trunk thickness/lean).
No new mesh, object, material or runtime code. Existing gameplay/collider trees and
stable visual hosts remained unchanged. Six representative offscreen renders inspected;
cross-tree crown bounding-box overlaps reduced 17 to 13, with coarse sampled angular
coverage 99.0% to 97.6%. These are geometric indicators, not full visual acceptance.
Saved-scene checks preserved 959 protected components/references and 90 protected file
hashes; material/compilation health passed. Primitive appearance, manual/device review
and T015 remain pending. No builds, commits or pushes.

Final atmosphere follow-up: at the student's explicit request, Codex added scene-only
BackgroundForest composition (32 trees, 24 shrubs, four visual skirts), two small built-in
particle effects, a mathematically baked static daytime/cloud PNG with Unity's built-in
panoramic sky material, and conservative edits to the existing sun/ambient lighting.
No external artwork/package, custom runtime script, shader or forest framework was added.
New objects use stable replaceable visual hosts; gameplay/colliders/input remain untouched.
Codex inspected six before/after offscreen gameplay-height/upward renders, ran isolated
20-second particle simulations, saved-scene/material/reference checks (576 baseline
components and their object references unchanged) and verified 90 protected file hashes.
The additions are 225 GameObjects, 124 MeshRenderers, 70,192 mesh triangles, two particle
renderers, two materials and one 1024x512 texture; maximum live particles 30 (360 mesh
triangles). These inventories and automated checks do not establish device frame rate,
interactive visual acceptance, stereo rendering or comfort. T015 and physical gates remain
pending. No builds, commits or pushes were performed.

Woodland T016–T018 follow-up: Codex inspected the existing scene and authored Editor-only
palette/scene edits: six existing opaque URP materials, contrasting refuge landing,
nine confirmed trunk capsule-taper corrections using existing low-poly convex cylinder
hulls, and twelve render-only leaf/twig details (+552 triangles, no added active colliders).
It documented future visual-only asset replacement and boundary concealment without
implementing terrain expansion or particles. Before/after base and bird-sized capsule
queries reproduced/corrected all nine cases. Focused saved-scene checks passed 420
assertions including 335 retained/unchanged protected component serializations; 67
protected file hashes were unchanged. Compilation health/material compatibility passed;
no runtime C# was changed. Manual visual/contact review, simulator use, Quest performance
and comfort remain pending. No imported assets, packages, builds, commits or pushes.

Arm-glide/UI implementation follow-up: Codex extended FlightCommand, its merge and
shared FlightDynamics with optional descending-only glide support; extended the existing
QuestFlightPosture/QuestFlightInput with stable tracked arm geometry and concurrent
inputs; and refined MissionFeedback plus its existing FlightPrototype canvas with
larger fitted text, Objective replay and guarded controller-selectable restart. No new
custom component, package, scene or flight motor was introduced. The student restarted
Pipeline after compilation reloads. Compilation passed; focused Editor assertions passed:
61 dynamics/command, 21 posture/priority, 15 lean regression, 23 mission regression,
5 raw-controller guards, 24 offscreen-rendered UI/raycast/pointer checks and 12 saved-scene
reference checks. Fifteen protected file hashes remained unchanged. These are automated
Edit Mode checks, not interactive simulator, physical controller, stereo readability or
comfort validation. T015 and device gates remain open; no builds, commits or pushes.
Earlier statements below describe their respective historical increments.

VR follow-up: Codex inspected the reported Quest HUD disappearance and demonstrated
that the old bird-relative panel can move behind the viewer. It implemented bounded
peripheral relocation and a small VR-only stereo-aware depth-independent text material,
then immediate XR Origin yaw following with retained calibration, and seated positional
lean in QuestFlightPosture. Joystick/trigger and gestures coexist without selectable
control modes. Existing motor, mission, Android/keyboard input, profiles and XR settings
were preserved. Compilation and isolated Editor checks passed (17 HUD geometry,
27 yaw/pose, 15 lean/priority and 7 synthetic raw-HMD assertions). One ambiguous type
compile error was corrected before final verification. The student restarted Pipeline
after reloads. Physical Quest HUD rendering, simultaneous input timing, real calibration,
tracking recovery and comfort remain pending; no manual simulator flight or build is
claimed. Extended-arm glide remains required planned work, outside this lean increment.

UI-only follow-up: at the student's request, Codex refined MissionFeedback and existing
FlightPrototype UI: timed opening text, compact objective/progress, top-left non-XR
layout, peripheral bird-reference VR panel and distinct recovery/restart touch styling.
FoodMission and input logic were preserved. Compilation and 19 focused Edit Mode
reference/formatting/layout assertions passed; Play Mode, XR simulator readability and
physical Quest/Android comfort/usability remain pending. Student restarted Pipeline
after domain reload. No artwork, packages, scene duplication or builds were introduced.

Stage 2 follow-up: after the student's Editor confirmation of three collections,
3/3 and recovery persistence, Codex clarified the SDD return rule and implemented
automatic mission beginning, configurable text/food target, explicit mission states,
physical grounded completion and restart. Existing adapters dispatch separate restart
requests; the scene reuses its refuge, collectors and UI, adding one touch button.
Unity compilation, 23 isolated Edit Mode behavior assertions and 19 reference checks
passed. Synthetic held-input checks were skipped because the Editor lacked focus;
manual input, scene-route, XR simulator and physical Quest/Android acceptance remain
pending. BirdMotor/VRViewpoint and protected references/settings were unchanged.
The student restarted Pipeline after domain reload. No build or new scene was made.

Stage 1 follow-up: at the student's explicit request, Codex implemented T003–T005
only: extended FoodCollectible, added FoodMission/MissionFeedback and wired the
three existing FlightPrototype food locations through Unity Editor. Codex ran Unity
compilation, 18 isolated Edit Mode behavior assertions and 19 saved/reopened scene
reference checks; protected-file hashes were unchanged. The detailed results and
pending route/UI/device checks are in `specs/004-week9-gameplay/tasks.md`.
No manual Play/simulator or physical Quest/Android validation, mission completion,
mission restart, flight/viewpoint change, visual polish or APK build is claimed.

Codex inspected the relevant existing code, scene references, feature 002/003 records,
constitution and dependency files, then prepared `specs/004-week9-gameplay/` from the
student's milestone brief. This contribution covers SDD documents only; no Week 9
runtime implementation, Editor test, physical-device test or human acceptance is claimed.
Existing scene and profile edits were preserved. The student still needs to review
the plan and confirm any later physical Quest/Android results.

AI tool: OpenAI Codex, used with source inspection and Unity Editor tools. This prototype is AI-assisted work directed and physically tested by the student; it is not presented as entirely handwritten or independently audited code.

## What AI helped with, and who decided

| Activity | AI contribution | Student contribution / limits |
| --- | --- | --- |
| Brainstorming and scope discussion | Explored implementation options and tradeoffs within the supplied bird/woodland concept | Student supplied the thesis/educational concept, Main Modules reference and platform/coursework priorities. No separate pre-session brainstorming transcript is claimed. |
| Critical design review | Compared scene duplication with component reuse; evaluated shared motor/adapters, tracked-camera ownership and ProBuilder choices | Student challenged over-complex approaches, required genuine editable geometry and corrected the required runtime mode-switching workflow. |
| Specification and planning | Drafted/refined Spec Kit spec, plan, contract, task ordering and acceptance/evidence records | Student defined scope and later authorized reordering, implementation stages and scoped weekly closure. Detailed unperformed criteria remain T021. |
| Code and scene authoring | Drafted/edited motor, platform adapters, gesture detector, viewpoint integration, procedural geometry, UI and narrow build tooling | Student supplied constraints, approved stages, operated Unity as needed and reviewed visible behavior; a complete independent line-by-line review is not asserted. |
| Debugging and evaluation | Inspected XRI behavior and mode ownership; identified the extra EventSystem lifecycle problem and proposed a scene-local fix | Student reported defects, restarted tooling after reloads, confirmed UI/simulator behavior and performed physical tests. |
| Documentation and dashboard | Wrote/refined README, disclosure, evidence summaries, task tracking and standalone HTML dashboard | Student requested the professor-facing handoff and supplied test outcomes/known limitations. No test result was invented to fill missing evidence. |

## Concrete decisions, rather than code generation alone

- **Preserve a known-good baseline:** the student explicitly prohibited repeating completed foundation setup. AI compared existing assets and evolved FlightPrototype while retaining FoundationSmoke. [E01](ai-evidence/selected-excerpts.md#e01--inspect-first-and-preserve-the-foundation)
- **One movement implementation:** a shared FlightCommand/BirdMotor/FlightDynamics core replaced the need for separate Quest/Android movement rules; input remains platform-specific. [E02](ai-evidence/selected-excerpts.md#e02--shared-motor-separate-inputs)
- **Evaluate the actual deliverable:** genuine ProBuilder geometry was required, rather than treating package installation or renamed primitives as completion. [E03](ai-evidence/selected-excerpts.md#e03--require-genuine-editable-geometry)
- **Accept a human correction:** the student pointed out FoundationSmoke already switched modes during Play. Direct FoundationMode reuse was chosen over duplicating a scene or keeping a second selector. [E04](ai-evidence/selected-excerpts.md#e04--challenge-the-camera-mode-design)
- **Diagnose instead of layering managers:** XRI can create an EventSystem when none is active. AI inspected that path and placed the Quest EventSystem under the existing rig so its lifetime follows rig activation; the student confirmed switching/UI behavior. This is a paraphrase of the S5 user-facing assistant message at JSONL line 2753, not a reconstructed quotation.
- **Use device feedback to revise priorities:** the student confirmed real Quest wingbeats/trigger fallback and Android controls, but reported arm fatigue, viewpoint limitations and restart offsets. Initially deferred T020 work was subsequently implemented under the professor's seated-first requirement, alongside T019 ground movement and feature 003 food collection. Codex assisted implementation, scene integration and focused checks; the student supplied simulator results and physical Quest observations. Known yaw/collision/controller-visibility issues and physical comfort/device acceptance remain open. Genuine prompts and scoped results are recorded in [E09–E12](ai-evidence/selected-excerpts.md#e09--seated-first-vr-viewpoint-work); [E06–E08](ai-evidence/selected-excerpts.md#e06--physical-quest-feedback-and-fallback) retain their historical scope.

## What was actually verified

Existing records distinguish Editor compilation/reference/motor checks from student-reported physical tests. The student reports that Quest launches and joystick, real two-controller wingbeats and trigger fallback work; Android launches and basic touch flight controls work. [E05–E08](ai-evidence/selected-excerpts.md#e05--human-editor-validation) and the [validation record](foundation-validation.md) preserve that distinction. T001–T018 are closed for weekly delivery/basic functional scope, not as a blanket pass of every original detailed criterion.

Timed route/glide checks, interruption/rearming/rejection cases, Android simultaneous multi-touch and measured comfort/performance remain follow-up validation. No new Play session, APK build, device test or performance measurement was performed for this documentation audit. No authorship percentage, invented time log or claim of full human code review is supplied.

## How the professor can inspect the workflow

1. Read the [source inventory and privacy limits](ai-evidence/sources.md) and [genuine selected interaction excerpts](ai-evidence/selected-excerpts.md).
2. Compare those instructions/reports with the [feature-002 tasks](../specs/002-flight-system/tasks.md), [contract](../specs/002-flight-system/contracts/flight.md) and [actual source](../BirdLifeSimulator/Assets/Flight/).
3. Review the recorded implementation changes; they do not independently prove device behavior.
4. Read the [validation record](foundation-validation.md) for reported results and remaining limitations. Original logs exist privately; no raw session export is published.

Selected genuine excerpts were reviewed and published with their original meaning preserved; private context and raw messages are omitted. Earlier unavailable brainstorming or missing device recordings are not reconstructed. This disclosure is prepared for professor review; the student should still check the attribution and choose what to demonstrate privately.

<details>
<summary>Historical component-level register and supporting evidence (retain original scope)</summary>

# AI assistance record

Historical register. Tool: OpenAI Codex, with source inspection and Unity Editor tools. This records material assistance, not human authorship
or an assertion that every generated line has received a human code review.

## Where AI was used

The table below identifies concrete locations and purposes, rather than attributing the
entire project to AI. Codex generated draft code and subsequently edited/debugged the listed
foundation components under the student's instructions. The record is at file/component
level; it is not a reliable line-by-line reconstruction of every edit or an authorship percentage.
Paths are relative to the repository root.

| Location | AI contribution and purpose | Human contribution / verification |
| --- | --- | --- |
| [SmokeTarget.cs](../BirdLifeSimulator/Assets/Foundation/Runtime/SmokeTarget.cs) | Drafted/edited shared cyan/yellow toggle, activation count and initial-state reset | Student reported visible color changes and reset tests; no complete code review claimed |
| [NonVRSmokeInput.cs](../BirdLifeSimulator/Assets/Foundation/Runtime/NonVRSmokeInput.cs) and [NonVR.inputactions](../BirdLifeSimulator/Assets/Foundation/Input/NonVR.inputactions) | Implemented Space and button adapters to the shared behavior; prevented duplicate UI keyboard activation | Student tested Space/button sequence and Android functionality |
| [VRSmokeTest.cs](../BirdLifeSimulator/Assets/Foundation/Runtime/VRSmokeTest.cs) | Implemented right-controller trigger adapter and Editor-only simulator activation | Student reported simulator response, then Quest controller tracking/trigger response |
| [FoundationMode.cs](../BirdLifeSimulator/Assets/Foundation/Runtime/FoundationMode.cs) | Implemented runtime bootstrap and exclusive mode/input/camera selection; profile-specific player default with non-VR Editor default | MCP inspected isolation; student checked switching, repeated Play and reset |
| [FoundationBuildGuard.cs](../BirdLifeSimulator/Assets/Foundation/Editor/FoundationBuildGuard.cs) | Implemented shared-Android XR synchronization and prebuild validation; corrected unsafe Play-transition synchronization after a reported defect | Student reported the defect and confirmed the post-fix manual test; validation evidence retains the failure |
| [FoundationSmoke.unity](../BirdLifeSimulator/Assets/Scenes/FoundationSmoke.unity) and [VRRig.prefab](../BirdLifeSimulator/Assets/Foundation/Prefabs/VRRig.prefab) | Used Editor/MCP to wire UI/targets, adapt existing XRI prefab and simulator, and configure modes | Initial smoke geometry was made manually by the student; student approved the saved non-VR state and observed rendering. Unity authored the source XRI samples |
| [Build Profiles](../BirdLifeSimulator/Assets/Settings/Build%20Profiles/), [manifest](../BirdLifeSimulator/Packages/manifest.json), [lock file](../BirdLifeSimulator/Packages/packages-lock.json), XR/XRI project configuration | Assisted package selection/setup, profile overrides and build verification; recorded actual resolved versions and manifests | Student performed manual Quest OpenXR/Fix All setup and device operation; not all Editor serialization changes have established authorship |
| [Feature documents](../specs/001-technical-foundation/), [constitution](../.specify/memory/constitution.md), [README](../README.md) and [validation](foundation-validation.md) | Drafted/refined specifications, task breakdown, technical research, public README, test evidence and continuation documentation | Student supplied scope, educational direction, author details and reported outcomes. Full document/attribution review remains pending |

Do not present AI-assisted implementation as entirely hand-written. Human design decisions,
manual Unity actions and reported tests above remain distinct contributions. Original Unity
samples retain their separate provenance in [third-party assets](third-party-assets.md).

## Recorded stages and verification evidence

| Stage | Contribution and affected artifacts | Verification / human involvement |
| --- | --- | --- |
| Foundation planning | Spec Kit constitution and technical-foundation specification, plan, research, contracts and tasks under `.specify/` and `specs/001-technical-foundation/` | User supplied scope, principles and staged instructions; future features excluded |
| Tooling setup | Unity Editor tooling setup | Tool discovery and Editor-object checks recorded; restarts were performed when needed |
| Smoke implementation | `Assets/Foundation/` shared target, input adapters, input asset, mode selector, VRRig and scene wiring | User supplied initial smoke geometry, approved non-VR scene save, and manually checked keyboard/button/simulator behavior; MCP verified isolation/compilation |
| Build configuration | Native build profiles, OpenXR/XRI setup and `FoundationBuildGuard.cs` | User configured Quest OpenXR validation; guard regression reported by user and corrected; post-fix Play and restart checks confirmed; effective XR policies checked |
| Foundation builds | Both APK builds and manifest/report inspection | Both succeeded; SHA256, messages and limitations recorded; user subsequently reported Quest 2 tracking/trigger and Android 15 functionality |
| Documentation review | README, this record, attribution, validation/continuation/task updates and Git audit | Documentation/file inspection only; no new builds or implementation changes. `.utmp` ignore and removal of temporary constitution review comment verified from interrupted work |
| Flight planning | Week 2 specification, technical design/research, contracts, validation guide and tasks in `specs/002-flight-system/`; README roadmap | Student supplied milestone/scope and eight-hour budget. Codex inspected committed architecture and official movement/XR/input documentation; document consistency reviewed, no flight implementation/runtime/build/device test performed |

Human confirmations cover the specific reported tests, not an independent audit of all code,
licenses, documentation or performance. No measured frame timing, timed warm-up/observation,
comfort acceptance or fresh README-based reproduction is claimed. The student
confirmed reading and validating this AI record and the foundation documentation. Separate
review of third-party attribution/licenses was not explicitly confirmed, so T023 remains
partially complete; T024 reproduction remains pending. Existing defects/warnings and hardware identity gaps are
recorded in [validation](foundation-validation.md).

## Static graybox increment

Codex read the student's finalized Main Modules PDF (including journey diagrams/storyboard),
corrected the existing feature-002 plan for Quest-first development, and authored
`Assets/Flight/Editor/FlightGrayboxBuilder.cs`. Unity Editor/MCP executed it to create
`Assets/Scenes/FlightPrototype.unity`, six plain URP graybox materials and their metadata.
Geometry uses Unity primitives; no external models, textures or sounds were imported.
The one-time builder refuses existing output so subsequent manual layout edits are preserved.
Codex verified compilation, references/counts, dimensions, central clearance, save/reopen,
overwrite refusal and unchanged protected-file hashes; inspected a Scene-view screenshot.
The student supplied requirements and restarted Pipeline after domain reload. Student visual
review, real headset scale/comfort, bird, XR integration and flight remain pending. This
increment does not extend earlier foundation/device evidence or claim human code review.
Checkpoint cleanup subsequently aligned README/planning, added T017 physical flight validation
and documented the collider mismatch. No scene/code correction or new Unity/device test
was performed during cleanup; MCP was unavailable. All existing assets were preserved.

Third-party samples are Unity-authored, not AI-generated; see
[third-party assets](third-party-assets.md). No final bird/forest artwork or flight system
was added; the primitive graybox is temporary. Credentials and full raw conversation transcripts are not published; selected reviewed excerpts are linked above.

## Weekly flight prototype closure

Codex assisted with ProBuilder/collider refinement; MockBlackbird procedural geometry, prefab and materials; FoundationMode reuse; VRViewpoint; Runtime/Core FlightCommand, FlightDynamics and BirdMotor; KeyboardFlightInput, QuestFlightInput, TouchFlightInput, MotionWingbeatInput, BirdFollowCamera and Flight.inputactions; scene wiring, native profile entry selection and FoundationBuildGuard. The student supplied priorities/design corrections and performed reported Editor, physical Quest 2 and Android tests. Codex consolidated Spec Kit/evidence/setup/provenance and authored docs/dashboard.html. Earlier pending statements describe the increment when written; later confirmations are in validation. Dashboard/document review and scoped Git checks are not new runtime/device tests, independent code review or comfort/performance certification. No final artwork or generated bitmap assets were introduced.
</details>

Week 9 T030 follow-up: Codex simplified only the 32 background tree crowns to one visible existing oval/sphere mesh each, retaining disabled upper-crown renderers to preserve hierarchy/object count. Same scene saved/reopened; serialized protected components unchanged, 417 objects/13 referenced materials retained, no new production asset/code. Active background mesh triangles reduce to 45,616. Manual visual/device acceptance remains pending; no builds/commits/pushes.

Final Week 9 submission review (2026-11-13): the student reports a physical Quest 2 APK
trial with generally functional mission/immersive controls, but lean-related first-person
body separation and jagged edges. Codex inspected the tracked-head/anchor/posture code,
ran 16 isolated XR Origin/anchor checks and 12 scene-reference checks, and recorded the
current 0.8 render scale / MSAA-off baseline. No runtime, scene, tracking or graphics setting
change was applied because no further physical retest is available. README, Week 9 SDD
and validation evidence now distinguish implemented features, partial user observations,
unknown headset eye-buffer/frame-time values and unresolved comfort/quality gates. One
combined read-only Editor query timed out; smaller queries completed. Full device and
comfort acceptance remained open.

## Week 9 gameplay expansion and validation — through 2026-11-29

I defined the project concept, gameplay and design requirements, made and reviewed implementation decisions, created the original preliminary blackbird model and the animated earthworm in Blender, and supplied the blackbird recording. I performed Unity Editor, Android and Meta Quest 2 testing and recorded gameplay and Blender demonstrations. I identified the Android button outside the visible screen and the occasionally off-center Quest pause menu. My modelling and animation were not AI-generated.

Codex assisted with SDD planning, gameplay modes, menus, input gating, dynamic food distribution, selector tests, scene integration, audio and documentation. The 19 independent selector checks passed; they do not replace Unity physics or device tests. The existing asset attribution records preserve third-party provenance and the unresolved Skog license question.

To investigate the bird presentation, Codex compared temporary Unity renders, applied reversible scene-instance shoulder and tail adjustments and introduced a first-person visual configuration. The result remains preliminary and was not accepted as a finished visual correction. Pipeline disconnected or remained in script reload during Codex Play Mode verification; a Unity recompile reported no errors. The original FBX was not overwritten. Read-only comparison later found the flight motor, camera, HMD compensation, lean steering, yaw-follow and recentering code unchanged by the bird integration. Codex also reviewed SOLID tradeoffs, noting concrete coupling and extension limitations rather than claiming complete compliance.

On 29 November 2026, my Android and Quest 2 tests confirmed both modes, menu interaction, pause/resume/restart/return, HUD and flight controls; Quest rays and readable menus; 5–7 food portions, mission completion, randomized restart, recovery and state preservation; visible animated earthworms and indicators; and food collection at accessible encountered locations. No new tracking or recentering issue was observed. These results do not establish accessibility of every candidate point, interruption/multitouch edge cases, exhaustive profile validation, measured performance or formal comfort.

Codex reviewed asset references, attribution and security, and reorganized the README and SDD documentation using the confirmed manual results.
