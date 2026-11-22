# Tasks: woodland terrain Phase 1

- [x] T001 Inspect versions/packages, saved scene ground/woodland hierarchy, mission anchors, refuge support, colliders and BirdMotor boundaries. Report recommended terrain/boundary architecture before implementation.
- [x] T002 Define isolated prototype and later integration gates in spec.md/plan.md; preserve current active-feature pointer and existing feature histories.
- [x] T003 Implement Editor-only seeded generation, validated parameters, flat mission footprint, modest TerrainData/layers, no-collider backdrop and layout-only anchor markers. Generate to unique paths and restore the original scene.
- [x] T004 Generate/save/reopen separate preview; verify compilation, reproducibility/seed variation, height/slope/flat mission area, collider support, material/scene/GUID references and protected-file hashes. Inspect representative renders. Record exact outcomes below.
- [ ] T005 Obtain human approval of preview terrain/edge/horizon design and candidate vegetation assets. Main-scene integration requires separate explicit authorization; no main-scene change is authorized now.
- [ ] T006 Phase 2: import user-selected forest assets with license records, optimized URP materials/LODs, seeded vegetation/no-spawn regions and limited collision. No detailed vegetation generated in Phase 1.
- [ ] T007 FUTURE, authorization required after T005: integrate approved editable Terrain/vegetation in FlightPrototype, preserving Week 9 gameplay, all three FoodCollectibles and mission links, refuge, XR/HMD/input, effects and existing GUIDs. Keep terrain/vegetation/background/landmarks logically separate, vegetation as prefab instances and WoodlandGraybox as reversible backup. Hide only audited obsolete visuals; independently audit/record redundant ground collider changes and validate obstacle replacements. Preserve preview/source assets and manual edits.
- [ ] T008 FUTURE, separate boundary authorization required: extend exploration to approximately 120m diameter inside the approved 150m Terrain, with continuous decorative forest beyond it and no escape into non-collidable background. Define shared containment/altitude policy and verify Quest VR comfort before acceptance; retain Android/PC compatibility. No boundary implementation in current phase.
- [ ] T009 OPTIONAL FUTURE, authorization required: terrain-height realignment tool for selected feeding/refuge/vegetation objects, with proposed-change preview, explicit confirmation, support/offset checks and Undo. No automatic or silent movement after terrain edits/regeneration.
- [ ] T010 FUTURE final acceptance: verify single main FlightPrototype, editable/modular environment, preserved effects/references, focused compilation/collider checks, three-food mission/return/reset/restart, all input paths and functioning boundary containment. Physical Quest boundary comfort is mandatory; record Quest/Android performance and PC checks separately. Keep unexecuted checks open.

Future constraints recorded on 2026-11-18 are documentation only. T006–T010 require later stage authorization; their presence in this checklist does not permit execution. No integration, realignment tool, new gameplay feature, APK, commit or push is authorized now.

- [x] T011 Phase 2 preparation only (2026-11-18): inspect saved preview/Terrain generation/Recipe, prepare vegetation folder scaffolding and import/license guidance, and document a configurable prefab-placement design with exclusions, Terrain height/slope sampling, deterministic candidates, preview/confirmation/Undo and non-overwriting batches. No placement tool or models implemented/imported; no scene changes.
- [ ] T012 Await user-selected/imported small tree/shrub/ground-plant palette; review licensing, scale/pivots, URP materials, prefab links, LODs and optional collision before authorizing any placement implementation or small review-scene batch. All device/performance and actual imported-asset validation remain pending.

T011 is the only newly authorized preparation increment. T006–T010 remain future work. File/metadata checks for the scaffold and documentation consistency are appropriate; no fresh C# compilation or mission execution is required for this documentation/folder-only increment. Human asset selection, import review and physical performance checks are unexecuted.

T011 verification: Unity confirmed saved preview asset availability, 150 × 150m TerrainData, 257 height resolution, two soil layers and zero Terrain tree instances. New scaffold folders registered through AssetDatabase with valid folder/file .meta pairs. Active FlightPrototype remained clean; compilation-failure flag false, without a new compilation run. SHA-256 comparison preserved all 807 existing Assets/Packages/ProjectSettings files included in this increment's baseline. Scoped whitespace check passed. No vegetation placement or scene modification was performed.

## Subsequent authorized Skog habitat increment — 2026-11-18

This later user request authorizes editor-time placement and a NEW playable copy of FlightPrototype. Earlier preparation-only statements are historical; original main-scene integration, boundary expansion and physical acceptance remain gated.

