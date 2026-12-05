# Tasks: Dynamic Food Distribution

## Foundation

- [x] T001 Audit existing food mission, scene references and 006 status in `specs/006-gameplay-modes/tasks.md`.
- [x] T002 Define acceptance and design in `specs/007-dynamic-food-distribution/spec.md` and `specs/007-dynamic-food-distribution/plan.md`.
- [x] T003 Inspect live scene, unsaved state, terrain, refuge, collision and boundary in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.

## US1: Discover food

- [x] T004 [US1] Implement eligible spawn points and deterministic selection with separation in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [x] T005 [US1] Integrate atomic distribution and safe fallback with existing mission in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [x] T006 [US1] Author and validate a dedicated editable spawn hierarchy in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.
- [x] T007 [US1] Verify each selected point is accessible, unobstructed and inside bounds and complete a mission in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.
  - [x] Mission completed and encountered food locations were accessible on Android and Quest.
  - [x] Verify accessibility, obstacle clearance and boundary for all candidate locations and selections in Editor (2026-12-04); physical-device confirmation remains under T013.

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


## Food accessibility correction and validation - 2026-12-04

The student's manual Survival test reported unreachable food. All 20 original points passed the old local terrain/bounds/clearance test: slope 0-15.25 degrees, ground height consistent with authoring, no solid collider overlapping the feeding capsule at the exact centre, collection radius unchanged at 0.3 m. This did not prove approach reachability. Seven sites were in the motor's 50-60 m soft-boundary annulus (hard radius 60 m, soft width 10 m). Boundary softening also applies to walking and makes outward approach near radius 59 m extremely slow. No boundary expansion, terrain, collider, camera, recovery or input change was needed.

At the original positions, actual BirdMotor/CharacterController approaches with minimum modifiers (0.5/0.5/0.5) failed to collect 01, 03, 04 and 20 within 30 simulated seconds in both tested approaches. 05 and 11 were collectable but slower (walking 5.80/6.22 s; takeoff-glide-walk 7.02/7.52 s). 02 was collectable (2.98/3.46 s) and moved preventively with the other outer sites. The other thirteen sites were retained.

### Saved candidate corrections

All names, transforms/GUID references, 20-point count, seven-portion pool, 5-7 availability, 3-portion mission target and 3 m distribution separation remain. Relocations require at least 3.5 m from other markers and validate an approach ring. They were performed and saved through Pipeline in the existing scene.

| Point | Original position (x, y, z) | Saved position (x, y, z) | Cause / action |
|---|---|---|---|
| 01 | (-20.000, 3.577, -56.000) | (-15.808, 0.837, -44.762) | Outward approach failed at 30 s; moved inward |
| 02 | (16.000, 0.529, -50.000) | (14.324, 0.104, -45.264) | Mild soft-boundary effect; moved preventively |
| 03 | (40.000, 2.128, -44.000) | (31.616, 0.111, -35.277) | Outward approach failed at 30 s; moved inward |
| 04 | (-50.000, 1.633, -32.000) | (-40.087, 0.241, -25.336) | Outward approach failed at 30 s; moved inward |
| 05 | (46.000, 1.741, -32.000) | (37.583, 0.236, -28.840) | Slow soft-boundary approach; moved inward |
| 11 | (-56.000, 2.335, 4.000) | (-47.381, 0.575, 3.349) | Slow soft-boundary approach; moved inward |
| 20 | (28.000, 1.768, 52.000) | (23.283, 0.502, 41.382) | Outward approach failed at 30 s; moved inward |

`FoodDistribution.boundaryApproachInset=11.5 m` now keeps initial selection, historical fallback validation and Survival respawn away from the soft annulus, using the same existing terrain/slope/capsule/separation checks. Valid feeding radius is conservatively limited to 48.5 m minus capsule radius, while the actual flight boundary remains 60 m. This authoring safeguard must be reviewed together with the motor's soft width if boundary settings change. It never relocates unconsumed gameplay portions.

### Every candidate: final checks

| Point | Final radius (m) | Slope (degrees) | Walk collection (s) | Takeoff/glide/walk collection (s) | Ground route from refuge vicinity |
|---|---|---|---|---|---|
| 01 | 47.47 | 6.78 | 2.82 | 3.30 | Collected |
| 02 | 47.48 | 2.53 | 2.78 | 3.18 | Collected |
| 03 | 47.37 | 3.14 | 2.78 | 3.20 | Collected |
| 04 | 47.42 | 2.37 | 2.80 | 3.20 | Collected |
| 05 | 47.37 | 4.47 | 2.80 | 3.24 | Collected |
| 06 | 47.71 | 4.90 | 2.80 | 3.24 | Collected |
| 07 | 29.73 | 0.00 | 2.78 | 3.16 | Collected |
| 08 | 14.14 | 0.00 | 2.78 | 3.16 | Collected |
| 09 | 21.54 | 0.00 | 2.80 | 3.18 | Collected |
| 10 | 38.05 | 3.53 | 2.82 | 3.26 | Collected |
| 11 | 47.50 | 6.32 | 2.82 | 3.28 | Collected |
| 12 | 40.20 | 5.21 | 2.84 | 3.36 | Collected |
| 13 | 24.17 | 0.00 | 2.82 | 3.20 | Collected |
| 14 | 16.12 | 0.00 | 2.84 | 3.22 | Collected |
| 15 | 26.08 | 0.00 | 2.84 | 3.22 | Collected |
| 16 | 31.30 | 0.00 | 2.84 | 3.22 | Collected |
| 17 | 36.77 | 1.49 | 2.84 | 3.20 | Collected |
| 18 | 42.38 | 2.51 | 2.84 | 3.24 | Collected |
| 19 | 46.04 | 2.40 | 2.84 | 3.28 | Collected |
| 20 | 47.48 | 3.22 | 2.84 | 3.28 | Collected |

40/40 local approaches collected actual food using real CharacterController movement, grounded contact and the real collectible routine. Test setup places the bird 2 m inward for walking or 3 m inward for takeoff/glide/walk, then uses movement until collection; collection is not forced by an event or teleport into the food. All 20 controlled ground routes starting near the refuge at (0, 0, -15) also collected food. The test-only grid had 7,309 valid nodes, all connected; connectivity alone is geometric evidence, while the subsequent controlled walks supply movement evidence. Prescribed headings and reset test setups are not a human navigation/usability trial, and these are simulated movement seconds, not 20 real-time playthroughs. No runtime navigation system was added.

Point 10 has a nearby `Rock_03_0509` blocking 3/16 sampled side approaches; its inward approach and tested refuge route are valid, so the point and rock were retained. Two outer approach-ring samples at 06 cross the new conservative feeding inset (without a collider obstruction); actual tested approaches remain valid. No other inaccessible location was reproduced on the tested routes. This does not certify every possible path or landing direction.

Evidence: [geometry before](../../tests/Feature008/accessibility-before.json), [geometry after](../../tests/Feature008/accessibility-after.json), [old approaches](../../tests/Feature008/approach-before.json), [new approaches](../../tests/Feature008/approach-after.json), [controlled ground routes](../../tests/Feature008/ground-routes.json), [side obstacles](../../tests/Feature008/approach-obstacles.json).

The original Foraging Mission regression passed after relocation, including 5-7 food availability, three collections, rejecting recovery teleport as completion, and physical landing at the refuge. Respawn tests confirmed safety/separation, retry when no point is eligible, and preservation of untouched food. Physical Android/Quest accessibility and comfort remain pending under T013/T017.
