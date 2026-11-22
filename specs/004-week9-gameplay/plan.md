# Implementation Plan: Week 9

**Date**: 2026-11-13 | **Branch**: existing `main` | **Spec**: [spec.md](spec.md)
**Current stage**: T025–T028 final perimeter/sky/sun/particles implemented with focused automated checks after T016–T018. Interactive visual/device performance acceptance and T015 remain open. T003–T005 retain the user's earlier Editor confirmation.

## Summary

Quest clarity follow-up (2026-11-18): reuse the existing `Meta Quest (Build Profile)` quality level, clone the working-tree `Mobile_RPAsset` to `Quest_RPAsset`, change only scale 0.8→1.0 and MSAA 1→2, and point only the Quest level to the new asset. Share the unchanged Forward `Mobile_Renderer`; retain the Mobile level and both build profiles. Verify live effective pipelines, persisted GUIDs and protected-file hashes. Record rollback and device A/B procedure in `docs/quest-rendering-clarity.md`; physical acceptance remains pending.

UI-only follow-up to T006–T008: reuse MissionFeedback and the same canvas/text for a timed introduction and compact persistent objective/progress. Non-XR switches that canvas to screen-space overlay/top-left with a CanvasScaler; VR now uses the same small world-space panel with bounded peripheral relocation when it leaves the camera viewing region and a VR-only depth-independent text material (T023 supersedes T022 placement); it is not continuously rotation-locked or parented to the HMD. Style the existing recovery/restart buttons without changing OnScreenButton paths/callbacks or FoodMission. See T022 in tasks.md; manual Play and physical readability remain pending.

Deliver the complete loop, required immersive flight/viewpoint, then readability improvements in the same FlightPrototype. Integrate and verify each small stage before changing another system. Do not rerun the one-time FlightGrayboxBuilder or create a parallel motor/level.

## Technical Context

- C# / Unity 6000.3.25f1. Manifest and lock inspected: URP 17.3.0, Input System 1.20.0, XRI 3.3.2, OpenXR 1.16.1, uGUI 2.0.0, Test Framework 1.6.0, ProBuilder 6.1.4. No dependency changes.
- Targets: Quest 2 standalone and Android touch; keyboard/mouse and installed XR simulator in Editor. Future Windows remains possible without player work now.
- State: in-memory mission only; restart is explicit, no persistence framework.
- Verification: focused state/dynamics assertions where meaningful, Unity compilation and scene reference checks, then manual Play/simulator and physical-device evidence. No APK builds in this work.
- Performance: keep current speed limits and lightweight geometry. Capture comparable before/after device frame timing at the configured refresh rate; no frame-rate or comfort claim without measurement.

## Constitution Check

Before/after design: I scope passes; II shared gameplay and isolated inputs passes; III simulator/device evidence separate; IV staged tasks and gates; V versions inspected and metadata protected; VI AI contribution recorded, no imported assets; VII minimal components and provisional VR tuning. Physical acceptance is pending, not a design exemption.

## Existing systems to reuse

Paths below are relative to `BirdLifeSimulator/Assets/`.

| System | Existing files / objects | Planned change |
| --- | --- | --- |
| Mission collection | `Gameplay/Runtime/FoodCollectible.cs`, FoodLocation_01–03, CollectionFeedback | Keep grounded/radius gating; expose one-time collection/reset; share progress instead of three competing 1/1 messages |
| Flight | `Flight/Runtime/Core/{FlightCommand,BirdMotor,FlightDynamics}.cs` | Same motor; add default-neutral glide intent only if needed, bounded support in shared dynamics; preserve intent when merging commands |
| Quest gestures/input | `Flight/Input/Adapters/{QuestFlightInput,MotionWingbeatInput}.cs`, `Flight/Input/Flight.inputactions` | Preserve two-hand detector and sole Quest producer; compose calibrated lean/glide with explicit fallback/joystick precedence |
| View | `Flight/Input/Adapters/VRViewpoint.cs`, existing XR Origin and observation point | Add immediate/comfort policy; correct reference-offset lifecycle; never assign tracked HMD rotation |
| Other platforms | `KeyboardFlightInput.cs`, `TouchFlightInput.cs`, `BirdFollowCamera.cs`, existing FoundationMode and UI | Preserve controls/camera ownership; add separate mission restart entry points |
| Woodland | `Scenes/FlightPrototype.unity`, `Flight/Materials/Graybox*.mat`, existing trees/shrubs/refuge | Edit in place, preserve metadata; improve palette/detail and confirmed trunk collisions |

