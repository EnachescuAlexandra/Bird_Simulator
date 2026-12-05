# Implementation plan: Feature 009

Unity 6000.3.25f1; URP 17.3.0, Input System 1.20.0, Pipeline 0.9.1-exp.1. No dependency changes.

## Targeted inspection and decisions

FlightPrototype is stopped and clean (Pipeline inspection 2026-12-04). One Directional Light, intensity 1.05, warm colour, rotation (42,322,0); skybox uses Skybox/Panoramic, ambient Trilight. Preserve these values at runtime instead of modifying shared environment assets. Existing unrelated dirty files remain untouched.

- `SessionClock`: active unscaled seconds, pause/reset/stop, normalized progress and hours. Emits actual bounded advanced seconds, then completion, once. Duration/hours on component; defaults 300/6/20.
- `DayCycleProfile`: ScriptableObject with normalized phase boundaries, sun curves, light/sky/ambient gradients, star fade and sky material template.
- `DayCycleController`: references only clock/profile/light. Captures environment before activation; creates one sky material instance; applies profile as clock advances; restores original settings and destroys instance on exit/disable. Reusable without Survival.
- `SurvivalStatistics`: subscribes to clock advancement after condition observation, consumes existing activity/count/proximity, records time-weighted hunger and exclusive activity buckets. Produces a detached result snapshot.
- `SessionSummary`: formats snapshot and deterministic gameplay feedback; existing `GameplayMenu` renders it and navigation.
- `GameplaySession`: starts/stops the above at existing transitions. Completion disables the motor component to suspend locomotion, preserving controller/camera tracking. Restore its prior enabled state before restart/menu reset; no flight dynamics edits.
- `SurvivalHud`: extend the existing compact panel; retain platform canvas behaviour and condition bars.

## Delivery and risks

1. Implement clock, profile/environment shader/controller; compile with lifecycle/statistics/HUD wiring as one coherent integration.
2. Wire existing Gameplay Session object and light through Pipeline, create profile/material assets through Editor, save scene after confirming no pre-existing unsaved edits.
3. Compile and perform one short accelerated smoke session; restore 300 seconds, record results. No repeated Feature 008 tests or five-minute run.

Potential risks: domain reload during Play (edit only when stopped); retaining environment instances on transitions (explicit restore/OnDisable); summary motor suspension (restore state before reset); clipped UI in VR (manual device acceptance). No changes to camera/input/XR settings or food placement. Constitution satisfied: narrow shared gameplay extension and explicit manual/device acceptance boundary.
