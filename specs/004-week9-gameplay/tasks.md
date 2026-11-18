# Week 9 — ordered tasks and evidence

**Status 2026-11-13:** T003–T005 user-confirmed in Unity Editor (three portions, 3/3 and Return to Nest persistence). T006–T007 implemented; T008 manual acceptance remains pending. T023 HUD fix, T009/T010 yaw, T012 lean, T013/T014 arm-glide and T024 VR UI implemented with focused automated checks. T016–T018 woodland and T025–T028 final atmosphere implementation/automated checks are complete. Full T011/T015 interactive acceptance, manual woodland readability, physical Quest performance/comfort and remaining Android checks are pending.
Paths starting `Assets/` are under `BirdLifeSimulator/`. Each implementation task requires an evidence row update immediately after its stage. Checked means the stated work was performed, never implicit physical acceptance.

## Setup and foundations

- [x] T001 Inspect AGENTS.md, .specify/memory/constitution.md, Unity version/manifest/lock, specs/002-flight-system and specs/003-food-collection, relevant flight/collection code and serialized Assets/Scenes/FlightPrototype.unity references; preserve existing worktree edits.
- [x] T002 Prepare specs/004-week9-gameplay/spec.md, plan.md, research.md, data-model.md, contracts/interaction.md, quickstart.md and tasks.md; select milestone through .specify/feature.json without changing branch or historical task status.

## Stage 1 — US1: initial implementation, three portions and progress

Goal: expand collection only. Acceptance: ground-only, three distinct counts, no repeat count, Return to Nest preserves progress. No completion/restart or VR mutation in this stage.

- [x] T003 [US1] Extend Assets/Gameplay/Runtime/FoodCollectible.cs with once-only notification/reset and optional mission-owned feedback, preserving ground/radius checks and script GUID.
- [x] T004 [US1] Add Assets/Gameplay/Runtime/FoodMission.cs (exactly three distinct portions; count in [0,3]) and Assets/Gameplay/Runtime/MissionFeedback.cs for shared 0/3–3/3 presentation, outside flight core.
- [x] T005 [US1] Wire existing FoodLocation_01–03 and feedback in Assets/Scenes/FlightPrototype.unity through Editor tools; verify compile, references, ground/airborne/duplicate collection and Return to Nest persistence; record evidence here before stage 2.

## Stage 2 — US1: refuge completion and independent restart

- [x] T006 [US1] Extend Assets/Gameplay/Runtime/FoodMission.cs and MissionFeedback.cs with automatic mission start, configurable title/objective/completion text and required food count, Collecting→ReturnToRefuge→Completed, positive finite refuge radius and grounded physical return only after the target. Reject recovery teleports and require exit/re-entry after reset inside refuge; implement idempotent restart from any state. Preserve detection/state/presentation separation without changing BirdMotor or VRViewpoint.
- [x] T007 [US1] Expose separate release-to-arm restart through Assets/Flight/Input/Flight.inputactions (Keyboard N, Quest left secondary/Y, Touch Gamepad/buttonWest), existing keyboard/touch/Quest adapter UnityEvents and a labeled touch button in Assets/Scenes/FlightPrototype.unity; keep FlightCommand.Reset as recovery only and call existing BirdMotor.ResetToRefuge from FoodMission without adding mission logic to motor.
- [ ] T008 [US1] Verify automatic start/objective, configurable target, premature/airborne/teleported return rejection, physical completion once, distinct restart/Return to Nest, held-input safety and two mission cycles; compile and check Assets/Scenes/FlightPrototype.unity references. Record executed automated checks here; manual Editor/simulator and physical devices remain pending until confirmed.

## Stage 3 — US2: immediate viewpoint and yaw/recovery

### Authorized UI-only follow-up before further flight work

- [x] T022 [US1] Refine Assets/Gameplay/Runtime/MissionFeedback.cs and existing UI in Assets/Scenes/FlightPrototype.unity: 6-second start/restart introduction, compact objective/progress outside gameplay center, Return to refuge at target, clear completion, no permanent control instructions, peripheral bird-reference VR panel and distinct compact Return to Nest/Restart Mission touch buttons. Preserve FoodMission/input logic and scene references; compile/reference-check and record manual/device checks as pending.

- [x] T023 [US1] Investigate/fix Quest HUD placement and occlusion in MissionFeedback and FlightPrototype: camera/hierarchy/layers/clipping, both perspectives, repeated turns, free head motion, recenter/recovery; preserve six-second intro, compact presentation and non-XR/touch UI. Use a bounded viewing region and VR-only depth-independent text only for confirmed rendering risks; record automated evidence separately from pending physical tests.

- [x] T009 [US2] Reproduce lag versus persistent offset with targeted yaw/reference observations in Assets/Flight/Input/Adapters/VRViewpoint.cs; link findings to specs/002-flight-system/tasks.md T020, without claiming physical cause from code alone.
- [x] T010 [US2] Implement configurable immediate/gradual/off policy in Assets/Flight/Input/Adapters/VRViewpoint.cs; preserve deliberate calibration across recovery, remove accidental error rebasing, rotate XR Origin/reference only and set intended immersive policy in existing Assets/Scenes/FlightPrototype.unity.
- [ ] T011 [US2] Verify compile, first/third-person, head independence, no roll, repeated >360° turns, stop/wait, recenter, Return to Nest and focus/tracking recovery per specs/004-week9-gameplay/quickstart.md; append evidence to feature-002 T020 and this tasks.md, retaining physical gate.

## Stage 4 — US2: wingbeats, seated lean and glide posture

- [x] T012 [US2] Add Assets/Flight/Input/Adapters/QuestFlightPosture.cs for explicit seated neutral calibration, positional lateral lean, deadzone/sensitivity and bounded intent with tracking/focus/recenter invalidation. Integrate lean into QuestFlightInput with joystick deadzone precedence and concurrent gestures/trigger; reuse held X recenter calibration without conflicting bindings. Extended-arm detection is deferred to T014; no shared motor/dynamics changes in this lean increment.
- [x] T013 [US2] Extend Assets/Flight/Runtime/Core/FlightCommand.cs, BirdMotor.cs and FlightDynamics.cs minimally for default-neutral glide support while airborne, preserving command merging, speed bounds, ordinary fallback gliding and the sole motor.
- [x] T014 [US2] Integrate posture in Assets/Flight/Input/Adapters/QuestFlightInput.cs and existing scene/actions; retain MotionWingbeatInput.cs rearm/rejection lifecycle, joystick precedence and simultaneous complete joystick/trigger support without selectable control modes; implement configurable two-hand extended-arm thresholds/hysteresis here. Wire calibration separately from mission restart.
- [ ] T015 [US2] Compile and verify rotation-only zero steer, left/right displacement, dead zone/sensitivity, posture descent comparison, single-hand/jitter/upward rejection, rearming, no false input on tracking/recenter/focus/mode changes and fallback in specs/004-week9-gameplay/quickstart.md; record actual Editor evidence here.

## Stage 5 — US3: existing woodland readability and collisions

