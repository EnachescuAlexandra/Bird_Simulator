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
  - [ ] Exhaustive build-profile regression remains open; Android button visibility and Quest pause alignment require correction and retesting.

## Current implementation and validation evidence

`ScenarioCatalog`, `GameplaySession`, `GameplayMenu`, `MissionFeedback`, `MenuInstructions` and the platform adapters implement the two modes, menu, input gating and presentation. The scene was integrated and saved; Unity compilation was reported successful. On 2026-11-29 manual Android and Quest 2 testing confirmed both modes, menu and mode selection, pause, resume, restart, return to menu, HUD visibility, flight controls and menu interactions. Quest rays and text were usable, and no new tracking or recentering issue was encountered. These are manual results, not performance measurements.

Two issues remain: on a 6.7-inch Android phone a menu interaction button is above the visible screen, with the cause not yet investigated; the Quest pause menu occasionally appears off-center while the objective UI does not. Investigate the latter independently of objective UI, HMD compensation and camera tracking. Responsive safe areas, interruption/multitouch, formal comfort and both profile policies remain open. See [architecture review](architecture-review.md) for module boundaries and prototype tradeoffs.
