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

## Cross-cutting

- [x] T011 Inventory existing environment assets and missing resources in `specs/006-gameplay-modes/asset-audit.md`.
- [x] T012 Document future scope in `specs/006-gameplay-modes/roadmap.md`.
- [ ] T013 Compile and verify mode transitions, mission reset, existing input, scene references and profile regression; record evidence in `specs/006-gameplay-modes/tasks.md`.

## Current evidence and outstanding validation

Implementation checkboxes T004-T009 describe code and the user's report that the menu was integrated and visible in the Editor. They do not certify that the scene was saved or that every flow works on a device. `ScenarioCatalog`, `GameplaySession`, `GameplayMenu`, `MissionFeedback`, `MenuInstructions` and platform input adapters provide the current implementation. UI refinements include the Blackbird: First Flight title, Inspector-editable appearance parameters, pause HUD suppression and explicit touch-input/canvas gating. See [architecture review](architecture-review.md) for responsibilities and known limitations.

- The user reported that the main and pause menus were visible in the Editor. Full transitions, mission completion and current input gating have not been independently verified in this session.
- Unity compilation was previously successful before the most recent touch/UI changes; an independent .NET 10 compile against installed Unity assemblies passed afterward, but is not Unity compilation or Play Mode validation.
- `FoundationBuildGuard.ValidateActive()` previously reported no error for the then-active profile only. Other profile and current build remain unverified.
- T010 remains open for physical Quest readability, interaction, tracking and comfort and Android touch, multitouch and interruption tests.
- T013 remains open for current Unity compilation and focused Editor regression including both modes, pause, restart, return-to-menu, HUD and controls, references and profile policy. No APK build was performed.
- The CollectionFeedback hierarchy and pre-existing XR/settings changes are retained; no installer rerun is necessary for code-only updates.

## Week 9 checkpoint reconciliation

The student reports that the current application is usable in manual Editor testing.
This supports integration and basic usability, but does not establish that every transition,
held-input edge case or profile was tested. A later Unity recompile reported no errors for
the bird presentation update; it does not replace the complete T013 regression. Quest
and Android physical validation in T010 and the remaining T013 checks stay open. The
current Android OpenXR and URP settings differ from the last commit and require profile
validation before a future build.
