# Feature Specification: Week 9 — gameplay loop and immersive flight

**Created**: 2026-11-13 | **Status**: US1 mission loop and VR UI follow-up implemented; manual/device acceptance pending. US2 immediate viewpoint, calibrated lean and extended-arm glide implemented with focused automated verification; interactive/device acceptance pending. US3 T016–T018 and final atmosphere T025–T028 implemented with focused automated checks; manual visual and device performance acceptance pending.
**Branch**: existing `main`; no branch, commit or push requested.
**Input**: Professor feedback and Week 9 requirements supplied by the student. Week 9 is the requested milestone label, not a change to historical weekly dates.

## Scope and relationship to existing specifications

Extend only `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`: one blackbird, the same woodland, three existing food locations and existing refuge. Feature 003 remains the historical one-food baseline; this milestone replaces its 1/1/session-only limitation with shared mission progress and explicit restart. Feature 002 movement, input isolation, FoundationSmoke, XR settings and build profiles remain intact.

Feature 002 T020 remains the authoritative historical yaw/recovery issue; US2 below implements its Week 9 resolution and links evidence back there. T021 retains unrelated unperformed checks; do not duplicate or mark them passed. Existing feature 003 device checks remain historical evidence, not acceptance of this milestone.

## User Scenarios & Testing

### US1 — Complete and repeat the food mission (P1, required)

Start at the refuge at 0/3, explore, fly, land, collect three distinct portions on the ground, return and receive clear completion feedback. Restart without restarting the application.

Acceptance scenarios:
1. Each existing food location contributes once; progress is visible at 0/3, 1/3, 2/3 and 3/3. Ground/contact and 0.3 m collection gating from feature 003 remain; airborne proximity and repeat overlap do not count.
2. At 3/3 away from refuge, feedback requests a return; the mission is not yet complete. Grounded return within a configured refuge area completes exactly once. Returning with fewer portions does not complete.
3. Return to Nest is recovery only: it preserves food/progress and never completes the return objective by teleporting. After recovery inside the refuge area, the bird must leave the area and physically return grounded before completion is possible.
4. Separate Restart Mission is available using keyboard, Android touch and Quest controls; it restores all three portions, clears completion/progress to 0/3 and returns the bird to refuge. Two full cycles work without application or scene restart.
5. The mission starts automatically with `Mission 1 — Find Food` and `Collect 3 food portions and return to the refuge.`; no Start button/menu. States are explicitly Collecting, ReturnToRefuge and Completed; reaching the food target changes the objective to `Return to refuge`, and physical grounded return shows `Mission Complete!`.
6. Mission title/objective/completion text and required food count are configurable. The scene keeps three required portions; a valid target cannot exceed its distinct available portions. Detection, state and presentation stay separate; no generic framework, persistence, multiple missions or ScriptableObject infrastructure.
7. Full instructions appear briefly (6 seconds) at mission start/restart, then reduce to a compact objective/progress HUD outside the gameplay center. At 3/3 show Return to refuge; completion remains explicit. No permanent keyboard/Quest instructions. Non-XR uses a top-left HUD; VR uses a small world-space peripheral panel with bounded relocation when it leaves the viewing region, so free head motion and bird-yaw mismatch cannot leave it behind the viewer. A VR-only depth-independent text material prevents geometry from hiding mission text; the panel is not permanently rotation-locked to the HMD. Existing touch recovery/restart controls keep their bindings and have distinct labels/colors and compact readable sizing. Manual and device readability/comfort remain acceptance gates.

### US2 — Immersive seated Quest flight and viewpoint (P1, required)

Use deliberate two-controller wingbeats, extended arms to support gliding and lateral seated body lean estimated from HMD displacement relative to calibrated neutral. Normal head rotation alone never steers.

