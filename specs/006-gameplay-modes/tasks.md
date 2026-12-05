# Tasks: Cross-Platform Gameplay Modes

## Setup and foundation

- [x] T001 Inspect project version, package manifest and lock, Git status, existing SDD and relevant code in `BirdLifeSimulator/`.
- [x] T002 Define acceptance and implementation approach in `specs/006-gameplay-modes/spec.md` and `specs/006-gameplay-modes/plan.md`.
- [x] T003 Inspect active profile policy using `BirdLifeSimulator/Assets/Foundation/Editor/FoundationBuildGuard.cs` without changing XR configuration.

## User Story 1: Choose an activity

- [x] T004 [US1] Add minimal independent session configuration in `BirdLifeSimulator/Assets/Gameplay/`.
- [x] T005 [US1] Add main menu and mode selection to `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity` using Editor tooling.
- [x] T006 [US1] Integrate Free Exploration and the existing mission in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.

## User Story 2: Control a session

- [x] T007 [US2] Add pause, resume, restart and return navigation and safe state reset in `BirdLifeSimulator/Assets/Gameplay/Runtime/`.
- [x] T008 [US2] Gate flight input and clear held state across menu transitions in `BirdLifeSimulator/Assets/Flight/Input/Adapters/`.

## User Story 3: Understand controls

- [x] T009 [US3] Add platform-specific instructions and XR/touch/mouse UI in `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity`.
- [ ] T010 [US3] Verify physical Quest readability, ray interactions and comfort; verify touch and interruption behavior on Android; record results in `specs/006-gameplay-modes/tasks.md`.
  - [x] Quest text and rays usable; Android touch and menu interactions work in manual tests on 2026-11-29.
  - [ ] Formal comfort evaluation and Android interruption/multitouch checks remain; verify Android layout across devices and consistent Quest pause alignment.

## Cross-cutting

- [x] T011 Inventory existing environment assets and missing resources in `specs/006-gameplay-modes/asset-audit.md`.
- [x] T012 Document future scope in `specs/006-gameplay-modes/roadmap.md`.
- [ ] T013 Compile and verify mode transitions, mission reset, existing input, scene references and profile regression; record evidence in `specs/006-gameplay-modes/tasks.md`.
  - [x] Compilation and scene references inspected; both modes, transitions, restart, HUD and flight controls manually verified on Android and Quest on 2026-11-29.
  - [ ] Exhaustive build-profile regression remains open; Android button visibility and Quest pause alignment corrections were implemented on 2026-12-05 and await physical retesting (see dated records below).

## Current implementation and validation evidence

`ScenarioCatalog`, `GameplaySession`, `GameplayMenu`, `MissionFeedback`, `MenuInstructions` and the platform adapters implement the two modes, menu, input gating and presentation. The scene was integrated and saved; Unity compilation was reported successful. On 2026-11-29 manual Android and Quest 2 testing confirmed both modes, menu and mode selection, pause, resume, restart, return to menu, HUD visibility, flight controls and menu interactions. Quest rays and text were usable, and no new tracking or recentering issue was encountered. These are manual results, not performance measurements.

The previously reported Android menu button issue was investigated and corrected on 2026-12-05 (see below); physical acceptance remains pending. The Quest pause menu occasionally appears off-center while the objective UI does not. Investigate the latter independently of objective UI, HMD compensation and camera tracking. Interruption/multitouch, formal comfort and both profile policies remain open. See [architecture review](architecture-review.md) for module boundaries and prototype tradeoffs.

## Android gameplay menu safe-area correction — 2026-12-05

**Cause:** GameplayMenu builds a ScreenSpaceOverlay Canvas with ScaleWithScreenSize, reference 1280×720 and matchWidthOrHeight=0. Its gameplay panel was anchored/pivoted at the centre, with a fixed (350,310) offset. On wide phone screens the effective Canvas height shrinks; the existing fit scaled panel size but left that vertical offset unchanged. The button therefore extended above the viewport. No Screen.safeArea handling existed. For example, a 2400×1080 viewport yields a 1280×576 Canvas, whose upper edge is at local y=288, below the old button centre y=310. This is a geometric example, not a test of the student's exact phone resolution.