## Minimal new components

1. `Gameplay/Runtime/FoodMission.cs`: scene-local progress, distinct portion registration, grounded refuge completion and restart coordination. No singleton; reads motor state and uses existing ResetToRefuge.
2. `Gameplay/Runtime/MissionFeedback.cs`: progress/completion presentation and restart entry point using existing UI. Keep rules out of presentation. Extend platform adapters/action maps for restart requests without moving gameplay rules there.
3. `Flight/Input/Adapters/QuestFlightPosture.cs`: calibrated tracking-local HMD displacement and two-controller extended-arm sampling. Returns intent only; QuestFlightInput remains sole producer.

No additional manager, motor, XR rig, camera framework or mission framework. Preserve standalone feature-003 feedback until mission wiring is complete; afterwards mission presentation owns the shared text.

## Ordered implementation and acceptance gates

1. **Three portions/progress** (T003–T005): extend existing collectible with notification/reset; add scene-local mission count; wire existing locations/UI. Gate: 0/3→3/3 once each, airborne rejection, no change to Return to Nest. This is the initial implementation stage; no completion/restart/VR changes yet.
2. **Complete/restart** (T006–T008): automatic start and explicit Collecting/ReturnToRefuge/Completed states in FoodMission; configurable target in [1, available distinct portions], three in this scene. MissionFeedback owns configurable title/objective/completion/recovery text and progress. Separate restart controls: keyboard N, Quest left secondary/Y, touch button using unused Gamepad/buttonWest; existing platform maps/adapters dispatch UnityEvent to FoodMission.RestartMission without a gameplay assembly dependency. Grounded completion uses the existing motor refuge reference with a finite positive 3D radius. Compare observed bird displacement to read-only BirdMotor.ActualDisplacement to reject reset teleports, then require exit/re-entry if recovery occurred inside the arrival area. No BirdMotor/VRViewpoint change. Gate: premature/airborne/teleported return rejected; physical grounded completion once; two cycles; Return to Nest preserves progress. Reset all portions and return through existing motor API without scene reload. Reset gesture history/release-to-arm at the adapter boundary.
3. **Immediate view and yaw recovery** (T009–T011): preserve explicit recenter calibration, apply absolute bird heading plus intended calibration through XR Origin around the HMD pivot; remove unintended offset rebasing. Immediate mode has no speed cap/dead zone; retain gradual/off comfort options. Gate: rotation-only head movement, >360° repeated turns, teleports, recenter and focus/tracking interruptions in both perspectives. Update feature 002 T020 with evidence, without duplicating its issue.
4. **Core immersive posture** (T012–T015): calibrate neutral in raw tracking space with a stable calibrated horizontal axis, never camera world position. Exclude bird locomotion and origin yaw; use displacement, not HMD rotation, for lean. Add dead zone/sensitivity and clamped output. Arm extension uses configurable two-controller geometry independently of lean calibration; require finite/tracked poses, hysteresis and stable samples. Bounded airborne glide support remains in shared dynamics; no held-pose wingbeat. Joystick input above its dead zone overrides lean; trigger still works, and gestures/lean/joystick/trigger coexist without selectable control modes. Gate: test wingbeat rejection/rearming and interruption safety alongside posture/fallback. Recenter/origin updates, mode/focus/device changes invalidate posture and require fresh neutral calibration before lean resumes.
5. **Visual clarity/collision** (T016–T018): inspect material assignments; update existing URP materials with forest greens, earth browns, a lighter clearing, identifiable food and refuge. Reuse shrubs/simple geometry for modest detail. Reproduce trunk center/base contacts before fitting simple collider replacements only where needed. Gate: unchanged route/clearance and reference integrity; before/after visual and device performance review.
6. **Device/demo evidence** (T019–T021): targeted physical Quest/Android acceptance, record issues and AI contribution, link current milestone from README. No build is authorized by these tasks.