- [x] T016 [US3] Update existing Assets/Flight/Materials/Graybox*.mat assignments/colors in Assets/Scenes/FlightPrototype.unity for distinct ground, clearing, trees, food/refuge; preserve GUIDs and use URP without new packages.
- [x] T017 [US3] Reproduce actual bird contacts at trunk centers/bases and fix only confirmed mismatches in Assets/Scenes/FlightPrototype.unity; preserve unrelated collision and landing geometry; record before/after cases here.
- [x] T018 [US3] Reuse existing shrub/simple geometry for modest detail in Assets/Scenes/FlightPrototype.unity; verify compile/reference integrity, route/food/refuge clearance and visual readability; keep particles omitted and device cost pending until measured.

## Final stage — physical gates and evidence

- [ ] T019 Record student-confirmed physical Quest results for US1–US3 in specs/004-week9-gameplay/tasks.md and docs/foundation-validation.md: seated calibration/lean, real wingbeats/glide/fallback, immediate yaw, >360°/recenter/recovery, both perspectives, complete loop/restart, UI and comfort; include matched performance observations. Do not close T020 or comfort without confirmation.
- [ ] T020 Record physical Android mission/restart, simultaneous touch/release/interruption and UI checks in specs/004-week9-gameplay/tasks.md and docs/foundation-validation.md; no APK builds or inferred acceptance from prior launches.
- [ ] T021 Update README.md, docs/manual-setup.md and docs/ai-usage.md after implementation with actual controls/results/AI contribution and unresolved issues; verify protected XR/profile/FoundationSmoke and .meta references preserved. No commits/push.

## Dependencies and execution strategy

T001→T002→T003–T005 (initial increment)→T006–T008→T009–T011→T012–T015→T016–T018→T019–T021.
US1: 9 implementation/verification tasks including T022–T024; US2: 7; US3: 3; setup: 2; final: 3. Total 31, including final atmosphere T025–T028, placeholder refinements T029/T030 and submission pass T031.
US1 provides the first demonstrable loop; US2 and US3 remain required for Week 9, not stretch scope. Standalone viewpoint testing does not need mission completion. Material review can be prepared independently of mission code, but no parallel scene writes; current execution is sequential. No [P] task is scheduled.

## Stage evidence ledger

### UI follow-up T022 — 2026-11-13

Student reports the stage-2 loop appears functional in Unity Editor, with specific UI readability issues. This is not recorded as full T008 or physical acceptance.

Implemented only MissionFeedback presentation and existing FlightPrototype UI. Introduction shows title/full objective/progress for 6 unscaled seconds on initial enable and restart, or ends earlier when collection begins. Afterwards `Find food 0/3` is a single-line indicator; target changes it to `Return to refuge 3/3`; completion shows `Mission Complete!`. Recovery-specific exit/re-entry text remains only while relevant. Permanent keyboard/Quest/restart hints were removed.

Same existing CollectionFeedback canvas/Message references: non-XR uses screen-space overlay at top-left (24 px margins in a 1280×720 reference layout with CanvasScaler); VR uses a 460×180 world-space rect at scale 0.0012 and offset (-0.55, 0.38, 1.6) from the existing ObservationPoint. The approximately 0.55×0.22 m VR panel follows bird reference translation/yaw, not local HMD rotation/position, allowing the user to look away. No camera, origin, tracking or FoodMission rules were changed. `cameraOffset` migrated to `vrHudOffset` with FormerlySerializedAs; mission/text/canvas and other scene references preserved.

Existing Reset and RestartMission OnScreenButton objects remain in the existing mode-owned touch canvas with their original paths. Both are now 180×56, spaced 70 reference pixels vertically, with 20-point labels. Recovery is blue/slate, labeled `Return to Nest`; restart is amber/brown, labeled `Restart Mission`. Wingbeat and movement controls were not changed. Colors supplement the explicit labels; no extra event system/UI framework/new scene.

Verification performed: Unity compilation passed (zero reported errors/warnings), 19 focused Edit Mode assertions passed for original references, timer-expiry formatting path, restart introduction, target/completion text, non-XR/VR layout and touch binding/label/size preservation. The timer was tested through the expiry path, not a timed Play session. Scene saved/reopened clean with no compilation failure. SHA-256 checks of 9 protected files showed no change: FoodMission, FoodCollectible, input asset/adapters, BirdMotor, VRViewpoint and MissionFeedback metadata. Pipeline required the student's restart after domain reload. Temporary checks stay outside Assets under ignored local-notes/week9-ui. No builds/commits/push.

Pending manual checks (T008 remains open):

- Editor: initial full objective disappears after ~6 seconds; HUD stays top-left and compact at multiple aspect ratios; collection progress, Return to refuge, recovery guidance, completion and restart text update correctly. No control legend remains.
- Mouse/touch preview: Return to Nest and Restart Mission are visibly distinct, readable and independently clickable; movement and wingbeat still work, including multi-touch/release and the existing mode switching behavior.
- XR Device Simulator: first/third person, bird turns, recenter, looking up/down/sideways and mode changes preserve a small peripheral panel without a central obstruction. Look away: the panel must stay tied to the bird reference, not chase the HMD. Existing Quest Y/A/B/X, trigger and joystick controls remain functional.
- Physical Quest/Android: assess VR readability/comfort, field-of-view placement, world-space depth occlusion and touch target size on real hardware. Neither Play Mode nor device validation was performed in this increment. T022 implementation is complete; these acceptance checks remain pending.

| Stage | Implemented | Editor-tested | Quest-tested | Android-tested | Pending |
| --- | --- | --- | --- | --- | --- |
| SDD | Documents prepared | Not applicable | Not performed | Not performed | Human review; implementation |
| 1 Progress | Yes, T003–T005 | Earlier automated checks passed; user confirms all three collections, 3/3 and recovery persistence | No | No | Remaining airborne/UI/input regression and devices |
| 2 Loop/restart | Yes, T006–T007 | Compile + 23 isolated assertions + 19 reference checks passed | No | No | T008 manual Editor/simulator acceptance, held-input and devices |
| 3 View/yaw | T009/T010 yes | 27 isolated origin assertions + compile passed | No new physical result | Not applicable | T011 manual tracking/recenter/viewpoints and T019 comfort |
| 4 Posture | T012–T014 implemented | 61 dynamics, 21 posture, 15 lean regression and 5 controller tracking checks passed | No | Default-neutral shared glide; touch adapter unchanged, device regression pending | T015 interactive input/device acceptance |
| VR UI | T024 implemented | 24 offscreen preview assertions and 12 saved-scene reference assertions passed; compilation healthy | No | Non-XR layout assertions passed; physical touch pending | Interactive simulator/controller selection and stereo readability |
| 5 Woodland | T016–T018 implemented | Material/reference/clearance and nine trunk before/after contact checks passed; manual visual inspection pending | No | No | Manual both-perspective readability/contact; T019/T020 device performance and regressions |

Planning evidence: local read-only inspection only; no new compilation, Play Mode, simulator, runtime, device, performance or comfort result. Existing local scene/profile/settings and untracked assets were not authored by this milestone.

SDD verification: setup-plan.ps1 and setup-tasks.ps1 resolved the new feature and all design artifacts successfully (process-local PowerShell execution-policy bypass; no machine policy change). All 21 task lines have valid IDs/checklist format and no duplicate IDs; scoped diff whitespace check passed. No extensions.yml hooks exist. Git branch remains main; setup-plan reports the feature identifier as BRANCH when resolving feature.json. The local .specify/feature.json selector is Git-ignored, as already configured. AI planning disclosure updated in docs/ai-usage.md.

