# Architecture — Week 10 alpha

Implementation baseline: `4f92810`, one woodland scene, shared gameplay for Android and Meta Quest 2, keyboard development input. This describes existing classes and the accepted review's practical tradeoffs; it is not another audit or a claim of full device validation. Exact balancing/configuration is in [survival mechanics](survival-mechanics.md); SDD acceptance stays in Features [008](../specs/008-needs-based-survival/spec.md) and [009](../specs/009-day-cycle-and-session-summary/spec.md).

![System architecture](figures/system-architecture.svg)

The diagram shows selected calls/events with solid arrows and observed motion data with a dashed arrow. `SurvivalCondition` reads motor motion/accepted beats and calls back with modifiers; collection events feed conditions. In the timing section, **SessionClock independently emits Advanced** to `CriticalHunger`, `SurvivalStatistics` and `DayCycleController`. The first two read condition properties directly (as labelled inside their boxes); there is no condition-to-clock call/event. Critical hunger emits `Expired` to session termination. Other orchestration calls, `Completed` and UI/result presentation are omitted for readability, not absent from the implementation.

## Concrete responsibilities and dependencies

| Components | Responsibility / integration |
| --- | --- |
| `KeyboardFlightInput`, `TouchFlightInput`, `QuestFlightInput` | Translate device-specific input/gestures into shared `FlightCommand` submissions. Own platform input lifecycle, not flight equations. Existing restart UnityEvents target `GameplaySession.Restart`. |
| `BirdMotor`, `FlightDynamics`, `FlightTuning` | Motor is the movement authority: resolves commands through dynamics, calls `CharacterController.Move`, handles contacts/boundaries/recovery and reports actual movement/events. Dynamics contains device/scene-independent motion state but uses Unity math/types. Neutral modifiers are default parameters; Survival supplies bounded factors. |
| `VRViewpoint` and Quest posture/input helpers | Existing viewpoint, tracked-rig compensation, lean/yaw-follow and recenter behavior. UI reads the active camera; no new system writes the tracked HMD camera transform. Bird visuals/earthworm animation remain separate. |
| `GameplaySession` | Concrete scene orchestration: validates/selects modes, prepares reset/distribution, gates inputs/haptics, coordinates Pause/Resume/Restart/Menu and both Survival end reasons. It does not calculate needs, draw the sky or place food itself. |
| `SurvivalCondition`, `SurvivalConditionMath` | Condition state, actual-activity observation, food response, curve evaluation/smoothing and neutral cleanup. The pure helper owns clamping/classification rules. Observation and modifier application remain in this one focused component, not separate managers. |
| `CriticalHunger` | Observes `SessionClock.Advanced` and condition values, owns one hysteretic critical episode and emits `Expired`; session owns termination. |
| `FoodCollectible`, `FoodMission`, `FoodDistribution`, `SurvivalFoodRespawn` | Respectively detect/report grounded collection, own the original mission, validate/select placement, and schedule consumed-portion respawns. Both initial placement and respawn use shared validation. Respawn owns timers, not placement geometry. |
| `SessionClock` | Independent active-play elapsed/progress/virtual time, pause/reset and `Advanced`/`Completed` events. No bird, mission or Survival dependency. |
| `DayCycleController`, `DayCycleProfile` | Reusable clock-driven environment presentation and serialized visual data. Depends on clock/profile/light, not motor, food or conditions. Instances/restores the sky material and original environment. |
| `SurvivalStatistics`, `SurvivalSessionResult` | Integrate clock steps and existing condition activity into one result object; finish detaches recording and records final values. No additional activity classifier. |
| `SurvivalHud`, `MissionFeedback`, `SessionSummary`, `GameplayMenu` | Compact conditions/time, original mission HUD, result text/rule feedback, and shared runtime uGUI navigation. Menu calls session operations; screen safe-area and XR raycaster branches remain presentation concerns. |
| `GameplayHapticFeedback` | Separate gameplay-to-XRI bridge. Subscribes to actual motor/food events, filters/gates/cools down impulses and calls existing controller players. No movement decisions or dependency on Survival. |

Principal source folders: [Flight runtime](../BirdLifeSimulator/Assets/Flight/Runtime), [Gameplay runtime](../BirdLifeSimulator/Assets/Gameplay/Runtime), [day-cycle data](../BirdLifeSimulator/Assets/Gameplay/DayCycle), [sky shader](../BirdLifeSimulator/Assets/Gameplay/Shaders/DayCycleSky.shader). Existing spatial ambience is independent of these new systems.

## Patterns actually present

| Pattern / qualified description | Concrete evidence |
| --- | --- |
| Observer | `FoodCollectible.Collected` feeds mission/conditions/respawn/haptics. `SessionClock.Advanced` feeds day presentation/statistics/critical hunger; `Completed` and `CriticalHunger.Expired` feed session termination. Begin/stop and enable/disable methods pair subscriptions with cleanup. |
| Adapter | The three platform input components translate distinct device controls into `FlightCommand` for the same `BirdMotor`; the haptic bridge translates gameplay events into XRI impulses. This is a practical adapter role, not a formal interface hierarchy for every subsystem. |
| Mediator-like orchestration | `GameplaySession.StartMode`, `Pause`, `Resume`, `Restart`, `ReturnToMenu`, `EndSurvival` coordinate concrete components. It resembles a mediator but collaborators still reference each other; it is not a decoupled Mediator framework. |
| Snapshot/result object | `SurvivalStatistics.Finish` stops observation and returns a detached `SurvivalSessionResult`, then `SessionSummary.Show` retains it. It is not immutable or a Memento/undo system. |

