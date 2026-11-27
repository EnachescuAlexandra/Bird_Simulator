# Tasks: Dynamic Food Distribution

## Foundation

- [x] T001 Audit existing food mission, scene references and 006 status in `specs/006-gameplay-modes/tasks.md`.
- [x] T002 Define acceptance and design in `specs/007-dynamic-food-distribution/spec.md` and `specs/007-dynamic-food-distribution/plan.md`.
- [ ] T003 Inspect live scene, unsaved state, terrain, refuge, collision and boundary in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.

## US1: Discover food

- [x] T004 [US1] Implement eligible spawn points and deterministic selection with separation in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [x] T005 [US1] Integrate atomic distribution and safe fallback with existing mission in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [x] T006 [US1] Author and validate a dedicated editable spawn hierarchy in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.
- [ ] T007 [US1] Verify each selected point is accessible, unobstructed and inside bounds and complete a mission in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.

## US2: Restart and recovery

- [ ] T008 [US2] Verify restart changes a valid combination and resets food while recovery, pause and viewpoint changes preserve it in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [ ] T009 [US2] Verify free exploration and mode transitions do not leave stale mission state in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.

## US3: Author and test

- [ ] T010 [US3] Verify reproducible seeds, duplicate/invalid sites, separation and fallback in `tests/`.
- [x] T011 [US3] Document point authoring and habitat filter semantics in `specs/007-dynamic-food-distribution/quickstart.md`.

## Verification

- [ ] T012 Compile Unity and run focused regression checks in `specs/007-dynamic-food-distribution/tasks.md`.
- [ ] T013 Validate Quest and Android controls, readability, reachable food and mission completion on physical devices in `specs/007-dynamic-food-distribution/tasks.md`.

T003 precedes T004-T006. T007-T013 depend on implementation and Editor integration. T013 requires physical hardware.

## Historical implementation evidence

The following early entries record their original state and are superseded by the later reconciliation where explicitly stated.

- 006 reconciled; user reports menus integrated and visible. Unity 6000.3.25f1 and package versions verified. Scene reported dirty in Edit Mode with three existing food anchors; no scene objects or existing serialized references were modified.
- Partial T004: `FoodSpawnPoint.cs` provides a normal-woodland authoring marker and `FoodSpawnSelection.cs` selects unique, separated combinations reproducibly while avoiding the previous unordered combination if alternatives exist. It intentionally accepts only candidates already validated by its caller; scene ground, obstacles, boundary and accessibility are not yet validated. No hierarchy or mission wiring exists yet.
- Partial T010: standalone .NET tests passed for reproducible seed, uniqueness, exclusion, sole-combination fallback, insufficient candidates, duplicate IDs, separation, non-finite positions and coincident locations. These do not verify Unity physics, reachability, transitions or mission completion.
- Unity CLI recompile returned 0 errors and warnings for an earlier version; selector was tightened afterward to reject coincident points even with zero separation. Final Unity compilation remains unverified. Unity Pipeline then reported `EDITOR_NOT_READY` during reload.
- T004-T013 remain unchecked: integration, safe in-scene fallback, scene points and real regressions are not yet complete.

## Resumed implementation

- T004/T005 implemented in code: `FoodDistribution` checks eligible points against the serialized boundary, terrain surface and slope, capsule clearance and separation, then applies three complete positions only after selection succeeds. Its fallback rechecks all three original positions and refuses a new mission if they are unsafe. Route connectivity is not proven by local checks. Bounds are copied at installation and must be updated if motor limits change.
- `FoodCollectible` moves its visual and proximity target, not its GameObject or `CollectionFeedback` child. Mission start/restart requests distribution; recovery, pause, viewpoint changes and free/menu resets do not. Failure preserves previous session state. These claims describe code paths, not Play Mode results.
- T006 remains open: `BirdLife > Feature 007 > Install Feeding Points` can create and wire 20 candidate points, but was not run; the scene was already dirty and the Editor was reloading after compilation. The installer does not save the scene, requires one terrain, and aborts on insufficient validated points.
- Current runtime and installer compiled in Unity with 0 errors/warnings before a subsequent small null-array fallback correction. Final runtime source compiled separately against installed Unity assemblies via .NET 10 with 0 errors, suppressing expected Unity serialized-field CS0649 warnings; final Unity compilation is pending because Pipeline was unavailable. All nine standalone selector tests passed.
- T007-T010 and T012-T013 remain open: no current Play Mode, physics, route, mission completion, transition, Quest or Android tests have been completed.

## Earthworm presentation

- Original Blender earthworm contribution: `Assets/Gameplay/Food/Models/earthworm_animated.fbx`; user supplied the model in the project. The FBX contains a skinned mesh, three URP materials and a four-second `Scene` animation clip. The student created its model and animation in Blender.
- `FoodPresentation` is separate from collection/distribution. It uses the existing visual root so model and runtime indicators follow placement and collection/reset; marker color, size, height and viewing distance are Inspector settings. In-range color feedback uses the existing interaction radius.
- Verify installation and animation in Unity, all three portions after randomization, collection/restart, proximity feedback, Quest stereo visibility and Android performance. Keep these checks open until actually executed.

### Earthworm implementation evidence

