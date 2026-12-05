# Tasks: Feature 009

Inputs: [spec](spec.md), [plan](plan.md). Implementation is authorized; no planning approval gate.

- [x] T001 Inspect relevant session/HUD/conditions, Unity/packages and live environment; preserve dirty workspace and verify scene is stopped/clean.
- [x] T002 [US1] Implement `SessionClock.cs`, `DayCycleProfile.cs`, `DayCycleController.cs` and `Shaders/DayCycleSky.shader` under Assets/Gameplay; configurable smooth phases and exact restore.
- [x] T003 [US4] Implement `SurvivalStatistics.cs` and `SessionSummary.cs`; expose existing refuge proximity, exclusive activities, weighted hunger and detached result.
- [x] T004 [US2] Integrate clock/statistics/completion into `GameplaySession.cs`, time HUD into `SurvivalHud.cs`, summary into `GameplayMenu.cs`; preserve existing modes/tracking by design (manual acceptance T008/T009 remains open).
- [x] T005 [US1] Wire and save FlightPrototype components/profile/material through Pipeline; verify serialized references and 300-second default.
- [x] T006 Execute final Unity compilation and one accelerated advancing-frame Play Mode smoke test; record exact evidence. Compilation and countdown/completion/restoration checks passed. Telemetry captured four of six phases; the raw aggregate flag is false because the blocking instrumentation skipped Morning/Midday, not because completion/restoration failed. See validation record; no repeat run.
- [x] T007 Update integration/validation, existing roadmap and AI usage with actual results and pending manual checks.
- [ ] T008 [US1] User manual acceptance: visible sunrise/midday/sunset/nightfall/stars, navigation visibility, HUD contrast, summary/buttons and comfort; pause/resume/restart/recovery/view changes and existing modes; statistics while feeding/flying/gliding/resting.
- [ ] T009 Physical Android and Meta Quest checks of controls, time HUD, summary, visuals and performance.

Dependencies: T001 → T002/T003 → T004 → T005 → T006 → T007; T008/T009 remain manual acceptance. Independent authoring: profile/shader and snapshot formatting; integration is sequential in one shared scene. No Feature 008 retesting or Feature 010 implementation.

## Cloud appearance correction — 2026-12-04

The student manually reports that the day cycle works correctly, but the original clouds disappeared. This does not close the broader T008/T009 acceptance criteria.

- [x] T010 [US1] Identify the original panoramic cloud source, reuse its silhouettes in the procedural shader via a small derived mask, expose colour/opacity/rotation in DayCycleProfile, integrate the profile through Pipeline and perform essential compilation/material-binding checks. See integration record and cloud evidence in tests/Feature009.
- [ ] T011 [US1] Student visual acceptance of restored clouds across sunrise/day/sunset/nightfall, star visibility and mobile/Quest appearance/performance. No new Play Mode or physical-device check was performed for this correction.

- [x] T012 Integrate the authorized Feature 008 CriticalHunger end reason into the existing safe summary/stop path; verify early termination/restart and normal nightfall in the single 2026-12-05 accelerated refinement smoke. Preserve all day visuals and default 300 seconds. See Feature 008 refinement evidence; physical summary/interaction acceptance remains open.
