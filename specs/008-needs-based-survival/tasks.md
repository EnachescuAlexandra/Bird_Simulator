# Tasks: Needs-Based Survival

**Input**: [spec.md](spec.md), [plan.md](plan.md), [research.md](research.md), [data-model.md](data-model.md), [contracts](contracts/integration.md)

## Authorized final refinements — 2026-12-05

- [x] T015 Inspect serialized energy rates; balance existing activity rates for a 300-second session, preserving hunger/performance curves. Record original/final formulas and estimates below.
- [x] T016 Implement and wire optional continuous critical-hunger monitoring (100%, 150s, warning 60s, recovery below 90%, tolerance .001), compact HUD and common summary termination reason. Pause/reset/end verified in accelerated smoke; feeding/recovery/viewpoint acceptance remains manual under T018.
- [x] T017 Integrate through Pipeline, compile stopped and run one short accelerated critical-termination/restart smoke; confirm normal nightfall path and no-controller haptics handling. Defaults restored and independently verified; evidence below.
- [ ] T018 Student physical acceptance of energy balance, critical HUD/feeding prevention and original modes on Android/Quest. No device result implied by implementation.

## Preparation

- [x] T001 Inspect project version, packages, Git status, existing mode, food, flight code and local roadmap; record known dirty files and external document limitation in plan.md.
- [x] T002 Inspect active Unity scene, serialized catalog, food/refuge references and unsaved state before modifying assets; preserve GUIDs.

## P1 - Mode structure

- [x] T003 [US1] Append Survival to `BirdLifeSimulator/Assets/Gameplay/Runtime/ScenarioCatalog.cs` preserving existing serialized enum values; update existing catalog label and menu through Editor.
- [x] T004 [US1] Extend `BirdLifeSimulator/Assets/Gameplay/Runtime/GameplaySession.cs` for transactional mode lifecycle and neutral exits; preserve original mission and exploration.
- [x] T005 [US1] Verify existing modes, physical return, recovery, restart, pause and menu in Editor; record manual device checks.

## P1 - Conditions and HUD

- [x] T006 [US2] Add focused condition and observed-activity components under `BirdLifeSimulator/Assets/Gameplay/Runtime/`, with configurable clamped rates and accepted-wingbeat window.
- [x] T007 [US2] Connect Survival-only collection and refuge proximity, reset and pause lifecycle; test activity trends and boundaries.
- [ ] T008 [US2] Add minimal cross-platform condition HUD under `BirdLifeSimulator/Assets/Gameplay/UI/`; verify legibility on Android and Quest.

## P2 - Safe performance and food

- [x] T009 [US2] Extend `BirdLifeSimulator/Assets/Flight/Runtime/Core/BirdMotor.cs` and `FlightDynamics.cs` minimally for smooth bounded neutral-by-default modifiers; test takeoff, limits and discontinuities.
- [x] T010 [US3] Extend `BirdLifeSimulator/Assets/Gameplay/Runtime/FoodDistribution.cs` and add a Survival respawn owner; reuse validation, preserve untouched food, avoid occupancy and near-forward spawn, retry unsafe placements.
- [x] T011 [US3] Verify pause timers, food safety, recovery/viewpoint preservation, restart reset and mode isolation.

## Closure

- [x] T012 Run appropriate automated tests and Unity compilation; document actual results and failures.
- [ ] T013 Manually validate Editor, Android and Quest controls, HUD, comfort, performance, flight and original mission; distinguish pending checks.
- [x] T014 Update `docs/ai-usage.md` and relevant validation records with actual work and evidence.

Dependencies: T002 -> T003-T005 -> T006-T008 -> T009 -> T010-T011 -> T012-T014. Independently test each coherent step; Feature 009 supplies finite-day completion later.

Historical first increment on T003: appended the enum value only; catalog label, menu and mode lifecycle remain pending. Unity script recompilation completed without errors on 2026-12-03. No gameplay or device test was run.


## Implementation evidence - 2026-12-03