Acceptance scenarios:
1. Both-controller downstroke produces one bounded wingbeat; upward recovery rearms. One hand, jitter, upward motion and tracking discontinuities do not fire. Joystick steering and trigger propulsion remain active simultaneously with gestures and lean, without selectable control modes. Joystick beyond its configurable deadzone overrides lean; simultaneous trigger/gesture produces at most one propulsion request.
2. Calibration captures neutral tracking-space position and lateral reference. Configurable dead zone rejects neutral jitter; sensitivity controls bounded left/right steering. Looking left/right at a stationary head position produces no steering. Symmetric seated translation beyond the dead zone steers in the expected direction.
3. Holding both arms extended enables bounded glide support while airborne: lower descent than the same initial state without posture, no automatic wingbeat, ascent or unlimited energy gain. Releasing posture removes support; fallback retains ordinary existing gliding.
4. Intended immersive mode follows each bird-yaw change immediately at the XR reference/origin, preserving independent local HMD pose and translation. No 25°/s catch-up limit or artificial roll; comfort mode remains selectable.
5. First/third person, explicit recenter, Return to Nest and tracking/focus recovery preserve coherent calibration. Repeated turns beyond 360° and stop/wait trials do not accumulate an unintended yaw offset. Invalid tracking suspends gestures/lean; reacquisition does not create a stroke, steer jump or adopt the transient recovery error as a new desired heading.
6. Editor/simulator verification cannot establish comfort or physical acceptance. Real Quest 2 flight, calibration, fallback, recovery and comfort require student confirmation.

### US3 — Readable existing woodland (P2, required)

Acceptance scenarios:
1. Existing ground, clearing, trunks, foliage, food patches and refuge have distinct coherent woodland colors and working URP materials; route and objectives are recognizable in both view modes.
2. Modest detail reuses existing shrubs/geometry and leaves landing areas, food reachability and refuge clearance usable. No new habitat, duplicate scene, regeneration or forest package.
3. Reproduce trunk/base contact discrepancies and fix only confirmed collider mismatches; the bird cannot pass through tested visible trunk sections. Do not infer every reported tree passage has the same cause.
4. Compare scene rendering cost before/after on Quest at the same settings; record frame time and refresh rate. Unmeasured performance remains pending. Particles are omitted by default.

## Functional Requirements

- FR-001: One shared mission state independent of movement; one shared BirdMotor/FlightDynamics and one active command producer.
- FR-002: Preserve Android touch, keyboard testing, Quest joystick/trigger and motion controls; no device logic in mission rules or flight dynamics.
- FR-003: Preserve Unity GUIDs, scene references, XR configuration and build profiles. Use Editor tools for later scene/prefab changes.
- FR-004: Track implementation, Editor testing, Quest testing, Android testing and pending issues separately in tasks.md after each stage.
- FR-005: No APK build, commit, push, dependency update, unrelated refactor or new level in this scope.

## Key Entities

Mission: three distinct portions, collection progress, collecting/returning/complete state and explicit restart. Food portion: existing location, collected state and visual. VR calibration: neutral position/reference heading, validity and tuning. Viewpoint policy: immediate immersive follow or comfort fallback.

## Success Criteria

- SC-001: Two consecutive mission cycles show all four progress values, complete only at refuge and restart in the running application on shared gameplay logic.
- SC-002: Simulated rotation-only input produces zero lean steering; calibrated left/right translation and two-hand posture produce the required commands without false impulses during recovery.
- SC-003: Immediate mode applies bird-yaw changes in the same viewpoint update, including repeated full turns, without modifying tracked camera rotation or adding roll.
- SC-004: All three workstreams meet their acceptance scenarios; physical Quest comfort/recovery and Android touch acceptance remain open until actually confirmed.

## Assumptions and limits

Use automatic grounded physical arrival for completion and preserve Return to Nest as recovery, excluding reset teleports from completion. Restart is available before and after completion. Lean is a positional proxy, not measured torso tracking; physical head translation can resemble body lean. Featherfall is a conceptual inspiration from the supplied brief, with no external assets/code or claim of exact mechanic reproduction. Gesture thresholds and glide tuning are provisional until device trials.

## Arm-glide / VR UI usability clarification — 2026-11-13

T013–T015 now authorized: normalized optional Glide intention defaults to zero on keyboard/touch; stable two-hand extension requests descent support, never propulsion. Use configurable span/reach/height limits, separate enter/exit span and speed thresholds, settling time and tracking discontinuity rejection. Arm support only changes airborne descent gravity/terminal speed within existing speed limits; passive glide, takeoff and impulses remain unchanged when Glide=0. Trigger/wingbeats override support on that propulsion frame and cannot double thrust. No selectable input modes.