- [x] T013 Inspect all imported Skog prefab/LOD/material/collider inventories and both local PDF guides; keep package intact and identify absent log assets. Record URP support versus pending Quest stereo/performance evidence.
- [x] T014 Implement bounded deterministic authoring with unique output folders, project-owned linked prefab/material variants, copied current TerrainData, protected mission/corridor layout and a full multi-layer woodland habitat in a playable FlightPrototype copy. Retain original gameplay/environment systems and backup hierarchy; no primitive substitute forest.
- [x] T015 Perform focused compilation, source/terrain/prefab/reference/collision checks and representative renders; run the programmatic playable mission route. Results and limitations in skog-integration.md; completion of these checks does not accept physical input/performance.
- [ ] T016 Investigate/reproduce Input System Gamepad/Dpad errors observed on Editor touch-mode activation before claiming touch acceptance. Separate input-fix authorization/review if a code/settings change is needed; current input files remain untouched.
- [ ] T017 Human visual review of the final playable candidate, full controls/flight-feel route, LOD transitions and Quest stereo/comfort/performance, Android device timing and PC checks. Original graybox obstacle replacement and boundary expansion remain separate stages.
- [x] T018 Authorized candidate-only visual cleanup: audit graybox visuals/colliders/scripts; hide twelve obsolete collision-free decorative renderers; retain visible gameplay obstacles/landmarks and feeding/refuge cues; verify all 605 LOD groups without removing levels, serialized-reference/terrain preservation and the programmatic three-food/refuge/restart route. See skog-integration.md cleanup section for retained primitives, existing touch errors and pending physical acceptance.
- [x] T019 Diagnosis only: capture full Gamepad/Dpad exception, reproduce in original FlightPrototype, compare serialized/active input components, identify OpenXR 1.16.1 case-insensitive layout collision and distinguish Editor registration from player feature gating. Proposed vendor fix and pending authorization/physical validation in input-dpad-diagnosis.md. T016 remains open for correction and device acceptance; no implementation authorized/applied.
- [x] T020 Authorized OpenXR 1.17.0 upgrade: verify package dependencies, compilation, preserved XR settings and Gamepad/Dpad creation in both scenes. See input-dpad-diagnosis.md for package migration and tests; T016 remains open for physical-device acceptance.

AI contribution: Editor composition/placement code, project material tuning and source-based leaf patch mesh; no external model generated or downloaded. User supplied the Skog pack. Local PDF extraction helper was installed only under ignored local-notes, not in Unity packages.

Final candidate: `Assets/WoodlandVegetation/Integrations/Habitat_19427 1/WoodlandHabitat_Playable.unity` (637 linked instances). First candidate retained, superseded by the corrected mesh-LOD policy. Terrain heights and alpha weights unchanged; three food ground rays valid, refuge support retained, no new MeshColliders; programmatic three-food/physical-return/restart loop passed in 1,983 steps. Physical input/performance acceptance is pending, specifically touch after the recorded Input System errors. See skog-integration.md for exact preservation and runtime-test evidence.

## Verification — 2026-11-18

- Generated `Assets/EnvironmentPrototype/Generated/Woodland_19427/WoodlandTerrainPreview.unity`; save/reopen and return to clean FlightPrototype passed. Final Unity compilation: zero errors/warnings; compilation-failure flag false.
- Seed 19427 reproduces all 66,049 samples exactly. Seed 19428 changes 55,023 samples. Nonfinite parameters rejected. Heights finite: -0.44184..5.99687m; maximum adjacent-sample slope 23.08 degrees; original +/-30m footprint has zero mathematical height error.
- Direct TerrainCollider raycasts at all three food positions and refuge: ground Y=0.00012207m (0.12mm terrain encoding error), inside 2mm acceptance tolerance. These are terrain support checks, not a live FoodMission test. Refuge preview preserves a 0.4m-high platform; live refuge/mission remain unchanged in the source scene.
- All seven stored source GlobalObjectIds resolve to original transforms with identical positions/rotations. Four material shaders supported, two valid textured TerrainLayers with constant matte smoothness. Zero runtime scripts, zero missing scripts. Exactly two colliders: TerrainCollider and refuge-reference box; decorative mesh has none. Background: 4,096 vertices/6,144 triangles, all upward normals, zero sampled height mismatch at its 1,024 inner-edge vertices after matching Terrain encoding.
- Representative isolated overview, low-flight and outer-slope renders inspected. Initial additive captures included main-scene objects and were rejected; final visual review used the preview alone and restored FlightPrototype without saving source changes. Matte-material correction removed unintended diffuse-alpha gloss. Geometry is a review prototype: sparse temporary soil textures, visible terrain/backdrop material transition and unplanted boundaries remain to review/refine; geometric seam measurements do not prove all LOD/view-dependent gaps absent.
- SHA-256 comparison of all 752 pre-existing Assets/Packages/ProjectSettings files found zero changes. Main scene, gameplay, motor/input, HMD fix, Quest/Mobile render assets, XR settings, profiles and every existing .meta were preserved. New asset/folder metadata pairs verified. No APK, commit, push or index changes.