## Regression boundaries and current worktree

Pre-existing local changes: FlightPrototype serialized selectedMode/turnFollowEnabled, AndroidTouch profile, ProBuilder settings; untracked StaticGrayboxView script/meta and Resources.meta. Preserve them. Confirm scene actually uses FoundationMode before later wiring; do not adopt the static-only helper as a second mode controller. Do not alter FoundationSmoke, shared rig prefab or build/XR settings.

## Design artifacts and execution

See [research.md](research.md), [data-model.md](data-model.md), [contracts/interaction.md](contracts/interaction.md), [quickstart.md](quickstart.md), [tasks.md](tasks.md). Scene mutations run sequentially. Collection, viewpoint and materials can be reviewed independently, but implementation follows the gates above. No research agents needed: current design decisions derive from inspected local code and the supplied brief; physical uncertainties are explicit acceptance experiments.

## Earlier authorized lean increment (historical scope)

First complete T023 HUD investigation/fix, then T009–T011 viewpoint, then T012 neutral calibration/lateral lean integrated into QuestFlightInput. Stop this increment before T013 glide dynamics and T014 extended-arm integration; arm/glide remain required planned work. Explicitly supersede earlier selectable fallback wording: joystick and trigger always coexist with lean and gestures. Reuse held X recenter to calibrate seated neutral without a new button binding. No BirdMotor/FlightCommand/FlightDynamics or Android/keyboard change is needed for this lean increment. Physical Quest acceptance remains pending.

## Authorized arm-glide and VR UI stages

Execute T013 first (FlightCommand optional normalized Glide, BirdMotor merge only, shared FlightDynamics descending-only gravity/terminal-speed tuning); compile and compare passive/supported trajectories. T014 then extends existing QuestFlightPosture with stable tracked two-hand geometry and hysteresis; QuestFlightInput supplies Glide, suppressing/rearming posture on impulses while retaining lean/stick and trigger/gesture coexistence. T015 executes focused dynamics/posture/regression checks; simulator/manual/device results stay separate.

Then T024 improves VR-only text size and dynamic content height in MissionFeedback, retaining 6-second intro/peripheral recovery and adding small Objective/restart Button children under existing canvas. Add TrackedDeviceGraphicRaycaster to that canvas, bind event camera from active XR view, reuse existing QuestUIEventSystem/NearFarInteractor actions. Use standard EventTrigger pointer events for dwell/fresh-press restart guard and adapter-directed trigger ownership via UnityEvents; restart requests route through existing Quest adapter reset hygiene to FoodMission.RestartMission. No new custom component is needed. Non-XR UI/material/layout and Android touch buttons are unchanged.

## Authorized woodland increment T016–T018

Reuse six existing opaque URP/Lit materials and all gameplay/terrain hosts. First apply natural palette and contrasting refuge landing material; then reproduce all trunk contact discrepancies before correcting them; finally add twelve render-only detail objects under WoodlandGraybox/DecorativeDetails. No runtime scripts, packages, lights, particles or extra habitats. Manual readability and matched Quest performance remain acceptance gates.

Trunk capsule taper was reproduced at the base of all nine cylinders. Use one convex hull from the existing 80-triangle cylinder mesh under each Trunk/Collision, retaining the old capsule disabled. This matches the flat base and circular sides more closely than a box while keeping one active collider per trunk and avoiding complex forest mesh collision. Do not replace unrelated shrub, crown, terrain or landing colliders.

Future art integration: preserve tree/location/refuge hosts, transforms, collision children and gameplay components. Disable placeholder MeshRenderers and add appropriately scaled visual-only prefab children; strip imported colliders/scripts/lights and fit existing collision only after focused contact review. Do not delete FoodLocation hosts, FoodPlaceholder collection visual references, FutureBirdStart or mission/UI anchors. No framework is required.