- T002: FlightPrototype was active, clean and stopped; session catalog, seven portions, 20 candidates, distribution and refuge references were inspected through Pipeline.
- T003?T004: Survival enum/catalog entry, Foraging label and session transitions implemented; scene/catalog saved through Editor. End-to-end mode acceptance remains open.
- T006?T011: condition/activity, HUD, smoothed flight modifiers and Survival-only food respawn implemented and wired. Their integration and acceptance are not yet verified. T005 remains open, as do the dependent acceptance tasks.
- Unity script recompilation succeeded before the final neutral-flight adjustment and extraction of the condition math. Those later changes require a fresh Unity compilation.
- Offline tests: 10 condition-rule checks and the 19 existing food-selector checks passed. They do not cover Unity physics, full lifecycle, new respawn placement or flight modifiers.
- Editor Play Mode start was acknowledged, then Pipeline lost its instance; no gameplay result was obtained and current Play Mode state could not be confirmed. Physical Android and Quest checks remain pending.


## Runtime diagnosis follow-up - 2026-12-03

Full Console traces and Editor.log were inspected against HEAD (Week 9 checkpoint 293012c). The failing sequence follows forced script compilation/domain reload during an existing Play session:

- BirdMotor.Tick line 75 dereferences `dynamics`; the serialized controller/reference checks pass but the non-serializable FlightDynamics object created only in Awake is lost on live assembly reload. Its initialization was already Awake-based in Week 9. No evidence of a missing serialized motor/refuge reference was found.
- Both InputActionMap assertions originate in unchanged QuestFlightInput.Update line 51, after the same reload, when a cached map is enabled against invalid InputActionState. Normal mode gating was not identified as the cause from these traces.
- Session Menu KeyNotFoundException originates in XRI 3.3.2 TrackedDeviceGraphicRaycaster.OnDisable line 335: a static dictionary is indexed with the live raycaster. The dictionary is populated in Awake, and the reload invalidates that registration. The package source confirms this lifecycle mismatch; no package upgrade or exception suppression was applied.
- Persistent allocation warning occurs in Begin MonoManager ReloadAssembly. Allocation stack traces were disabled, so the allocating owner is unknown. A Survival-specific allocation leak is not established.
- Pipeline local Editor config has AutoStart=false. Its server stops at domain reload and does not return automatically. A fresh Play entry was acknowledged, then the server disappeared; `unity status --until-ready` ended with STATUS_PIPELINE_LOAD_PENDING. No new runtime exception appeared in the available log after that clean entry, but gameplay was not observed directly and exit was not confirmed.