- The imported FBX was inspected in Unity: `Scene` is a four-second clip and the FBX includes a skinned mesh and three URP materials. Unity recompile succeeded with zero errors and warnings after correcting clip playback code.
- `FoodPresentation.cs`, read-only collection properties and `FoodPresentationInstaller.cs` are implemented. The installer attaches a model and renderable marker/ground indicator to each existing food visual root; it leaves the roots, their serialized references and HUD hierarchy in place. The existing placeholders are disabled, not deleted.
- Installation was attempted but Unity Pipeline returned `EDITOR_NOT_READY` during script reload; subsequent status returned `STATUS_PIPELINE_LOAD_PENDING`. No scene changes were made by the attempted install. Final appearance, animated motion, all-three placement and collection/restart are not verified.
- The original Blender FBX, `Assets/Gameplay/Food/Models/earthworm_animated.fbx`, was modelled and animated by the student.

## Final availability and presentation refinement

- [x] T014 Implement separately configurable normal availability (5-7), mission target (3), unique selection and safe fallback in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [x] T015 Update `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity` through Unity Pipeline: seven referenced portions, 20 points, removal of `FeedingPatch` and `Floating Food Marker`, configurable beige terrain-aligned ground indicators. Existing HUD hierarchy retained.
- [ ] T016 Verify in Play Mode counts, mission completion, restart, recovery, free mode, rendered indicators and animations in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.
- [ ] T017 Validate Quest and Android visual readability, performance, collection and comfort in `specs/007-dynamic-food-distribution/tasks.md`.

Evidence: Unity compilation passed with zero errors and warnings; independent selector checks passed for 5, 6 and 7 points, uniqueness, exclusion and deterministic seeds. Live Editor inspection found 7 foods and presentations, 7 references each in mission/distribution/session, target 3, 20 points, 0 Floating Food Marker and 0 FeedingPatch objects; the scene was saved. Editor accepted entering Play Mode but Pipeline did not reconnect afterward (`EDITOR_NOT_READY`, then `STATUS_PIPELINE_LOAD_PENDING`), so no Play Mode or physical-device acceptance is claimed. Drought 3 available/3 required is documentation only.

## Preliminary blackbird and ambience - current milestone

- The user reports Feature 006/007, randomized food and animated earthworm working in manual Editor testing; this is user-reported evidence, not a fresh automated acceptance run.
- The student's original static Blender blackbird `Assets/Bird/Models/blackbird_static_v1_CLEAN.fbx` is a prefab instance under the existing `MockBlackbird/Visual`. The six original placeholder roots remain inactive and reversible. Motor, collider, camera anchors and Quest visual compensation remain unchanged. The current presentation component hides the enclosing torso/head/eye and shoulder pieces during tracked first-person Quest view and positions a reduced beak; third person restores the full model. This latest implementation has not been visually accepted in Play Mode. The model has 44 mesh renderers; device performance, first/third-person appearance and clipping require physical validation.
- `Assets/Audio/Runtime/IntermittentWildlifeAudio.cs` coordinates three non-overlapping spatial sources. The supplied WAV is in `Assets/Bird/Audio/811988__richwise__blackbird-isolated.wav`; importer settings use mono Vorbis, compressed in memory and optimized sample rate. Pause suspends an active source, including application pause; interval timing uses game time. Settings are exposed in Inspector.
- The original [Freesound source](https://freesound.org/people/richwise/sounds/811988/) identifies richwise's Blackbird (isolated) as CC0, checked 2026-11-27; see `docs/third-party-assets.md`.
- Unity compile and scene reference inspection were completed. Real headset/Android visibility, source localization, acoustic balance, pause behavior, draw calls, frame timing, thermal behavior and sustained runtime remain open.

Validation note: Unity compile returned 0 errors/warnings; scene inspection found 7 food portions, 20 spawn points, an active FBX instance with 44 renderers, six inactive original placeholder roots, no model colliders, and three audio sources. The nine original and ten expanded selector assertions passed. Play Mode could not be started because Unity Pipeline reported `EDITOR_NOT_READY` during script reload; no audio, camera, Quest, Android or mission behavior is claimed as tested.

## Week 9 checkpoint reconciliation

Earlier entries in this ledger are historical snapshots: the 20-point hierarchy and
earthworm presentation were subsequently installed and saved, and the student reports
that the current application, dynamic placement and earthworm animation work in manual
Editor testing. The report does not establish exhaustive checks of every location, restart,
mission completion, recovery or device case; T007–T010 and T012–T013 and T016–T017
remain open where their complete acceptance criteria have not been evidenced. T006 is
complete for the authored hierarchy and recorded integration; physical reachability remains
a separate T007/T013 check.

The latest reversible bird adjustment scales both shoulder-coverts and the tail-base
scene instances to 75%; the FBX remains unchanged. A configurable first-person model
offset and beak presentation were added without intentional changes to motor, camera or
tracking. A compile command reported no errors; Pipeline reloaded before the new visual
presentation could be checked in Play Mode. Student visual feedback and Quest/Android
validation are pending. Earlier references above to a floating marker, failed installation,
or hiding the beak describe superseded stages rather than the current scene.

Checkpoint selector regression: `dotnet run --project tests/FoodSpawnSelection/FoodSpawnSelection.csproj --no-restore` passed 19 checks on the existing selector, including counts 5–7, unique selections, seed reproducibility, previous-set exclusion and invalid inputs. This is not a Unity physics, route, mission or device test.
