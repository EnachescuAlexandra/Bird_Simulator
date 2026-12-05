# Feature 009: Modular Day Cycle and Survival Session Summary

Status: implementation authorized, 2026-12-04. Input: user's Feature 009 request; Feature 008 manually accepted in Editor by the user. Device validation remains separate.

## User scenarios and acceptance

- **US1 / P1 — Experience one day:** starting Survival starts a 300-second active-play day, 06:00–20:00. Sunrise, morning, midday, afternoon, sunset and nightfall have smooth, perceptible lighting and sky transitions; lightweight stars appear late. Terrain remains visible. Duration, hours, phase boundaries, gradients and curves are editable.
- **US2 / P1 — Read time and finish:** the compact condition HUD retains Hunger/Energy and adds phase, HH:mm, remaining MM:ss and day progress. At nightfall locomotion, needs, respawn and time stop without moving the observer or disabling HMD tracking. A summary offers Restart Session and Main Menu, without refuge objective or failure condition.
- **US3 / P1 — Preserve sessions:** pause freezes time/presentation/statistics; resume continues; recovery/view changes preserve time; restart resets all day/statistics state. Menu and other modes restore the exact prior environment. Free Exploration and Foraging remain unlimited and otherwise unchanged.
- **US4 / P2 — Understand the session:** summary reports duration, final/average hunger, remaining energy, food, mutually exclusive active-flight/gliding/rest durations, severe-condition duration and refuge proximity. Paused time is excluded. Concise deterministic feedback describes gameplay, not validated physiology. A result snapshot supports future Feature 010 without implementing it.

## Functional requirements

FR-01: Keep clock, reusable visual profile/controller, statistics and summary presentation separate; the environmental controller must not reference motor, conditions or food mission.
FR-02: Reuse the single directional light and existing menu/input architecture. Use a runtime sky material instance; restore original skybox, light and ambient settings on exit. No camera transform assignments, new packages, paid/downloaded assets, GI/probe updates, extra lights or heavy effects.
FR-03: Consume existing observed activity and food count, use time-weighted hunger and a configurable union of severe hunger/low energy. Capture refuge proximity without mandatory return.
FR-04: Preserve Feature 008 balancing, respawn, candidate locations, physics, XR/URP configuration and unrelated local work. No weather, quiz or difficulty selection.

## Success criteria and verification boundaries

SC-01: Final Unity compilation and serialized integration succeed; default duration is 300 seconds.
SC-02: One accelerated Play Mode session demonstrates advancing frames, countdown, phase presentation updates, automatic completion/statistics, locomotion suspension and exact environment restoration on menu exit.
SC-03: User manually verifies phase appearance/stars, HUD contrast, comfort, pause/restart and existing modes. Android/Quest checks remain open. No full five-minute or exhaustive regression run is requested.

## Assumptions

No moon is required. The six phases use normalized configurable boundaries. Refuge proximity uses the existing condition refuge radius. Gameplay severity defaults to hunger ≥75% or energy ≤20%; these are balancing parameters. Ground movement is recorded separately so all activity buckets partition elapsed time.

## Session termination extension — 2026-12-05

Feature 008 may end Survival early after configurable prolonged critical hunger, as explicitly requested by the student. The same summary and safe locomotion stop path handles Nightfall and CriticalHunger reasons. Duration/statistics are retained, actions remain Restart Session/Main Menu, and the original no-death/no-forced-return rules remain. Nightfall is still available when critical failure is disabled or feeding prevents it. The day clock and environment presentation remain independent of critical-hunger rules.