Final existing source was compiled successfully at 12:36 UTC (Assembly-CSharp.dll is newer than the final source edits; log reports Tundra build success and no C# compiler errors). No production source or scene was changed in this diagnostic increment to avoid another unobserved reload during Play. Scene was dirty at inspection and was not saved over.

The 10 offline condition checks and 19 food-selector checks passed again. New `tests/Feature008/runtime-checks.cs` and `flight-checks.cs` prepare real-component and dynamics checks; neither has run. They are outside Assets and do not trigger project recompilation. Full mode, HUD, feeding, activity, respawn, pause/restart, recovery, viewpoint and device acceptance remain open. Direct server restart was requested from the operator; no successful restart has yet been confirmed.

Static follow-up to verify when reconnected: neutral forward-speed cap differs from Week 9 after a wingbeat exceeds the limit, and same-frame pause may retain the frame's previously computed deltaTime. These need focused tests/corrections; they are separate from the reported reload exceptions. Keep the Predefined Missions submenu pending until runtime validation is stable.


## Integration validation after server restart - 2026-12-03

This section supersedes earlier pending compilation/Editor statements; physical-device acceptance remains open.

### Confirmed causes and corrective scope

The operator restarted Pipeline. The fresh session was advancing (frameCount and playerLoopTicking confirmed), with initialized motor dynamics/controller and no new runtime errors. Fresh exits also produced no XRI dictionary exception. This confirms live assembly reload, rather than a broken serialized reference or normal session mode transition, as the failing context of the reported motor/input/UI sequence. No arbitrary motor null guard, package-source patch, adapter rewrite or exception suppression was introduced. Mid-session forced assembly reload remains unsupported: stop Play before forcing compilation.

Through Editor APIs, local Pipeline AutoStart was enabled, and the Editor preference ScriptCompilationDuringPlay was changed from RecompileAndContinuePlaying to RecompileAfterFinishedPlaying. These development-tool settings prevent ordinary source edits from recreating the stale live session and allow Pipeline reconnection. Neither setting changes the game's XR/URP configuration or build profiles.

Confirmed code corrections:
- FlightDynamics restores the original forward impulse cap at neutral modifiers; Survival overspeed decays gradually without new wingbeats increasing it beyond that envelope. The reduced ascent cap now constrains new impulses while existing ascent decays naturally under gravity.
- SurvivalCondition and SurvivalFoodRespawn explicitly freeze at timeScale=0, including the frame that activates pause (whose deltaTime still belongs to that frame).
- SurvivalHud restores scale, anchors and pivot on camera/platform transitions and uses a screen scaler. Only its own canvas is moved; tracked camera transforms are never assigned.
- GameplayMenu implements Predefined Missions -> Foraging Mission and Back navigation. ScenarioCatalog.asset label updated through Editor; serialized enum values remain 0,1,2.

### Executed checks and results

- Final production scripts recompiled successfully after the menu/HUD changes, failed=false, compilationFailed=false, errors=[]. Final Editor is ready, stopped, not compiling.
- `tests/Feature008/flight-checks.cs`: 308 dynamics assertions passed: takeoff, configured climb cap, sustained climb with prototype modifiers, accepted beats, neutral forward cap, bounded velocity change, reset. The climb comparison isolates the total-speed cap because horizontal/vertical speed tradeoffs invalidate a naive comparison of one vertical component.
- `tests/Feature008/runtime-checks.cs`: 26 checks passed using real scene components and CharacterController. Includes all modes, 5-7 food availability, three real proximity collections, rejection of recovery teleport as mission completion, actual gravity-driven landing at the raised refuge, feeding, restart, pause/resume, safe respawn, preserved untouched food and neutral mode exits. Teleports are test setup only; completion is checked through subsequent actual controller displacement/ground contact.
- `tests/Feature008/activity-checks.cs`: 8 checks passed for actual grounded rest, hunger during rest, faster refuge recovery, ground movement cost, airborne glide cost, accepted wingbeat cost, HUD text, presentation switching and state preservation.
- `tests/Feature008/respawn-and-ui-checks.cs`: 145 assertions passed in the tested six-available-portion session: submenu navigation and actual mission start, repeated placement validation/separation, no-valid-location retry, immediate pause suspension. Candidate eligibility changes used by tests were transient and restored, with no scene save.
- Real Player-loop pause for 81.1 seconds left hunger, energy and the pending 35-second respawn timer unchanged; resume succeeded. Natural scaled-time respawn then completed, with the observed unconsumed portion unmoved.
- First/third-person anchor changes preserved conditions and tracked camera local pose (programmatic check; device comfort not assessed). Android presentation capture visually confirmed both condition values and warning away from the central field of view.
- Offline suites rerun: 10 condition-rule and 19 original selector checks passed.
- Final Console query since pre-test cursor 12 returned no new warnings/errors; ground truth: consoleErrors=0, consoleWarnings=0, compilationFailed=false. The historic six errors remain in Pipeline's retained buffer, not new runtime events. No new persistent allocation warning appeared in the inspected normal compile/Play/exit sequence. Its original allocation owner remains unknown without allocator stack traces.

### Preservation and pending acceptance

No changes were made to input adapters, camera/HMD compensation, posture/lean/yaw-follow/recenter, audio, Blender assets, colliders, XR/URP settings or Foundation smoke scene. Scene diff remains the previously integrated 84 added lines only. The already-dirty open scene was deliberately not saved over in this increment; no new scene component or serialized wiring was needed. Catalog label is saved.

Condition/activity classification stays in the focused condition component plus pure SurvivalConditionMath helper; food respawn and HUD remain separate. No extra activity-manager hierarchy was introduced. This is a pragmatic consolidation of the plan's proposed observation/modifier responsibilities, not a claim that each proposed role is a separate MonoBehaviour.

T008 and T013 remain open for physical Android/Quest HUD legibility, touch and ray interactions, first/third-person comfort, HMD/recenter/lean behavior, measured performance and complete original-mode regression. Editor-controlled calls and captures do not certify these. No gameplay/runtime blocker was reproduced in fresh sessions; hot recompilation of an active session is not supported. Features 009/010, APK builds, staging, commits and pushes were not performed.


## Gameplay balancing and HUD refinement - 2026-12-04

- [x] T015 Measure actual condition/modifier state and movement; calibrate Inspector curves and verify gradual restoration after real feeding.
- [x] T016 Replace plain conditions with compact bars, percentages and background; gate warning on meaningful applied penalties and change only Survival's touch label to Restart Session. Editor captures inspected; physical HUD acceptance remains in T008/T013.
- [x] T017 Inspect all 20 food points; relocate unsafe outer points through Editor and save common placement safety settings (see Feature 007 validation).
- [x] T018 Verify reduced-capability approach/collection at all candidates, controlled routes, original mission, lifecycle and respawn regressions.

### Cause and implementation

The student manually observed weak effects and a warning at Hunger 21 / Energy 100. The previous linear formula gave all modifiers 0.958 there, below its warning threshold 0.97, so the persistent warning was correct for the old formula, not stale feedback. There was no healthy plateau. At maximum hunger the old targets were only 0.8; max(hunger, energy deficit) also meant energy introduced no extra penalty when hunger was already maximum. The unchanged 3 m/s total-vector cap masked much of the impulse/climb difference: the recorded old 3-second repeated-wingbeat trial rose 6.13 m at H100 versus 6.22 m healthy.

Inspector curves now provide a 0-30 healthy plateau and keyframes below. Low energy multiplies the curve result by up to a further 15% penalty below 30 energy. Floors are speed=0.50, wing=0.55, climb=0.50; smoothing is 0.10 factor units/second; warning requires more than a 5% penalty in the actually applied motor values. TargetFlightModifiers and AppliedFlightModifiers expose the runtime distinction. Wing effectiveness scales its impulse once, while climb has a separate ascent cap; stacking both into one impulse was removed to retain useful takeoff/climbing. Speed modifiers now affect the total flight-speed cap as well as forward speed, with bounded decay of an existing overspeed; neutral modes retain the previous motor rules. All values are configurable gameplay parameters, not biological evidence.

| Hunger | Speed factor | Wing factor | Climb factor |
|---|---|---|---|
| 0-30 | 1.00 | 1.00 | 1.00 |
| 50 | 0.95 | 0.95 | 0.90 |
| 75 | 0.80 | 0.80 | 0.70 |
| 100 | 0.65 | 0.65 | 0.50 |

### Measured movement after balancing

Trials used the same real BirdMotor and CharacterController in the same scene, start (0,5,-10), full throttle, 20 ms steps, one accepted wingbeat every 0.3 s over 3 simulated seconds. Target and applied factors were settled first while holding condition values fixed. All final measurement trials recorded zero collision frames; this isolates conditions from obstacles/boundary. These measurements establish actual movement differences, not subjective perceptibility or comfort.

| Hunger / Energy | Applied speed / wing / climb | Maximum actual speed (m/s) | Horizontal distance (m) | Height gained (m) |
|---|---|---|---|---|
| 0 / 100 | 1 / 1 / 1 | 3.000 | 5.782 | 6.215 |
| 21 / 100 | 1 / 1 / 1 | 3.000 | 5.782 | 6.215 |
| 50 / 100 | 0.95 / 0.95 / 0.9 | 2.850 | 5.714 | 5.748 |
| 75 / 100 | 0.8 / 0.8 / 0.7 | 2.400 | 5.155 | 4.518 |
| 100 / 100 | 0.65 / 0.65 / 0.5 | 1.950 | 4.552 | 3.181 |
| 100 / 0 | 0.5525 / 0.5525 / 0.5 | 1.657 | 3.739 | 2.862 |
| 0 / 0 | 0.85 / 0.85 / 0.85 | 2.550 | 5.057 | 5.204 |

Maximum-speed percentages are limits, not guarantees that every trajectory's average horizontal displacement scales by that exact percentage: acceleration, gravity, wingbeat cadence and vector direction still matter. In a separate controlled beat probe, the measured vertical-speed increase including gravity was 1.960 m/s healthy, 1.260 m/s H100/E100 and 1.065 m/s H100/E0.

Real feeding from H49 to H21 restored all applied modifiers exactly to 1 and cleared the warning after approximately 5.02 simulated seconds at the configured smoothing rate. Tests cover H0, H21 and H30 at full energy. Even H100/E0 retained positive sustained climb at two beats/second (3.864 m over 6 simulated seconds); a direct worst-case modifier change without a beat changed velocity by 0.045 m/s in a 20 ms step. These checks do not certify VR comfort or human control cadence.

HUD now has two bars with percentages and a subtle green background, outside the central field of view. Warning reads actual applied motor penalties, so it may correctly remain briefly during smooth recovery, and clears at healthy settled conditions. The existing touch restart Text reference is reused; original mission label and objective HUD remain unchanged. [Healthy HUD](../../tests/Feature008/hud-healthy.png) and [poor-condition HUD](../../tests/Feature008/hud-poor.png) were captured from an advancing Android-style Editor presentation and inspected. Device readability remains pending.

### Accessibility, validation and limits

Seven outer feeding markers (01,02,03,04,05,11,20) were moved to nearby suitable sites inside the soft-boundary start. Hard radius stays 60 m, soft width 10 m, food safety inset 11.5 m, collection radius 0.3 m. All 20 markers and GUID references are retained. The complete per-point causes, saved coordinates, geometric checks and actual approach/ground-route results are in [Feature 007 tasks](../007-dynamic-food-distribution/tasks.md#food-accessibility-correction-and-validation---2026-12-04). Initial distribution and Survival respawn use the same validated points and safety inset; untouched food is not moved.

Final compilation passed with failed=false/errors=[] before final Play tests. Test groups passed: 308 flight checks; 26 real-component mission/lifecycle checks; 8 activity checks (updated to the bar HUD); 12 balancing/HUD assertions; 145 respawn/UI checks in the tested six-available setup; 40/40 local approach/collection probes; 20/20 controlled ground-route collections. Offline condition/selector suites were also rerun. Editor scene save returned saved=True/dirty=False with 20 points and expected Inspector floors/inset, and Editor is stopped.

One Pipeline capture request used a path outside the Unity project and logged a command-validation error, triggering Editor Error Pause. It was corrected, Play resumed, the advancing state and healthy/poor values were checked, and valid captures were produced. This is a tooling error retained in Console, not a gameplay exception; no recurring runtime exceptions were observed. An earlier XR asset import timestamp warning remains historical; XR/URP configuration was not intentionally edited. Two temporary screenshot assets under Assets/Temp were removed through AssetDatabase after evidence copies were retained outside Assets. No unrelated assets were removed.

Evidence: [old actual movement](../../tests/Feature008/flight-before.json), [new actual movement](../../tests/Feature008/flight-after.json), [test scripts and accessibility evidence](../../tests/Feature008/). No camera tracking, HMD compensation, input/recovery behavior, Blender asset or build-profile change was made. Existing local changes, including the XR sample prefab, were preserved. Physical Android/Quest tests of perceived difference, touch/ray use, HUD, comfort and all corrected routes remain pending. Features 009/010, APK builds, stage, commit and push remain outside this correction.

## Final refinement evidence - 2026-12-05

The student authorized implementation and reported existing Editor functionality. Pipeline inspection found FlightPrototype stopped/clean, Unity 6000.3.25f1, Input System 1.20.0, XRI 3.3.2 and OpenXR 1.17.0; dependencies/configuration unchanged. Both existing HapticImpulsePlayers reference the existing XRI Default Input Actions. No new action map or SDK.

### Energy: exact formula, units and estimates

`E_next = Clamp(E + rate * Time.deltaTime, 0, 100)` during active Survival. Successful feeding applies `Clamp(E + foodEnergyRecovery,0,100)`. Rates are condition points per active second (1 point = 1% of the 0-100 scale). Existing actual-motion/grounded/accepted-wingbeat classification and one-second wingbeat observation window are unchanged. Rates below were confirmed in serialized Inspector fields, not just source defaults.

| Activity | Original rate | Final rate |
|---|---:|---:|
| Active wingbeats | -.32 | -.65 |
| Gliding | -.08 | -.10 |
| Ground movement | -.04 | -.05 |
| Stationary grounded rest | +.20 | +.80 |
| Stationary grounded refuge rest | +.45 | +1.40 |
| Successful feeding | +5 points/portion | +5 points/portion |

Analytic estimates, NOT measured gameplay depletion tests, assuming continuous activity without feeding/rest: wingbeats 100 to 30 was 218.75s, now 107.69s; 100 to 20 was 250s, now 123.08s; 100 to 0 was 312.5s, now 153.85s. Gliding uses 30 points in 300s versus 24 previously; ground movement uses 15 versus 12. Resting 20-40s recovers 16-32 points (previously 4-8); refuge recovers 28-56 (previously 9-18), limited by 100. Recovery 30 to 100 takes 87.5s normally / 50s at refuge, previously 350s / 155.56s. Mixed wingbeat/glide activity changes these estimates.

Existing low-energy factor is unchanged: `1 - .15 * InverseLerp(30,0,E)`, multiplying existing hunger targets before their existing safety floors and smoothing. At E=20 this contributes .95, at E=0 .85; floors still bound the combined effect. Hunger rates/curves, wingbeat physics, control floors and all food/candidate/boundary settings remain unchanged.

### Critical hunger and summary

On Gameplay Session, CriticalHunger observes SessionClock.Advanced after statistics. Enabled by default; threshold 100%, tolerance .001, maximum episode 150 active seconds, warning after 60, recovery strictly below 90. An episode persists in the 90-100 band; going below 90 clears its continuous timer. It is not cumulative across recovered episodes. Pause produces no clock steps; recovery/view changes do not reset it. Begin/restart/menu clear it. A contextual warning plus remaining time replaces the existing warning text only while critical; the compact panel remains.

Expiry uses the existing safe session stop, shared by Nightfall/CriticalHunger reasons: snapshot statistics, stop clock/condition/respawn/collection/input, disable motor ticking, preserve tracking/environment. Summary title/feedback distinguishes early termination; Restart Session and Main Menu remain. No death, forced fall, camera transform or return-to-refuge requirement. Configurable gameplay abstraction, not a biological survival claim. Exploration/Foraging do not start the monitor.

### Essential checks actually performed

- Final stopped Unity compilation: completed, failed=false, compilationFailed=false, errors=[]. Pipeline added CriticalHunger and GameplayHapticFeedback to the existing Gameplay Session object and wired HUD, motor, clock/condition, seven food portions and both existing haptic players. [Integration evidence](../../tests/Feature008/refinements-integration.json).
- One Play Mode smoke sequence, 427 advancing frames: critical maximum temporarily 2.5s / warning .75s; initial hunger 100 did not immediately end; warning observed; four paused frames preserved clock/critical values; early termination at 2.5094s recorded CriticalHunger reason, retained statistics and stopped motor/condition/clock/haptics. Restart reset clock/critical/summary and re-enabled motor. With failure temporarily disabled and restarted day duration 2s, normal Nightfall completion succeeded. [Raw smoke evidence](../../tests/Feature008/refinements-smoke.json).
- Both XR node devices were invalid/absent. Configured-output pulse returned false, absent-output call did not throw, and haptic output was gated after completion. This does not establish physical impulse delivery or intensity.
- Console query after smoke: entries=[], error count 0, ground-truth errors/warnings 0. First helper submission had a delegate-type compilation error in the eval-only test script (System.Action versus EditorApplication.CallbackFunction); no gameplay ran in that submission. Corrected helper then ran the single smoke sequence. Project compilation itself passed; this was instrumentation, not a game runtime exception.
- Independently verified final serialized defaults: clock 300; critical enabled/100/90/.001/150/60; rates as above; haptic enabled/.12 cooldown, 2 controller refs and 7 food refs. Sky restored to WoodlandDaySky, Play stopped, scene saved clean. [Final evidence](../../tests/Feature008/refinements-final.json).

No full five-minute, actual energy depletion, feeding/recovery/viewpoint regression or physical-device test was run. Existing records remain; T018 and Feature 002 T023 stay open.

### Changed files and manual checks

Runtime: SurvivalCondition (rates); new CriticalHunger and GameplayHapticFeedback (+ generated .meta); GameplaySession (monitor/haptic gating and common end flow); SurvivalStatistics (end reason); SessionSummary and GameplayMenu (reason presentation); SurvivalHud (critical warning); BirdMotor (only accepted-wingbeat/takeoff/landing observation events). Scene: existing Gameplay Session gained two components/references; existing SurvivalHud reference updated; condition rates saved. No flight dynamics, camera, Android button fix, food locations, environment, XR/input asset or Blender changes.

Documentation: existing Feature 008 spec/plan/tasks, Feature 009 spec/tasks/integration record, Feature 002 spec/plan/tasks, existing roadmap and AI usage. Helpers/evidence outside Assets: tests/Feature008/refinements-inspect.cs, refinements-integrate.cs, refinements-smoke.cs, refinements-verify.cs, refinements-integration.json, refinements-smoke.json, refinements-final.json. No new numbered specification or installer.

For Android/Quest: start Survival and alternate frequent accepted wingbeats, gliding, ground walking, ordinary rest and refuge rest; compare Energy trends to these analytic estimates. Starting at 100 Hunger, inspect warning after 60s and remaining 90s; feeding below 90 must clear it, while no feeding ends near 150s. Pause/resume; use recovery/view changes during the episode; restart from early summary and check clean values. Disable CriticalHunger.Failure Enabled temporarily to test full nightfall, then re-enable. Check Exploration/Foraging remain unaffected, the safe-area Pause button and HUD do not overlap, and existing three-food/physical-return flow still works. On Quest, test takeoff, repeated accepted wingbeats, landing and eating for short pulses; pause/end must prevent output. Tune GameplayHapticFeedback per-event amplitude/duration and cooldown, or disable Haptics Enabled. Physical pulse feel, HUD readability, comfort and regressions are pending student checks. No APK, stage, commit or push.

## Progressive energy penalty follow-up - 2026-12-05

This user-authorized follow-up supersedes the earlier linear energy penalty (starts below 30%, max 15%) without changing energy consumption/recovery rates. Existing configuration could represent only a straight line, so the smallest runtime change replaces that evaluation with an Inspector AnimationCurve, X=Energy 0-100 and Y=fractional performance penalty. Maximum Energy Penalty is now .35 (35%). No flight motor/dynamics or hunger curve changes.

| Energy | Penalty | Energy factor before hunger/floors |
|---|---:|---:|
| 90-100% | 0% | 1.00 |
| 80% | 5% | .95 |
| 60% | 12% | .88 |
| 40% | 20% | .80 |
| 20% | 25% | .75 |
| 10% | 30% | .70 |
| 0% | 35% | .65 |

Serialized configuration on Gameplay Session -> SurvivalCondition: Energy Penalty has eight keys with clamped-auto tangents, no penalty above 90, smooth monotonic interpolation, Maximum Energy Penalty=.35. Formula: `energyFactor = 1 - Clamp(energyPenalty.Evaluate(Energy),0,maximumEnergyPenalty)`; each target remains `Clamp(existingHungerCurve(Hunger)*energyFactor,existingFloor,1)`. Floors are unchanged: speed .50, wingbeat .55, climbing .50. Modifier MoveTowards rate stays .10/second. Thus the worst combined hunger/energy target remains bounded, with the existing minimum movement/takeoff capability. At healthy hunger, energy 0 targets .65 for all three; at hunger 100 and energy 0, floors bound targets to .50/.55/.50. No new takeoff cap/impulse rules or forced motion.

The HUD warning still uses meaningful APPLIED modifiers, not raw condition/curve targets: more than approximately 5% reduction (existing .05 threshold/tolerance). At exactly 5% it remains off unless another applied modifier exceeds that penalty. StopSurvival still restores all modifiers to one. Energy rates remain -.65/-.10/-.05, rest +.8, refuge +1.4 points/s; feeding +5. Critical hunger 100/90/.001/150/60, haptics, food, day cycle, camera/input and Android UI remain unchanged.

Essential evidence: Unity compilation completed without errors. Pipeline configured/saved the curve, verified all eight target values and monotonic bounded integer samples, existing floors/smoothing/warning and unchanged rates. [Curve evidence](../../tests/Feature008/progressive-fatigue-evidence.json), [integration helper](../../tests/Feature008/progressive-fatigue-integrate.cs). Final scene stopped/saved clean, refs valid, default session 300 and critical 150/60 enabled: [final evidence](../../tests/Feature008/fatigue-menu-final.json). No new Play Mode/flight-perception, feeding-recovery, combined-condition reachability or device test is claimed; student gameplay acceptance remains T018.

Changed for this follow-up: SurvivalCondition.cs (curve/configuration and evaluation), GameplayMenu.cs (separate VR fix documented under Feature 006), FlightPrototype.unity (serialized energy curve/cap), existing Feature 006/008 records, Feature 009 summary placement note and AI usage. Helpers outside Assets: fatigue-menu-inspect.cs, progressive-fatigue-integrate.cs, fatigue-menu-final.cs and JSON evidence. No new component, numbered specification, refactor, build, stage, commit or push.


## Final pre-commit correction - 2026-12-05

After physical feedback, Android direct Restart was removed and existing Keyboard/Quest/Touch restart UnityEvents were rewired through GameplaySession.Restart (all three targets verified in Editor). Pause and summary keep central restart; mission completion keeps its existing Quest request chain, now reaching the session lifecycle. Removed only obsolete SurvivalHud restart-label presentation. No changes to condition math, rates, critical hunger, respawn or session transitions. Live curve values remain energy 100/90/80/60/40/20/10/0 -> penalty 0/0/.05/.12/.20/.25/.30/.35. Stopped Unity compilation passed; UI geometry/reference checks are recorded in Feature 006. Physical mode/restart acceptance remains pending; no previous pending device task is closed.


## Human Quest demonstration evidence update

The student supplied physical Quest 2 recordings labelled [full five-minute Survival](https://youtu.be/oeDSuj1336I) and [critical hunger](https://youtu.be/ajJuo8wYfi0). These demonstrate the current Survival implementation; no additional acceptance checkbox is closed from the links alone. Intermittent right-trigger fallback, initial X recenter required for lean and apparently functional preliminary haptics remain human-reported observations, without diagnosed causes. Latest Pause-button/main-menu positioning, full control/haptic/comfort/regression acceptance and Android recordings remain pending. Codex only updated documentation; it did not inspect the video contents or run new tests. See [Week 10 AI evidence](../../docs/ai-evidence/selected-excerpts.md#e22--human-physical-observations-and-quest-recordings).