`FoodMission.MissionState`, `SurvivalCondition.Activity`, mode enums and session booleans implement **state-based behavior**, not the formal State pattern with polymorphic state objects. Inspector/ScriptableObject configuration is **data-driven design**; scene components and the separate visual hierarchy are **composition/separation of concerns**. Neither should be relabelled as a GoF pattern. There is no difficulty Strategy implementation, persistence repository or dependency-injection framework.

## SOLID assessment and current tradeoffs

Responsibilities have useful boundaries: device APIs stay in input/haptic components; food detection does not decide mission completion; clock/environment are independent of Survival; UI does not move the bird. New event consumers can extend feedback without putting XR calls in the motor. Shared commands preserve the same movement rules across platforms.

The alpha intentionally uses concrete serialized dependencies. `GameplaySession` knows platform adapters and mission presentation; `GameplayMenu` builds widgets and navigation in code; `SurvivalCondition` combines state, observation and modifier calculation. These are accepted single-scene tradeoffs, not perfect single-responsibility/dependency-inversion compliance. Adding a mode still needs session logic as well as a catalog entry; `ScenarioCatalog` is not a plug-in mission framework. The clock/result interfaces are events/data, not promises that every system is substitutable. Another layer of managers/interfaces is not currently justified.

Existing input adapters retain some similar lifecycle code because held-input arming is platform-sensitive. Historical Editor installers are authoring utilities, not the runtime composition path; they should not be assumed to reconstruct the final Week 10 scene. Hot recompilation of an active session is not a supported validation path. See the [earlier focused review](../specs/006-gameplay-modes/architecture-review.md) as historical context; its proposed Survival/haptic boundaries have since been implemented.

## Technical debt and potential risks

| Classification | Existing item / boundary |
| --- | --- |
| Technical debt: legacy authoring path | The Feature 006 installer predates the Week 10 scene wiring; it is not a complete installer for the current three-mode/Survival setup. Retain the integrated scene as the current composition path; reconcile the installer in a separately verified task if needed. This is not a demonstrated runtime failure. |
| Potential timing risk, not a confirmed bug | `SessionClock` uses unscaled steps; condition/respawn updates use scaled time. Current pause/run transitions use timeScale 0/1. Non-unit gameplay timeScale or future changes to timing boundaries could make their elapsed-time bases diverge; no new discrepancy was reproduced or root cause inferred here. |
| Optional improvement | Runtime directory grouping could be revisited if the module grows. Existing component responsibilities do not require a directory move; no reorganization is proposed for this alpha milestone. |

Physical Quest observations are tracked separately in [known limitations](../README.md#testing-and-known-limitations): intermittent trigger fallback and recenter-dependent lean are reported behavior, not diagnosed causes. Preliminary haptic operation does not establish complete device acceptance.

## Configuration and small future extensions

Today, rates/curves/floors, failure thresholds, respawn settings, clock duration/hours, statistics thresholds, haptic pulses and UI appearance are serialized Inspector settings. `DayCycleProfile` is already a reusable ScriptableObject for phases, curves, colours, clouds and stars. `ScenarioCatalog` exposes implemented modes and independent habitat/weather labels; those labels do not implement environmental scenarios.

A future `SurvivalDifficultyProfile` ScriptableObject would be suitable for **Easy/Normal/Hard** if it supplies one validated bundle of needs rates, initial values, penalty curves/floors, critical rules and resource settings to the existing components at session start. Currently there is no such asset, selector or application layer. Keep the existing neutral exits and takeoff/floor invariants; avoid changing motor equations or duplicating per-difficulty systems. Versioning/validation and ownership of Inspector overrides would need a defined policy.

| Future extension (not implemented) | Existing integration point / remaining work |
| --- | --- |
| Educational feedback and optional quiz | Consume `SurvivalSessionResult` after summary; separately stored, source-checked local content and deterministic rules. Current feedback is gameplay coaching only. |
| Dry/degraded habitat | Reuse distribution eligibility, availability and respawn delay settings; scenario data/application must still be added. No complete drought environment exists. |
| Weather / seasons | Reuse independent clock/profile/environment presentation; weather state and any safe physical influences need their own validated implementation. No wind API is promised. |
| More predefined missions | Extend catalog and existing session entry points, adding actual mission rules/presentation without duplicating motor/scene. Current lifecycle is concretely coupled to `FoodMission`. |
| Optional result persistence | Serialize a versioned result DTO after completion, outside gameplay/motor. No save/load or durable result store exists. |

Reuse the day cycle in another scene by supplying a `SessionClock`, `DayCycleProfile`, sky template and directional light to `DayCycleController`, then explicitly coordinating `Begin`, `BeginCycle`, pause and `RestoreEnvironment`. Merely adding the controller does not activate a cycle; current `GameplaySession` activates it only for Survival.

## Validation boundary

The accepted review and existing ledgers cover focused static checks, compilation, controlled Editor gameplay and short accelerated smoke tests. New student-reported Quest observations are recorded in the README; haptics appear functional in preliminary physical testing. The final Pause-button and main-menu positioning corrections still have simulated camera geometry/reference evidence only. Final Android/Quest acceptance, UI/rays, full haptic event coverage/comfort, sustained performance and regressions remain pending. Documentation generation does not re-run these tests. See [mechanics evidence](survival-mechanics.md#evidence-and-reproduction) and the [AI disclosure](ai-usage.md).