VR UI must increase angular text size, fit all intro lines through measured wrapping/height, and offer the full objective again after the six-second intro using a small controller-selectable Objective button. Show a small Restart Mission button only after Completed; require stable hover plus a fresh press, reusing XRI tracked UI raycasting and existing UI Press actions. Quest Y remains immediate. Hovering these UI controls consumes the trigger propulsion edge while pointer interaction is intended; deliberate controller wingbeats remain usable. Preserve non-XR layout and touch controls. No new UI architecture or mission logic.

## Final visual atmosphere increment — authorized 2026-11-13

Supersedes only the earlier omission of perimeter dressing, particles and sky changes for this newly authorized increment; completed T016–T018 history is unchanged. Preserve the 60x60m playable floor, all existing collision/gameplay hosts, food/refuge, flight/input/UI code and build/XR profiles.

Acceptance: background forest uses stable grouped visual-only hosts, varied silhouettes/spacing and shared meshes/opaque URP materials outside the playable footprint; preserve central routes and inspect representative first/third-person gameplay-height views, including airborne horizons. Add no gameplay obstacles or invisible barriers. Placeholder visuals must be replaceable incrementally without removing parent anchors or affecting gameplay.

Use one static daytime sky texture/material with subtle clouds and the existing directional light, conservatively tuned warmth/ambient/shadows; no extra realtime lights, volumetrics, weather or sky framework. Keep sky and sunlight editable in normal Lighting/Inspector settings. Add two localized built-in ParticleSystems for sparse leaves and clearing motes, bounded live counts, no collision/lights/trails or custom runtime scripts. Group effects for one-click disabling and document rates/counts/material cost. Do not obscure food/refuge/HUD in normal gameplay; manual visual/stereo acceptance remains pending.

Verify saved scene/references, supported/error-free materials, particle limits/modules, geometry inventory and protected assets. Compare representative offscreen gameplay-height renders where available; these do not establish interactive behavior, device frame rate or VR comfort. T015 and physical Quest/Android gates remain open. No new scene, terrain gameplay expansion, imported packages, builds, commits or pushes.

## Focused placeholder-tree refinement — authorized 2026-11-13

Refine BackgroundForest tree visuals only through existing mesh transforms: varied asymmetric elongated crowns, height/proportion/thickness variation and slight visual trunk lean. Reduce conspicuous inter-tree crown intersections while retaining tree/shrub counts and peripheral coverage. Keep stable hosts/hierarchy, all gameplay and collider-bearing trees unchanged. No new meshes/materials/shaders/runtime generation. Automated reference/inventory/overlap checks and sample renders do not replace manual visual/device acceptance.

Single-crown clarification (T030): the latest visual feedback supersedes T029's two-lobe background crowns. Each background tree now uses exactly one visible sphere/oval crown; second crown renderers are disabled without deleting objects. Only simple crown proportion variation is intended, with existing varied trunks/heights retained. Gameplay/collision trees remain excluded.

## Submission stabilization constraint — 2026-11-13

The user reports a physical Quest 2 trial where mission/most immersive controls generally work, with first-person body separation during seated HMD translation and visibly jagged edges. This is partial user-reported evidence; T015 and physical acceptance remain open. No further physical test is available before submission. Therefore final stabilization is read-only diagnosis/isolated checks and documentation only: do not alter origin/tracking/body-follow behavior, MSAA/render scale/foveation, gameplay, scene or inputs. Record actual configured settings versus unknown runtime measurements and preserve all existing local changes. No APK, staging, commit or push.

## Quest clarity follow-up — authorized 2026-11-18

This increment supersedes the previous graphics freeze only for Quest render scale 1.0 and MSAA 2x. Use the existing Quest quality level and a separate copy of the current Mobile URP asset; preserve Mobile/AndroidTouch rendering and all existing local edits. Keep the Forward renderer, XR settings, dynamic resolution, foveation, post-processing, scenes, gameplay and HMD alignment unchanged. Acceptance requires valid persisted quality/renderer references and isolated Android configuration, followed by measured Quest 2 clarity/frame timing/comfort checks. Device acceptance remains pending; no APK, commit or push.