**Correction:** only `BirdLifeSimulator/Assets/Gameplay/Runtime/GameplayMenu.cs` runtime code changed. The screen-space gameplay panel now uses top-right anchors/pivot and converts Screen.safeArea edges from screen pixels to Canvas units, retaining a 16-Canvas-unit inset and its existing 220×76 panel / 200×60 Pause button. It fits down only when needed to remain inside the available safe area. Placement is recalculated while playing, covering resolution/orientation/safe-area changes without a device-specific offset. The shared Running/Paused rule applies identically to Free Exploration, Foraging and Survival.

Static placement inspection: Survival HUD is top-left; existing steering/wingbeat/recovery/restart touch controls are bottom-anchored. New menu placement is top-right. Touch actions, click callbacks, visuals and raycasters are unchanged. Rebuild restores centre anchors for the full menus; XR configuration explicitly restores its original centre anchors, pivot, scale and (350,310) gameplay offset when switching to VR. No tracked camera, gameplay, scene/prefab, input asset or build setting was changed. The existing Quest alignment issue is not fixed by this correction. Safe-area handling here applies to the gameplay menu button, not a redesign of every UI panel.

**Essential checks performed:** Unity 6000.3.25f1; package versions inspected, unchanged. Pipeline reported Play Mode stopped before editing. Final `script recompile_status`: completed, failed=false, compilationFailed=false, errors=[]. Final Editor integration inspection: existing Gameplay Session owns GameplayMenu, session/Quest references remain valid, FlightPrototype remains stopped and clean (dirty=false). [Integration evidence](../../tests/Feature006/android-menu-integration.json); inspection helpers are outside Assets in `tests/Feature006/`. `git diff --check` passed for the modified script. No Play Mode, rendered-layout, simulated-cutout, physical-device or touch interaction test was performed; static separation does not establish layout acceptance on all devices.

**Pending physical Android check:** on the 6.7-inch phone, start each of the three modes and confirm Pause is fully visible/tappable, clear of the HUD and touch controls. Test both supported landscape orientations, display cutout/system-bar insets, pause/resume and return/re-entry. Verify other available resolutions/aspect ratios where practical. Existing interruption/multitouch and Quest tests remain open. No new specification, APK, stage, commit or push.

## Final VR Pause/summary placement correction - 2026-12-05

The student requested the remaining physical Quest pause alignment issue be corrected, with essential compilation/integration checks only. Targeted inspection confirmed GameplayMenu positioned the canvas in Update and then translated it with the observer on every frame. In contrast, the functioning MissionFeedback objective HUD uses LateUpdate camera-local positioning. VRViewpoint applies anchor/HMD compensation in LateUpdate with execution order -1100, after the old menu placement. This provides a concrete timing mismatch and stale-position mechanism; no physical reproduction was attempted in this correction.

Only GameplayMenu runtime placement code changed for this issue. Pause input remains in Update; positioning now runs in LateUpdate after VRViewpoint, detects camera-reference changes and recalculates on every Rebuild/opening. Canvas pivot is explicitly centred. Full menus and Survival summaries are placed along the current viewing direction at the unchanged configurable 1.7m distance / .0015 world scale, with a roll-free readable orientation (camera-up fallback for near-vertical viewing). They retain that world pose while open. Only the small in-flight Pause button retains observer-translation behaviour. Root Gameplay Session is unparented/unit-scale, so open full panels do not inherit bird/HMD motion. New openings after turning, flight, recentering or viewpoint changes resample the current pose. No tracked camera, compensation, movement or recenter logic is modified.

The shared state-based path applies to all three modes; summary uses the same full-panel path. Existing screen-space safe-area LayoutScreenPanel logic, button callbacks, appearance, controller hover hooks, worldCamera and XR/screen raycaster selection are preserved. No new UI system or serialized menu reference is needed.

