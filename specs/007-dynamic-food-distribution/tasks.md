# Tasks: Dynamic Food Distribution

## Foundation

- [x] T001 Audit existing food mission, scene references and 006 status in `specs/006-gameplay-modes/tasks.md`.
- [x] T002 Define acceptance and design in `specs/007-dynamic-food-distribution/spec.md` and `specs/007-dynamic-food-distribution/plan.md`.
- [x] T003 Inspect live scene, unsaved state, terrain, refuge, collision and boundary in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.

## US1: Discover food

- [x] T004 [US1] Implement eligible spawn points and deterministic selection with separation in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [x] T005 [US1] Integrate atomic distribution and safe fallback with existing mission in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [x] T006 [US1] Author and validate a dedicated editable spawn hierarchy in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.
- [ ] T007 [US1] Verify each selected point is accessible, unobstructed and inside bounds and complete a mission in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.
  - [x] Mission completed and encountered food locations were accessible on Android and Quest.
  - [ ] Verify accessibility, obstacle clearance and boundary for all candidate locations and selections.

## US2: Restart and recovery

- [x] T008 [US2] Verify restart changes a valid combination and resets food while recovery, pause and viewpoint changes preserve it in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [x] T009 [US2] Verify free exploration and mode transitions do not leave stale mission state in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.

## US3: Author and test

- [ ] T010 [US3] Verify reproducible seeds, duplicate/invalid sites, separation and fallback in `tests/`.
  - [x] Nineteen independent selector checks cover seeds, duplicates, invalid points, separation, sole-combination fallback and 5–7 selections.
  - [ ] Validate the full scene distribution fallback, including invalid historical anchors and insufficient safe locations.
- [x] T011 [US3] Document point authoring and habitat filter semantics in `specs/007-dynamic-food-distribution/quickstart.md`.

## Verification

- [x] T012 Compile Unity and run focused regression checks in `specs/007-dynamic-food-distribution/tasks.md`.
- [ ] T013 Validate Quest and Android controls, readability, reachable food and mission completion on physical devices in `specs/007-dynamic-food-distribution/tasks.md`.
  - [x] Both devices: food collection, mission completion, encountered food accessibility and controls manually verified.
  - [ ] Complete readability and positioning acceptance after the Android and Quest menu fixes; all candidate locations remain to be checked.


## Final availability and presentation refinement

- [x] T014 Implement separately configurable normal availability (5-7), mission target (3), unique selection and safe fallback in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [x] T015 Update `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity` through Unity Pipeline: seven referenced portions, 20 points, removal of `FeedingPatch` and `Floating Food Marker`, configurable beige terrain-aligned ground indicators. Existing HUD hierarchy retained.
- [x] T016 Verify in Play Mode counts, mission completion, restart, recovery, free mode, rendered indicators and animations in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.
- [ ] T017 Validate Quest and Android visual readability, performance, collection and comfort in `specs/007-dynamic-food-distribution/tasks.md`.
  - [x] Food indicators and animated earthworms were visible; food collection worked on both devices.
  - [ ] Remaining menu positioning/readability, measured performance, sustained thermals and formal comfort remain open.

## Current evidence and remaining work

On 2026-11-29 manual Android and Meta Quest 2 tests confirmed 5–7 available portions, collection of three and refuge completion, changed distributions and reset progress after restart, preserved distribution on pause, viewpoint switch and recovery, and no stale mission state in Free Exploration. Encountered food locations were accessible; this does not establish accessibility of all 20. Earthworms were visible and animated, indicators visible, and collection worked on both devices.

The saved scene contains 20 editable points and seven food/presentation references. Unity compilation and scene/reference inspection passed; 19 independent selector checks covered seeds, invalid/duplicate points, separation and count selection. Selector tests do not verify the Unity physics fallback or route reachability. Bounds are copied into the distribution component and need review if flight limits change.

Earlier installer and Pipeline failures were superseded by saved scene integration. Pipeline reloaded during Codex visual acceptance; this does not invalidate the later manual device results. The original earthworm model and animation were created in Blender. The original preliminary blackbird FBX is separate from the physics root; the old primitive remains inactive. Reversible shoulder/tail instance scaling and first-person beak positioning were attempted, but geometry, visual alignment, first-person presentation, rig and final animation remain unfinished. Read-only comparison found no changes to the motor, tracked camera, HMD compensation, lean steering, yaw-follow or recentering code from this visual integration.

The recording `Assets/Bird/Audio/811988__richwise__blackbird-isolated.wav` is documented as CC0 in [third-party assets](../../docs/third-party-assets.md). Audio balance, device performance and comfort require separate evaluation. Drought behavior is not implemented.