## Stage 2 implementation and T008 verification — 2026-11-13

**User-confirmed stage 1:** all three portions can be collected in Unity Editor, progress reaches 3/3, and Return to Nest preserves progress. This confirmation does not imply airborne rejection, XR Device Simulator or physical-device acceptance.

**SDD clarification:** the latest brief overrides the earlier allowance for recovery teleport to satisfy arrival. Automatic beginning, configurable objective/target and physical return only are now explicit in spec/plan/tasks and the supporting data model/contract/validation guide. No generic mission framework, multiple missions, persistence or ScriptableObjects were introduced.

**T006 implemented:** FoodMission starts automatically in Collecting, enters ReturnToRefuge at its configured food target and enters Completed only for a grounded, non-flying bird inside the refuge radius after a valid physical approach. A displacement inconsistent with BirdMotor.ActualDisplacement cancels approach eligibility; recovery inside refuge shows an exit/re-entry instruction and cannot complete by grounding/waiting. Return to Nest preserves progress. RestartMission restores every portion through the existing portion reset API, clears count/state, returns through the existing motor method and publishes refreshed state. Placement failure retains mission progress. The configurable target must be positive and no larger than available distinct portions; progress is bounded to that target. FoodCollectible's detection rules are unchanged (only its reset API comment was updated).

MissionFeedback keeps presentation separate: Inspector-configurable title, collecting text (`{count}` placeholder), return/recovery/completion text and restart hint. The existing noninteractive world-space canvas/text was enlarged to fit the objective and progress; no camera/XR transform logic was changed. ProgressChanged now also notifies state transitions for future subscribers without adding another manager.

**T007 implemented:** added one RestartMission button action to each existing platform map, preserving existing action/binding IDs. Each existing adapter exposes a scene-wired UnityEvent invoking FoodMission.RestartMission; flight input assemblies do not reference gameplay types. Restart takes precedence over simultaneous reset/wingbeat, clears pending commands and disarms held action edges until release. Quest also clears its existing wingbeat detector history. Added one labeled OnScreenButton under the existing mode-owned TouchFlightCanvas; no new event system or input manager.

| Inspector setting / control | Value |
| --- | --- |
| FoodLocations → FoodMission / Portions | Existing FoodLocation_01–03 collectors |
| Required Food Count | 3 (configurable, 1 through available distinct portions) |
| Bird / Refuge | Existing MockBlackbird BirdMotor / FutureBirdStart (same reference used by motor recovery) |
| Arrival Radius | 0.55 m, 3D distance from bird root to refuge anchor; grounded and !IsFlying required |
| MissionFeedback text | Mission 1 — Find Food; Collect {count} food portions and return to the refuge.; Return to refuge; Mission Complete! |
| Keyboard / Quest / Touch restart | N / left secondary button Y / new Restart Mission touch button |
| All three adapters → Restart Mission Requested | FoodLocations.FoodMission.RestartMission, one persistent callback each |
| Touch restart | Existing TouchFlightCanvas; Gamepad/buttonWest; anchored (-150, 350), size (210, 70) |
| Existing recovery | R / right primary A / original Return to Nest button, unchanged |

**T008 executed checks (manual acceptance still unchecked):**

- Unity CLI current 1.0.0; Spec Kit prerequisites resolve feature 004, checklist is complete, no extension hooks. Unity 6000.3.25f1 / package files inspected before edits.
- Unity recompile passed with zero errors/warnings; final saved/reopened FlightPrototype reports no compilation failure, not compiling and clean. Pipeline stopped after domain reload; student restarted it, then Editor scene wiring and checks continued. No manual scene YAML edit.
- **23 isolated Edit Mode preview assertions passed:** automatic title/objective/0/3; partial collection and premature return rejection; target→return instruction; airborne refuge rejection; recovery teleport plus later grounding/wait and repeated recovery never complete; exiting rearms approach; actual shared-motor walking gives grounded completion; completion latches; two cycles run through the same objects; restart after completion, during collection and during return restores state/visuals/placement; configurable title and target 2 correctly update presentation and state; progress stays bounded; disable/re-enable preserves return state. These invoke actual production collection/motor/mission methods on disposable preview objects, not manual Play Mode.
- **19 scene/reference assertions passed and passed again after reopen:** same motor/refuge, three portions/target/radius, all adapter callbacks, three distinct restart bindings separate from recovery, touch button ownership/path/label/position, configurable objective, initial text, existing single motor and collectors, healthy compilation.
- Synthetic adapter input assertion script **skipped before creating test devices** because Application.isFocused was false. Held-on-entry, repeat/rearm, simultaneous commands, actual touch events and Quest Y interaction are **not claimed tested**; retain these in manual T008 acceptance. Input maps/references and release-to-arm code were inspected only.
- SHA-256 comparison: **24 protected files unchanged** against this stage's starting worktree, including BirdMotor, VRViewpoint, FoundationSmoke, scene GUID, package manifest/lock, build profiles, XR settings and gameplay .meta GUIDs. Existing local profile/settings/static helper changes preserved. Temporary scripts stay under ignored local-notes/week9-stage2, outside Assets.

**T008 pending manual checklist (student):**

1. In FlightPrototype Play Mode, confirm automatic title/objective and 0/3 at refuge. No Start button is needed. Collect all three and verify Return to refuge with 3/3.
2. Return physically by flying/landing or walking into the 0.55 m arrival area around FutureBirdStart: Mission Complete! appears once. Early return and airborne-only proximity must not complete.
3. At 3/3 use Return to Nest: progress remains 3/3, no completion even after waiting grounded. Follow the message: leave the arrival area and return physically to complete. Repeat recovery to check no bypass.
4. Restart using N (existing keyboard debug mode), Y in XR Device Simulator, and the labeled touch button (mouse/touch preview mode): initial objective, 0/3, all portions restored, bird at refuge, no scene reload. Try partial collection, ReturnToRefuge and Completed; complete two consecutive cycles.
5. Hold restart: one reset only. Try held on mode/focus re-entry and restart with wingbeat/reset held: no stale action or unintended input. Check Y leaves A/B/X, trigger and joystick behavior intact; touch restart does not overlap other buttons on the target aspect ratio.
6. Verify objective/recovery/completion text readability, no clipping, depth occlusion and first/third-person UI; actual refuge approach/landing geometry still needs manual confirmation. Physical Quest/Android controls, UI/comfort and device acceptance remain pending.

No manual Play/simulator or physical test was performed by Codex in stage 2. T008 remains unchecked for outstanding manual criteria; T006/T007 implementation and available focused verification are delivered. T009+ were not started. No new scene, habitat, build, commit or push.

## Stage 1 implementation evidence — 2026-11-13

**T003:** FoodCollectible retains enabled-bird/controller, fresh ground contact, !IsFlying and 0.3 m 3D proximity gating. It latches before hiding its separate visual and emitting Collected. Added optional mission-owned presentation while retaining legacy standalone feedback and the original script GUID. ResetCollection is a portion-only API restoring the latch/visual without emitting Collected; no mission restart operation or binding exists in this increment.