Essential checks: final stopped Unity compilation completed, failed=false, compilationFailed=false, errors=[]. A temporary preview-scene camera (not tracked HMD) exercised the actual ConfigureCanvas method for Pause and summary at two different positions/rotations: both projected panel centre to viewport (.5,.5), distance 1.7m, with tracked raycaster enabled and screen raycaster disabled. [Projection evidence](../../tests/Feature006/vr-menu-projection-evidence.json), [helper](../../tests/Feature006/vr-menu-projection.cs). This is geometric Editor evidence only, not a Play Mode, physical tracking, stable-open motion or ray-click validation. The temporary preview marked the live scene dirty; after preview disposal the integrated scene was saved clean. Existing menu references remained valid. [Final state](../../tests/Feature008/fatigue-menu-final.json).

Physical Quest acceptance stays open: in Exploration, Foraging and Survival, turn/fly/recenter/change viewpoint, then open Pause and confirm comfortable centring; move/turn the head while it remains open and confirm world stability and ray interaction. Close/reopen while looking elsewhere; check placement is fresh. Check both nightfall and critical-hunger summaries. Confirm Android safe-area Pause remains usable. No APK, stage, commit, push or new specification.


## Final focused corrections after physical feedback - 2026-12-05

Supersedes the previous VR placement follow-up: the student clarified that the original Quest issue concerns the small gameplay Pause BUTTON, and physically reported a main-menu height regression after the full-menu LateUpdate change. That change unnecessarily moved all placement to LateUpdate, replaced camera rotation with roll-free rotation, and removed full-menu observer translation. GameplayMenu now restores the original Update placement, camera rotation and observer translation for main/Pause/summary panels, retaining Android safe-area placement and current navigation. No full-file rollback.

Confirmed Pause-button mechanism: its separate (350,310) panel offset was only translated with the observer, with no view-rotation visibility correction; it could remain outside the view after turning. Only the gameplay Pause button now uses the existing MissionFeedback viewing-region algorithm in LateUpdate: translate with observer; test panel corners against viewport x .05-.95 / y .08-.92; reanchor in camera space when outside. Camera-reference changes/rebuild reset placement; full panels do not use this new branch. Existing XR worldCamera, tracked raycaster and hover/click wiring are retained. The tracked camera and all flight/viewpoint/compensation code are unchanged.

Pipeline first confirmed BuildPipeline.isBuildingPlayer=false, Play stopped, compilation idle and scene clean. Removed TouchFlightCanvas/RestartMission and its Label/OnScreenButton; it was the topmost control, so no inter-control gap remains. Steering, Wingbeat and Reset positions were preserved. The obsolete SurvivalHud restart-label field/renaming code and serialized reference were removed. All three existing restart events now target GameplaySession.Restart rather than FoodMission.RestartMission. Keyboard N and Quest left secondaryButton bindings are unchanged; no new binding. Existing completion VR action remains MissionFeedback -> QuestFlightInput.RequestMissionRestart -> session.Restart; Pause and Survival summary retain session.Restart callbacks.

Essential checks: stopped Unity compilation completed, failed=false, compilationFailed=false, errors=[]. A disposable additive test scene exercised actual ConfigureCanvas/LateUpdate with untracked cameras at first/third-person simulated poses for mode values 0/1/2, then translation and a large view rotation: all six Pause corner visibility checks passed at 70-degree FOV/aspect 1; XR raycaster enabled, screen raycaster disabled. Main/Pause/summary panel centres projected to (.50,.50,1.70), distance 1.7 m, original camera orientation. Temporary scene closed; live scene remained clean. Live serialized inspection confirmed button absent, all three restart targets valid, completion chain preserved and fatigue curve values unchanged. This is geometry/reference evidence, NOT Play Mode, actual viewpoint switching, ray-click or physical Quest/Android validation. No exhaustive regression or APK build.

Pending student device acceptance before commit: Android all three modes without direct Restart, unchanged touch layout/safe-area Pause, restart through Pause/summary; Quest main-menu eye level, Pause button after turns/flight/recenter and in both viewpoints, ray clicks, full Pause and both summary reasons. Gameplay/mode isolation is preserved by unchanged session code; no fresh end-to-end regression is claimed.