Manual pending: human terrain/clearings/horizon approval, detailed boundary/ceiling policy, future main-scene integration and complete mission/ground-contact/input regression. No Quest 2 or Android performance/comfort run, PC player run, or gameplay flight in the preview was performed. The preview has no flight controller. Local verification helpers/captures are ignored under `local-notes/woodland-terrain`; only the Editor tool and generated assets are production repository additions. AI contribution: procedural authoring code, seed recipe, generated simple textures/mesh and SDD documentation; no external vegetation or licensed third-party art added.

## Authorized final integration — 2026-11-18

- [x] T021 Audit main/candidate differences, preserve original main scene as a unique reversible backup and transfer the approved habitat without regeneration. Preserve main GUID, original gameplay hosts/references, candidate/source assets and existing local changes.
- [x] T022 Add opt-in shared circular containment to BirdMotor: radius 60m, 10m outward slowdown, world ceiling 18m with 4m taper, no forced rotation/camera/teleport; disable four obsolete hidden edge colliders and duplicate ground support.
- [x] T023 Organize editable Terrain, ProceduralVegetation, ManualDecorations, decorative background and retained gameplay/graybox geometry; refuse procedural rebuilding over the final Terrain. Verify compilation, references, terrain/LOD/input and programmatic mission/boundary checks. Details in final-integration.md.
- [ ] T024 Physical acceptance: Quest 2 comfort/containment/independent head tracking, Android touch, full mission/restart/reset/resume and sustained frame timing. Implementation does not mark historic final device acceptance tasks complete.
- [x] T025 Scene-only collision/graybox cleanup: classify remaining primitives; replace nine trees, six shrubs and three rock landmarks with linked Skog instances, hide obsolete stump/log with their colliders, enable 83 trunk capsules and 30 rock boxes, add 44 protected clearing plants. Preserve manual work and all source/settings assets. Focused references/ground/LOD/geometry/mission/input checks recorded in collision-cleanup.md; physical/oblique-contact acceptance remains T024.


## Local MVP checkpoint ? 2026-11-18

- [x] T026 Record user-confirmed Quest 2 functional MVP evidence and known body drift/rotation, automatic yaw-follow/alignment interaction and pending Android validation in final-integration.md. Preserve current behavior for the local milestone.
- [ ] T027 Separately diagnose/authorize and validate the smallest reversible VR yaw-follow/body-alignment correction; test physical turning, leaning, neutral return, recenter, tracking recovery, perspective switching and restart on Quest. No correction is included in this milestone.

T024 remains open: the reported functional headset run does not complete boundary/comfort/performance coverage or Android physical acceptance.


## Quest alignment stabilization - 2026-11-20

- [x] T028 Resume partial edits; implement calibration-independent HMD-to-view-anchor bird-local lateral correction, retain 0.18m/12s^-1, one smoothing integration with before-render target refresh and existing transform restoration. Disable only the main-scene automatic yaw-follow flag; preserve lean steering/stick priority and all other systems. Unity compilation and 543 isolated production-path regression assertions passed; details and repeatable snippet in final-integration.md.
- [ ] T029 Physical Quest regression of lean/turn/neutral return, independent looking/physical turning, X recenter, B switching, reset/restart and tracking recovery. Assess the no-yaw-follow tradeoff and rendering-phase jitter/comfort before presentation.

T027's implementation proposal is now realized by T028; its device-acceptance portion remains open as T029. T024 and Android physical validation remain open.


## Restore original heading-follow with corrected anchor pivot - 2026-11-20

- [x] T030 Restore main-scene automatic yaw-follow and correct XR Origin pivot to the neutral viewpoint anchor in both perspectives. Preserve calibration-independent lateral compensation, 0.18m limit, single smoothing integration, tracked local pose, lean steering/stick priority and explicit recenter. Speed-limit recovery after discontinuity/suspend. Compilation and 6,361 isolated assertions passed, including old-pivot negative control and 16 quarter-turns/960 steering ticks.
- [ ] T031 Physical Quest acceptance of restored heading-follow, 15cm lean/90deg/neutral sequence, repeated turns, joystick/lean priority, independent looking, B/X, reset/restart/tracking recovery, stereo jitter and comfort.

The no-yaw-follow experiment in T028 is superseded by T030. T029/T027 physical acceptance is consolidated in T031; prior device results do not accept this new viewpoint change.