**T004:** Added scene-local FoodMission and presentation-only MissionFeedback in Assets/Gameplay/Runtime with Unity-generated .meta files. FoodMission validates exactly three non-null distinct references, counts their collected states rather than notification frequency and preserves progress across disable/re-enable. MissionFeedback displays `Food collected: 0/3` through `3/3` using the existing world-space text/canvas. At runtime only the UI panel follows the active tagged camera at Inspector offset `(0, -0.18, 1.25)` metres; camera/XR poses are not changed. This makes progress available away from food 01; physical readability/comfort/occlusion are pending. No completion/refuge detection/restart rules were added.

**T005 scene wiring (Unity Editor, saved/reopened):**

| Inspector component | References/settings |
| --- | --- |
| FoodLocation_01/02/03 → FoodCollectible | Bird = existing MockBlackbird BirdMotor; Food Visual = that location's existing FoodPlaceholder; Interaction Radius = 0.3; Mission Owns Feedback = true |
| FoodLocations → FoodMission | Portions[0..2] = FoodLocation_01, FoodLocation_02, FoodLocation_03 collectible components |
| FoodLocation_01/CollectionFeedback → MissionFeedback | Mission = FoodLocations; Progress Text = existing Message; Progress Canvas = existing CollectionFeedback Canvas; Camera Offset = (0, -0.18, 1.25) |

FoodLocation_01's original standalone Feedback reference is retained but ignored in mission-owned mode; locations 02/03 do not need standalone text references. All three original visuals begin active. No objects, habitat, geometry or materials were duplicated/replaced.

### Checks performed

- Spec Kit prerequisites resolve feature 004; requirements checklist 7/7 complete; no extension hooks configured. Unity CLI 1.0.0 confirmed current. Editor was in Edit Mode on the existing FlightPrototype.
- Unity recompile completed with `compilationFailed=false`, zero errors and zero warnings. Final saved/reopened scene also reported not compiling, no compilation failure and clean state. Pipeline was briefly unavailable during reload; it subsequently restarted and scene tooling resumed. No manual YAML scene edits.
- **18 isolated Edit Mode preview assertions passed:** actual CharacterController ground contact; 0/3 presentation; outside-radius, disabled-controller, ungrounded and active-flight-with-ground-contact rejection; distinct collection/visual hiding/UI at 1/3, 2/3, 3/3; repeated approach/re-entry cannot notify/count twice; existing ResetToRefuge preserves progress at each count; mission re-enable retains 3/3; portion-only reset restores visual/latch without collection notification. Used disposable preview objects and existing production methods, not a manual Play session. Temporary scripts/evidence remain under ignored local-notes/week9-stage1, outside Assets.
- **19 reference assertions passed after save/reopen:** exactly three collectors and distinct mission entries, same motor and original visual per location, 0.3 m and mission presentation flags, visible initial food, shared feedback references, non-interactive world-space 0/3 text, original collectible GUID, one motor and clean saved scene.
- SHA-256 comparison of **97 protected files** found zero changes relative to this increment's starting worktree: existing flight scripts/materials/rig references, FoundationSmoke, XR configuration, build profiles, project settings, dependency manifest/lock and original metadata. Existing local scene selectedMode/turnFollowEnabled, Android profile and ProBuilder edits remain preserved. Scene diff against the initial snapshot contains only collectible/mission/feedback wiring and initial progress text.

### Pending manual checklist

- Enter Play in the existing FlightPrototype: verify 0/3 from the refuge; approach all three existing locations on the ground and observe 1/3→2/3→3/3 and hidden food. Confirm actual layout reachability and radius boundary.
- Revisit collected locations and remain nearby: count stays unchanged. Fly above/through a food radius without grounded landing: no collection; land/walk into it: one collection.
- Use Return to Nest at partial/full progress: count and hidden visuals persist. At 3/3 there is deliberately no mission-complete feedback or Restart Mission yet.
- Check counter visibility/readability while moving, changing first/third person and switching existing non-XR/XR modes. The world-space UI uses normal depth testing; occlusion and head-relative placement need review on actual devices.
- Regression: keyboard/mouse, Android touch and Quest motion/joystick/trigger retain takeoff, walking, flight and landing. **No manual Play Mode/XR simulator test was performed; physical Quest and Android tests remain pending.** No builds, commits or push.

### Priority 1 VR HUD evidence — 2026-11-13

Read-only Editor inspection: existing Main Camera is correctly tagged under XR Origin, culling mask -1 includes UI layer 0, near/far 0.01/1000; original panel uses UI/Default at 1.6m and the bird ObservationPoint. Confirmed geometric defect: 90-degree relative yaw yields negative forward depth -0.55m and 180 degrees -1.6m, leaving text behind the viewer; this can arise from free head looking or old 25 deg/s follow lag, in both perspectives. Depth-tested world UI can additionally be hidden by opaque geometry.

Minimal presentation fix reuses MissionFeedback/canvas/text: keep a world orientation inside viewport bounds, translate with the active camera, relocate to a small peripheral offset only when panel corners leave the allowed region. No camera transform writes or continuously head-locked rotation. VR-only MissionHUD shader/material uses ZTest Always with stereo instancing macros to prevent geometry occlusion; non-XR retains its original text material/overlay, controls untouched. Six-second introduction unchanged. Compilation passed. Seventeen isolated Edit Mode assertions passed: all corners in frustum for both viewpoint offsets and 0/90/180/270/360/720/-450 yaw, small head rotation leaves panel orientation unchanged, large recovery translation keeps it near, shader supported and assigned. These are geometry/Editor shader checks, not headset rendering or manual XR simulator acceptance. Real Quest stereo, legibility, relocation comfort and all flight/recenter/recovery scenarios remain pending.

### Priority 2 viewpoint evidence — 2026-11-13

T009 confirmed code paths: old max 25 deg/s versus 45 deg/s bird yaw creates lag; recovery/discontinuity copied current origin error into desired yaw offset, which can preserve misalignment. T010 adds immediateTurnFollow=true with existing turnFollowEnabled=true in FlightPrototype. Immediate has no speed cap/deadzone; false retains configured gradual 25 deg/s/3-degree comfort behavior; master false disables following. Deliberate startup/recenter calibration is retained across tracking suspension/teleports rather than rebased from error. Recentered event exposes explicit held-X success for posture calibration. No tracked-camera rotation assignment, no pitch/roll added.

Compilation passed; 27 actual XR Origin Edit Mode assertions passed: immediate targets through 1080/-450 degrees, retained local head rotation and world head pivot, suspension/discontinuity corrects an injected yaw error instead of adopting it, deliberate recenter offset, no origin pitch/roll, disabled/gradual fallback. Script exercised the yaw method and suspension on preview objects; it did not simulate hardware loss or test held-X through real devices. T011 remains pending full manual simulator/viewpoint/recenter/recovery checks; physical T019 comfort remains pending.

### Priority 3 calibration/lean evidence — 2026-11-13