Boundary inspection: floor remains x/z ±30m; four 0.4m-high edge bars lie at ±29.85m and four thin height markers reach 12m. Trees at roughly 22–25m leave visible gaps to the edges; no continuous woodland screen exists, especially from altitude. Later, separately authorize a narrow visual apron and sparse opaque background tree/shrub clusters outside the playable footprint, testing silhouettes at refuge, all food sites and flight height. Keep motor bounds, current edge colliders, food positions and playable terrain unchanged initially. No apron, fog, expansion or boundary concealment was implemented here. Ambient particles require a separate scoped task after a measured Quest baseline.

## Final atmosphere implementation sequence

T025 inspects representative gameplay-height views and adds visual-only BackgroundForest clusters outside x/z ±30m, with stable Tree/Shrub hosts and replaceable Visual children. Reuse built-in existing meshes and palette materials; no runtime generation or new colliders. Local decorative ground skirts may mask floor seams outside the playable footprint; they are visuals only, not terrain expansion. T026 then authors one inexpensive static clouded daytime sky using Unity's built-in sky shader, tunes the existing sun and scene ambient only, without changing shared pipeline assets. T027 adds bounded leaf/mote ParticleSystems under independently disableable AmbientParticles, using simple shared materials/meshes and built-in modules. T028 verifies saved references, protected files, materials, limits and sample renders; records inventory and manual/device gates. Do not restructure existing objects or alter completed task history.

## Focused tree refinement

T029 changes only the 96 visual mesh transforms under the 32 BackgroundForest Tree_XX/Visual hosts. Reuse two foliage ellipsoids per tree with several proportion families, nonuniform scales, rotated/off-center merged lobes and varied visual trunk thickness/lean. Keep anchors, density, geometry/material cost and colliders fixed. Compare cross-tree bounding-box overlaps and angular crown coverage conservatively, plus representative before/after renders. Original nine collider-bearing trees remain untouched to avoid visual/collision mismatch. Placeholder primitive limitations remain documented; no detailed tree meshing.

T030 simplifies CrownLower through centered oval scaling/yaw and disables CrownUpper MeshRenderer on all 32 background trees. Retain dormant upper objects/meshes for stable hierarchy/object counts, but render no double crowns. Existing trunks, visual anchors, materials and all foreground/collision objects remain untouched. No new production assets/scripts.

## Final submission pass T031

Freeze runtime, scene and graphics behavior because no pre-submission Quest retest is possible. Inspect camera/posture responsibility boundaries and rendering configuration, reproduce translation association in a disposable preview, verify scene bindings/compilation health and Git/meta hygiene, update README/current evidence/AI attribution. See docs/foundation-validation.md for the inspected baseline and deferred conservative graphics experiment. Documentation completion is not T015/T019/T020 device acceptance; retain T021 final human/reproduction review as pending where not executed.


Quest stabilization follow-up (2026-11-20): retain shared motor/inputs and explicit recenter; separate visual alignment from lean calibration, measure actual HMD-to-observation-anchor error in bird-local coordinates, keep 0.18m lateral limit, refresh before rendering without duplicate smoothing, and disable only main-scene automatic yaw-follow as a reversible comfort experiment. Implementation/543 isolated assertions and physical acceptance checklist: `../005-woodland-terrain/final-integration.md`, Quest alignment stabilization section. Physical device acceptance remains pending.


Restored Quest heading-follow (2026-11-20): the temporary no-yaw-follow experiment above is superseded. Preserve automatic bird-heading follow in both perspectives by rotating XR Origin about the neutral observation anchor, preserving tracked camera local pose and physical lean displacement. Retain independent visual compensation and ease recovery after discontinuities/suspend. Compile/6,361 isolated assertions passed; Quest physical acceptance remains pending. See feature-005 final-integration.md, Restored heading-follow section and T030/T031.