T012 implemented in justified QuestFlightPosture component on existing StaticObservation input host; existing QuestFlightInput remains sole command producer. Successful held-X VRViewpoint.Recentered event captures raw tracking-local HMD position and horizontal right axis once. Sampling uses position only, so subsequent head orientation never becomes steering. Deadzone 0.04m, full lean 0.18m, sensitivity 1, response 8/s; joystick deadzone 0.15/sensitivity 1 overrides lean rather than adding to it. Both-controller motion wingbeats and trigger now always coexist: removed WingbeatSource selection; a trigger edge resets gesture history and emits one boolean command, otherwise motion detector samples normally. Existing detector and motor are unchanged.

Tracking loss, changed HMD/origin, simulator reset, focus/pause, source disable, reset/restart, sample gap >0.2s, sample jump >0.15m or displacement >0.35m invalidate calibration. Fresh held-X neutral calibration is then required; joystick/trigger remain available. Posture component references existing viewpoint, MotionWingbeatInput and simulator Reset action; no button binding changes, second motor or input manager. Raw HMD position is a proxy, not torso tracking: real head translation accompanying looking can still require device deadzone tuning.

Initial compile reported an ambiguous InputDevice type; corrected to UnityEngine.InputSystem.InputDevice and final recompilation passed with zero errors/warnings. Fifteen isolated Edit Mode assertions passed for deadzone, signed bounded response, vertical/forward rejection, fixed calibrated axis, sensitivity, neutral clearing, invalid-calibration suppression, joystick priority and scene wiring/no mode selector. Seven installed XRSimulatedHMD raw-state assertions passed for invariant position under 0/45/90/180/360 rotation, tracking loss and nonfinite data rejection. These do not exercise the full focus-gated interactive input loop or physical wingbeat/trigger timing. Runtime X calibration, tracking regain, simultaneous trigger/gesture, both perspectives and comfort remain manual/device checks under T011/T015/T019.

Scene saved/reopened clean and not compiling, with no compilation failure. Protected-file hashes: 23 unchanged, including FoodMission/FoodCollectible, BirdMotor/FlightCommand/FlightDynamics, keyboard/touch adapters, input actions, package versions, profiles and XR assets. Scene diff only adds the posture component/references, immediate yaw flag, VR material and joystick tuning; prior scene/meta references preserved. Shader/material/posture .meta files were generated by Unity. Pipeline was restarted by the student after domain reloads. No new level/scene, build, commit or push.

User reports revised Android HUD appears functional; this is partial user evidence, not complete Android acceptance. Physical Quest HUD visibility is reported intermittent; no physical fix/comfort pass is claimed. Manual Play/XR Device Simulator flights were not performed by Codex in this increment.

At the end of the earlier lean increment T013–T015 remained required. T013/T014 are now implemented below; T015 retains interactive/device acceptance gates.

## VR mission usability follow-up

- [x] T024 [US1] Improve VR text wrapping/angular size and automatic content height in Assets/Gameplay/Runtime/MissionFeedback.cs; preserve six-second intro and provide controller-accessible Objective replay. Add completed-only guarded VR Restart Mission Button and tracked UI raycaster under existing canvas in Assets/Scenes/FlightPrototype.unity, using existing XRI UI inputs and QuestFlightInput restart request/trigger ownership via UnityEvents. Verify selectable setup and pointer event paths, preserve FoodMission/non-XR/touch UI, record actual compile/automated checks and pending simulator/device acceptance.

### T013 implemented — 2026-11-13

FlightCommand adds optional normalized finite Glide (default 0), BirdMotor same-frame merge preserves its maximum alongside one boolean Activate, and FlightDynamics applies device-independent support only when airborne and descending without propulsion on that frame. Default gravity multiplier 0.5 and descent limit 1.2m/s (inside existing bounds); no posture takeoff, extra forward impulse or ascent. Passive commands, ascent and ground movement preserve prior rules. Unity compilation passed; 61 isolated dynamics/command assertions passed, including 50 unchanged ascent-frame comparisons, supported/passive descent, relax/reset/ground rejection, speed limits and merge. This is not hardware/simulator flight acceptance.

### T014 implementation / T015 focused verification — 2026-11-13

QuestFlightPosture now samples existing raw tracked controllers and HMD. Defaults: enter/exit horizontal span 0.90/0.75m, minimum individual horizontal reach 0.30m, opposite-side hand directions, hand height relative to HMD -0.65 through +0.10m and height difference <=0.20m, enter/exit hand speed 0.25/0.50m/s, stable quiet pose for 0.35s. Tracking invalidity, device change, sample gap/jump, recenter/focus/mode/reset interruption clear support; a propulsion edge suppresses and requires a fresh quiet pose. Lean calibration is not mandatory for arm support. QuestFlightInput samples both intentions, preserves joystick priority and concurrent trigger/gesture input; propulsion wins over Glide for that frame and remains one boolean impulse.

Compilation passed. Twenty-one isolated posture/priority assertions passed (settling, hysteresis, relaxed arms, fast flapping rejection, asymmetry/height limits, suppression/rearming and coexistence). Fifteen existing lean/joystick regression assertions passed. Full focus-gated interactive gesture timing and physical reliability remain pending, not inferred from these tests. T015 manual/device integration gates remain open.

### T024 VR UI implementation and final verification — 2026-11-13

MissionFeedback VR font increases from 22 to 32 at the existing world-space scale/distance; width is 560 and text/panel height follows preferred wrapped content. Non-XR font 20 and 460x180 layout remain unchanged. Six-second introduction and bounded peripheral visibility recovery are preserved. Objective replays the full instructions after expiry; completed feedback replaces it with a small Restart Mission button. Both are standard Button/EventTrigger children of the same existing canvas, not a second UI system.

The existing QuestUIEventSystem/XRUIInputModule and both NearFarInteractor UI Press actions are reused. CollectionFeedback now has a TrackedDeviceGraphicRaycaster and active XR event-camera reference. Restart requires 0.6 seconds of pointer hover followed by a fresh press; an earlier held press cannot become an accepted restart. Per-pointer guards prevent replay/exit activation. UnityEvents route hover trigger ownership and restart through QuestFlightInput.RequestMissionRestart, retaining input/posture reset hygiene and the original FoodMission.RestartMission callback. Quest Y remains available; Return to Nest stays separate. No FoodMission or touch/keyboard implementation change in this increment.

Executed verification:

- Unity compilation completed without reported errors/warnings; saved/reopened FlightPrototype is clean and not compile-failed. Editor scene wiring only; original GUIDs preserved.
- 24 UI assertions passed on a disposable, offscreen-rendered preview clone: introductory text characters/lines and wrapping fit, nominal viewing bounds, intro expiry/replay, completion, actual XRI ray hits on both buttons, pointer callbacks, dwell/fresh-press/replay guards and non-XR layout restoration. An initial unrendered Edit Mode graphic depth of -1 required rendering the test fixture before raycasting; this was a test setup limitation, not evidence of a scene defect. Runtime-only callbacks were enabled for the clone tests only.
- 5 synthetic raw-controller checks passed: valid position accepted, untracked/rotation-only/nonfinite/missing poses rejected. 23 existing isolated mission/dynamics regression assertions passed; these do not verify interactive mission UI.
- 12 scene-reference assertions passed after reopen: callbacks, XR UI module, both controller UI action references, original motor/three portions, touch action paths and compilation state.
- SHA-256 checks of 15 protected files passed, including mission/collectible, viewpoint/wingbeat detector, keyboard/touch adapters, input asset, package manifest/lock and XR/build-profile assets. Existing local changes were preserved. Source/document whitespace checks passed; git diff --check also reports trailing spaces on Unity-serialized empty YAML fields in the scene. These were retained to avoid manual scene rewriting.

T013/T014/T024 implementation is complete. T015 remains unchecked: no manual Play Mode flight, interactive XR Device Simulator session or physical device validation was performed by Codex. The student's earlier simulator/Android observations predate this increment and do not accept these changes. Pending: seated reach/settling tuning, real wingbeat versus posture discrimination, simultaneous inputs and interruption timing, both-perspective peripheral/stereo readability, all introductory lines, Objective selection, guarded physical controller restart, Quest comfort and Android touch regressions. See quickstart.md. T016–T018 environment polish was not started. No builds, commits or pushes.

## Woodland increment T016–T018 — 2026-11-13

Authorized scope: existing 60x60m scene only; no particles, new habitat, forest package, runtime scripts or lighting changes. T015 remains pending and does not block this separately authorized visual increment. Requirements checklist 7/7 checked; Spec Kit prerequisites resolve feature 004; no extension hooks. Unity 6000.3.25f1, manifest and lock inspected; Unity CLI 1.0.0 is current.

T016 implemented through Editor: six existing opaque URP/Lit materials recolored (Ground #506044, Clearing #A8A06A, Foliage #315C3C, Wood #604532, Stone #7C8478, Markers #D7AE55), smoothness/metallic zero and GPU instancing enabled. Refuge landing renderer uses existing Stone for contrast with nest/wood; food patches remain Clearing with gold food. All material GUIDs preserved. Manual two-perspective landmark readability is pending.

T017 reproduced/fixed through Editor: all nine visible cylindrical trunks had rounded CapsuleCollider ends. At y=0.03m, x-offset=0.23m, base rays missed old capsules while mid-height rays hit. Glancing base capsule sweeps using the actual bird CharacterController dimensions also missed old capsules and hit corrected geometry. Each trunk now has a Collision child with one convex MeshCollider sharing the existing 80-triangle cylinder; original capsules are retained disabled. This small convex hull avoids both tapered holes and the oversized corners of a bounding box; no arbitrary forest mesh collision or mesh asset is introduced. Each of nine before/after cases passed base, mid-height and bird-sized sweep checks. Existing trunk transforms/visual meshes and unrelated colliders are unchanged. Actual interactive bird contact/landing remains pending.

T018 implemented through Editor: WoodlandGraybox/DecorativeDetails contains six flat leaf-litter patches and six small fallen twigs beside the existing six shrubs. Reuses existing cylinder/cube meshes and palette materials; 12 additional renderers, 552 triangles, no colliders/particles/lights/scripts. Detail shadow casting is off. Environment inventory changes from 50 renderers/12,796 triangles to 62/13,348; active environment colliders remain 39. These counts are not draw-call or frame-time measurements.

Final executed checks: saved/reopened scene clean; no compilation failure or missing scripts. No production C# changed, so no forced domain reload/recompile was required. The focused Editor validation completed 420 assertions, including retention/identical serialized data for all 335 baseline protected components (scripts, existing transforms and unrelated colliders), six URP/Lit supported/error-free opaque materials, new-detail food/refuge/clearing clearance and ±30m containment, all nine saved trunk hull/base contacts, and collider inventory. Nine before/after ray and actual bird-dimension capsule-sweep cases were executed separately in T017. SHA-256 checks of 67 protected files are unchanged: flight/input/mission/UI sources, metadata, XR assets, build profiles, package files, FoundationSmoke and scene/material metadata. No interactive Play/simulator session, manual visual acceptance or physical Quest/Android/performance/comfort test was performed.

Outer edges inspected by hierarchy/transforms: unchanged 60x60m floor, four edge bars at ±29.85m and 12m corner markers; separated trees do not form a continuous screen. Minimal later boundary concealment/art replacement approach is documented in plan.md; not implemented. Particles remain omitted. T016–T018 checkboxes denote implemented work and executed automated checks, not completion of US3 manual/device acceptance. T015/T019/T020 remain open. No new scene, package, build, commit or push.

## Final visual atmosphere increment (after T016–T018)

- [x] T025 [US3] Inspect representative first/third-person ground and airborne gameplay views; add varied, layered, visual-only trees/shrubs/ground dressing under WoodlandGraybox/BackgroundForest outside the existing playable bounds. Preserve route/food/refuge/collider transforms and use stable replaceable visual hosts/shared meshes/materials. Record placement rationale, inventory and pending manual visual acceptance.
- [x] T026 [US3] Inspect existing sky/ambient/sun; apply a lightweight static daytime sky with subtle clouds and conservatively tune the existing directional sunlight/ambient/shadows in FlightPrototype only. No extra lights, runtime sky/weather, packages or shared render-profile changes; verify material compatibility and upward render.
- [x] T027 [US3] Add localized sparse leaves and motes through built-in ParticleSystems under disableable AmbientParticles. Cap live particles; no physics/collision/lights/trails or custom runtime component. Verify settings/materials, protected landmarks and disable behavior; record cost and pending stereo/device checks.
- [x] T028 [US3] Save/reopen and execute focused component/reference, material, particle-limit and protected-file checks; compare offscreen gameplay-height/upward views and report additional objects/triangles/materials/max live particles. Keep interactive visual acceptance, T015 and physical Quest/Android performance/comfort pending. Update AI disclosure and manual checklist; no build/commit/push.

### T025 implementation evidence — 2026-11-13

Six offscreen renders inspected at refuge XR-height/third-person camera, food 01 west/food 03 north at bird height, airborne east and upward. Before views show open horizon strips west/north/east and isolated round crowns; the airborne east view exposes the floor edge. BackgroundForest now groups eight clusters, 32 varied-height trees (8.5–15m), 24 shrubs and four render-only ground skirts. Tree/Shrub parent anchors own replaceable Visual children; no existing object reparenting. All 124 new renderer bounds lie outside the open ±30m playable footprint, with zero colliders/scripts; food/refuge/clearing/flight paths are unchanged. Reuses existing cylinder/sphere/cube meshes and three existing opaque palette materials. 222 new objects, 70,192 added mesh triangles, no new material at this stage. Background meshes cast/receive no shadows. This is an inventory, not a Quest draw-call/frame-time result. Manual final composition acceptance pending.

### T026 implementation evidence — 2026-11-13

Inspected original built-in sky, Flat ambient (0.65,0.68,0.72), one white intensity-1.2 sun at (50,-30,0), soft shadows. Added a static 1024x512 equirectangular daytime panorama with baked gradient/subtle clouds and built-in Skybox/Panoramic material, no custom shader/runtime sky logic. Texture is mipmapped, horizontal-repeat/vertical-clamp with Android ASTC 6x6 override. Existing sun now (42,-38,0), warm (1,0.95,0.85), intensity 1.05, hard shadows strength 0.65, normal bias 0.25. Scene-local Trilight ambient keeps shaded woodland visible; fog remains off. No additional light or pipeline/build-profile edit. Supported sky shader has no reported errors; upward offscreen capture executed. First cloud pass was too faint and adjusted before final review. Stereo/visual/device acceptance pending.

### T027 implementation evidence — 2026-11-13

AmbientParticles/FallingLeaves at (-18,4.8,10), shape 5x1x5m: rate 0.7/s, lifetime 7–9s, cap 18, 4.5–7.5cm leaves drifting/falling with gentle rotation. ClearingMotes at (5,1.4,-3), shape 4x1.5x4m: rate 1.5/s, lifetime 4–6s, cap 12, 0.8–1.5cm motes with slow drift. Total hard cap 30. Both use existing cube mesh with one shared opaque URP/Particles/Unlit material, no texture/alpha cloud, collision, triggers, lights, trails or shadow casting. Size-over-life eases appearance/disappearance. Built-in modules only, world-space, no prewarm/custom script. Disable parent AmbientParticles or either child for device A/B comparisons.

Executed isolated Edit Mode simulation on disposable clones: 40 half-second samples per system (20 simulated seconds), finite localized particles, cap respected, nonzero emission (observed peaks 6 leaves/9 motes), deactivation clears simulation. Not a timed Play session/device run. Final material/scene/reference validation is T028; manual aesthetics/stereo/performance remain pending.

### T028 verification and remaining acceptance — 2026-11-13

T025→T026→T027→T028 executed sequentially after T018 under the new authorization. No extension hooks; requirements checklist remains 7/7. Existing completed task history retained; earlier particle/boundary exclusions describe their original increments and are superseded only by this explicit scope.

Executed: saved/reopened FlightPrototype clean, no missing scripts or compilation-failure flag; no production C# changed and no forced domain reload/recompile. Focused validation passed 2,575 assertions, including retention/identical serialization and actual SerializedObject object-reference mappings for 576 pre-existing components (existing sun/its transform deliberately excluded from this invariant). All new forest renderer bounds are outside the playable footprint, no decorative colliders/scripts, stable Visual children, supported/error-free materials, opaque bounded particle modules and one existing directional light. Ninety protected file SHA-256 hashes are unchanged: runtime/mission/UI/input, XR/build/render settings, package files, FoundationSmoke and existing materials/metadata. Existing local worktree modifications are retained.

Compared and inspected six before/after offscreen renders at representative refuge first/third-person camera positions, food 01 west and food 03 north, airborne east and upward. Background coverage is visibly increased in those samples; static cloud sky renders upward. These are Edit Mode captures with a temporary camera at gameplay-derived positions, not a live XR Device Simulator session, tracked HMD stereo or complete visual acceptance. Perfect concealment from every possible flight pose is not claimed. No original camera/reference settings were changed.

Added inventory relative to this increment's baseline: 225 GameObjects (222 background + particle parent/two systems), 124 MeshRenderers, 70,192 static mesh triangles; two particle renderers, hard cap 30 particles (at most 360 cube triangles), two materials and one 1024x512 panorama. PNG source is 95,314 bytes; Editor texture memory reports approximately 3.0MiB (not Quest residency); Android import uses ASTC 6x6/mipmaps. Background shares existing palette/meshes, has no realtime shadows; particles are opaque, unlit, shadowless, localized and individually/collectively disableable. Static batching flags/instancing are configuration, not measured draw-call reduction. Actual frame time, thermal behavior and performance acceptance remain unmeasured.

Manual pending: both-perspective and full-route composition/remaining gaps, boundary navigation, upward sky/seams/poles/stereo, sunlight/landmark/HUD contrast, particle appearance/locality/disable, full mission/input regressions. Quest/Android matched A/B measurements with BackgroundForest/AmbientParticles on/off, physical comfort and T015 remain pending. Before demo/Git delivery: complete T008/T011/T015 interactive checks, T019/T020 physical evidence where hardware permits, and final T021 README/setup/AI documentation review. Commit/push require a later explicit request. No build, commit or push performed.

- [x] T029 [US3] Refine only BackgroundForest tree mesh transforms for asymmetric non-spherical crowns, height/proportion/trunk variation and fewer conspicuous inter-tree overlaps. Preserve 32 tree/24 shrub hosts, hierarchy, coverage, all meshes/materials/colliders/gameplay references. Verify scoped transform-only changes, overlap/coverage indicators, unchanged inventory and sample gameplay-height renders; leave manual/device acceptance pending.

### T029 implementation and verification — 2026-11-13

Changed only 96 visual mesh transforms under the 32 existing BackgroundForest Tree_XX/Visual hosts. Four mixed silhouette families use nonuniform flattened/upright crowns, rotated/off-center overlapping lobes instead of identically stacked spheres; height varies relative to prior size, trunk thickness varies 0.30–0.66m with slight visual lean. Stable tree/Visual hosts, shrub positions and all collider-bearing foreground trees remain untouched. Reuses the existing two sphere meshes and cylinder per tree: no mesh generation, geometry/material/object additions, scripts or dependencies.

Executed: representative six gameplay-height/upward offscreen renders inspected; scene saved/reopened clean. Cross-tree crown AABB overlap pairs reduce 17→13 (conservative bounding-box indicator, not exact mesh intersection). Sampled horizontal crown coverage from refuge/three food anchors changes 99.0%→97.6%; this is a coarse angular indicator, not a guarantee of full concealment in every pose. All 32 trees and 24 shrubs remain; renderer/triangle inventories remain 124/70,192 for BackgroundForest. All visual renderer bounds remain outside the playable footprint. Focused checks passed with identical serialization and object references for 959 protected components outside the 96 allowed transforms; 90 protected file hashes unchanged. Materials supported/error-free and compilation healthy; no runtime C# change or forced recompile.

Limitations: existing primitive meshes remain visibly stylized, and deliberate within-tree lobe overlap remains. This increment reduces repetition without detailed procedural meshing; realistic bark/branch structure and original collider-bearing foreground spheres await incremental asset replacement. Manual Editor/simulator readability, remaining overlap/edge review and physical Quest/Android performance/comfort remain pending, as does T015. No build, commit or push.

- [x] T030 [US3] Simplify each BackgroundForest tree to one visible sphere/oval crown using existing meshes/materials. Retain the second crown object with its renderer disabled to preserve object count/hierarchy; change only lower-crown transforms and upper-crown renderer enable flags. Preserve trunks, anchors, gameplay/collision trees and all references; save/reopen the same scene and verify scope/counts. Supersedes T029 double-lobe presentation only; device acceptance remains pending.

### T030 verification — 2026-11-13

Adjusted CrownLower local position/scale/yaw and disabled CrownUpper MeshRenderer under each of the 32 BackgroundForest/Cluster_XX/Tree_XX/Visual hosts. Exactly one visible crown per tree confirmed after saving/reopening FlightPrototype. Trunks/heights retain prior variation; no asymmetric double-lobe combination remains visible. Original gameplay/collision trees, all colliders, stable hosts and other components were verified unchanged by serialized component comparison outside the 64 authorized components.

Scene object count remains 417; distinct referenced material count remains 13. No new production model, mesh, texture, material, script or package. Stored mesh/object counts unchanged; active background triangles decrease from 70,192 to 45,616 by disabling 32 upper crown renderers. Same scene saved/reopened clean; compilation-failure flag false. Manual visual/stereo/performance acceptance and T015 remain pending. No build/commit/push.

- [x] T031 Final submission stabilization: read-only Quest viewpoint/rendering diagnosis, isolated association/reference checks, README and evidence/AI updates, Git/index/meta review. Apply no runtime/scene/performance-sensitive changes because physical retest is unavailable; explicitly leave T015 and unresolved device acceptance open. No build/staging/commit/push.

### T031 evidence — 2026-11-13

Student physically tested latest APK on Meta Quest 2 and reports mission/most immersive inputs generally functional, but first-person bird/body separation while leaning and pixelated silhouettes persist. No APK hash/settings, measured refresh/frame times or comprehensive acceptance checklist was supplied. T019 now has partial user evidence; it is not closed. T015/T008/T011/T020 remain pending where previously unverified.

Read-only diagnosis: VRViewpoint's normal anchor translation follows the bird while retaining tracked local HMD position; QuestFlightPosture reads raw HMD displacement but does not attach/move visual body. ±10/18cm seated translation can exceed bird visual size. Sixteen isolated preview assertions confirmed this mechanism, first/third offsets, free head pose and explicit recenter placement. No live tracking/origin/camera/visual fix was applied because it would require physical comfort validation. Details and the remaining limitation are in README and docs/foundation-validation.md.

Current profile baseline: Mobile_RPAsset/Mobile_Renderer Forward, scale 0.8, MSAA 1/off; camera permits MSAA but post-AA/post-processing/dynamic resolution off. Android OpenXR foveation and automatic dynamic resolution features off; texture mip limit 0, anisotropic Enable. Runtime XR eye dimensions/scale unknown; no script override found. Checked main ground/decal layers are not exactly coplanar, without ruling out all distance-dependent flicker. No setting adjusted; future measured 2x-MSAA-only comparison is proposed, not implemented.

Executed: Editor compilation health clean (not a fresh forced compile), twelve existing scene/reference assertions passed, saved scene remained clean. No production C#/asset/scene edits intended. Initial combined Editor query timed out; separated read-only queries succeeded. No Play/simulator flight or Codex physical/device/comfort check. README now describes actual Week 9 features and limitations; older demonstration videos/dashboard are explicitly historical. T021 documentation is advanced but remaining human review/reproduction/device gates are not marked passed.

Git review: index empty; no builds/temp files/credentials or unrelated changes staged. Local-notes, Library and Builds are ignored. Twenty untracked asset/meta paths checked with no missing paired metadata or orphan metadata; no tracked deletions. Existing local XR/profile/prefilter changes, ProBuilder settings and untracked StaticGrayboxView are retained for explicit commit selection/review, not silently reverted or staged. Runtime safety baseline and final hash results recorded after checks. This checkpoint is ready for a scoped reviewed commit with declared limitations, not blanket staging or full Quest acceptance.

Final preservation result: SHA-256 comparison of all 750 files under Assets, Packages and ProjectSettings against this pass's starting snapshot found zero changes. Existing scene/runtime/graphics/profile state was preserved byte-for-byte. Only README, Week 9 spec/plan/tasks, validation evidence and AI disclosure were edited. Scoped Git whitespace checks passed with Unity-serialized blank-field spaces excluded; index remains empty. No existing .meta diff/deletion or untracked-asset metadata gap found.

- [x] T032 Implement reversible first-person lateral HMD/visual alignment using the existing calibrated tracking position; keep the camera, XR origin, motor and colliders untouched. Physical Quest acceptance remains pending.

- [x] T033 Inspect current Quest profile/quality/URP/renderer/OpenXR settings against HEAD; preserve local changes and isolate scale 1.0/MSAA 2x in a copied Quest URP asset on the existing Quest quality level. Verify effective Editor pipelines, serialized references and protected files; document exact rollback and A/B test. No APK, commit or push.
- [ ] T034 Physically compare the baseline and clarity configuration on Quest 2: record actual refresh, eye dimensions, CPU/GPU frame timing, dropped frames, thermal behavior and comfort on a matched route. Do not treat configuration checks as device acceptance.

### T033 configuration evidence — 2026-11-18

QuestStandalone's Quality Settings subasset defaults to `Meta Quest (Build Profile)`. Both quality levels previously referenced Mobile_RPAsset at scale 0.8/MSAA 1; GraphicsSettings' PC asset is overridden by these quality assignments. Editor was on Mobile index 0 despite the active Quest profile, so profile name alone did not prove the live quality. Unity checks of both quality levels confirmed their actual currentRenderPipeline and Forward renderer; the original Editor selection was restored. Quest now resolves to Quest_RPAsset at 1.0/2, Mobile remains 0.8/1. Scene clean, compilation-failure flag false; no fresh compilation needed for configuration-only edits. XR camera allows MSAA, disables dynamic resolution and post-AA/post-processing; OpenXR foveation/automatic viewport dynamic resolution remain disabled. Actual Quest refresh/runtime eye buffers and frame timing are unknown.

Existing local profile input-preload/static-batching changes, URP shader-prefilter changes and XR loader/controller changes against HEAD were preserved. No runtime override of quality/render scale/MSAA was found in project scripts. New asset copies the working-tree pipeline, including its local changes, and differs only by name, scale and MSAA. The persisted QualitySettings diff is one Quest pipeline reference; existing asset GUIDs are unchanged. See `docs/quest-rendering-clarity.md` for risks, precise revert and manual test. Earlier T031 records are historical; this newly authorized increment supersedes its graphics freeze.

Final preservation check: 749 of 750 existing Assets/Packages/ProjectSettings files are byte-identical to this increment's starting snapshot; only QualitySettings.asset changed, by one Quest GUID reference. New Quest asset/meta pair verified; scoped whitespace checks passed. No APK, commit or push.

### T032 implementation and verification — 2026-11-18

QuestFlightPosture finds the existing direct Visual child and retains its original local position. After motor/viewpoint updates, it projects raw head displacement from the existing held-X neutral through the camera tracking parent into the visual parent's coordinates, clamps its lateral component to 0.18 m and smooths at 12/s. It writes an absolute local position, never rotation or incremental motion. First-person alignment is enabled by default and has inspector enable, maximum and smoothing controls. Third person, disabled component or feature, and view suspension restore the original position. Calibration invalidation targets zero; tracking recovery requires the existing neutral calibration. Steering calculation and inputs remain unchanged. Camera late tracking can still introduce a frame-phase difference; physical verification is required.

Unity recompile completed with zero errors and warnings. Six independent numerical coordinate/clamp assertions covered left/right, zero displacement under rotation, matching and differing origin/bird yaw, and bounding; these are mathematical checks, not a live XR test. Prefab and scene references were inspected from serialized files. After compilation the Pipeline connection became unavailable (STATUS_PIPELINE_LOAD_PENDING), preventing live scene/reference and simulator checks. Head rotation itself does not enter the displacement calculation; physical rotation can also translate the headset, and only the component lateral to the bird is corrected. Forward/vertical displacement, offset beyond the limit, smoothing lag and visual/collider separation remain limitations. Meta Quest 2 tracking, comfort, recenter, view switching, flight input and recovery remain manual acceptance checks. No scene or settings changes, APK, commit or push.
