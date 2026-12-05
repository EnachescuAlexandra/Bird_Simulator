# Implementation Plan: Needs-Based Survival

**Date**: 2026-12-03 | **Spec**: [spec.md](spec.md) | **Branch**: main (existing; no branch change)

## Summary

Deliver Survival incrementally in the existing scene, preserving Free Exploration and the three-food mission. No new package, scene, asset replacement or XR transform changes. Until Feature 009 supplies a clock, Survival is an explicitly unfinished prototype, not a finite-day demonstration.

## Technical Context

Unity 6000.3.25f1; C#, URP 17.3.0, Input System 1.20.0, OpenXR 1.17.0, XR Interaction Toolkit 3.3.2 and Pipeline 0.9.1-exp.1 already present. Android, Quest 2, keyboard/Editor; offline; no persistent storage. Inspect real scene references through Editor before changes and preserve existing uncommitted settings.

## Constitution Check

Pass in design: shared rules and separate input; small verified increments; no added dependency; preserve GUIDs, scene and profiles; separate Editor/simulator and physical device evidence. A meaningful demonstration requires physical comfort and legibility testing, not assumed from compilation.

## Existing integration and design

- `ScenarioCatalog` stores serialized enum values; append Survival without renumbering existing values and preserve the `FoodForSurvival` enum value while presenting it as Foraging Mission. `GameplayMenu` builds the existing UI; inspect catalog asset and layout before editing. `GameplaySession` currently hard-codes mission mode for reset, food activation and resume: extend lifecycle narrowly and ensure failed startup is transactional.
- `FoodMission.TryRestartMission` owns placement, reset and refuge movement. Reuse its validated setup cautiously, but disable its collection rules in Survival and avoid counting teleports as arrivals. `FoodCollectible.Collected`, `SetInteractionPosition`, `SetAvailable` and `ResetCollection` provide reuse points. `FoodDistribution.TryValidate` and selection should be shared for respawn with explicit occupancy, separation and player-forward checks; no full reroll of existing food.
- Add a focused condition component and a separate activity observer. `BirdMotor.IsFlying`, `ActualSpeed`, `AcceptedWingbeats` and `CharacterController.isGrounded` are existing observations; accepted wingbeats are discrete, so define a configurable recent-wingbeat window, reset its baseline on restart, and do not infer rest from absent input. Grounded stationary plus refuge proximity controls restoration.
- Introduce neutral, smoothed bounded modifiers at `BirdMotor`/`FlightDynamics` only after isolated flight tests; no direct velocity clipping caused by a changing cap, forced camera movement or modification of tracked camera. Account for minimum takeoff and climb capability at maximum hunger. Restore neutral effects on every exit and disable.
- A separate condition HUD follows existing cross-platform UI conventions and avoids the central view. Session handles mode lifecycle only. Respawn owns per-portion scaled-time timers and subscriptions. Avoid duplicate managers and avoid changing the existing mission's collection events.
- Feature 009 separately owns clock, visual cycle and session statistics/summary; Feature 010 consumes a versioned statistics snapshot and owns content, deterministic feedback and quiz. Neither requires implementing the other to compile or run; 010 can use a supplied sample snapshot until 009 exists.

## Risks and verification

Current mission reset enables mission listeners and resets all food; partial failures could alter prior state. Respawn must preserve candidate occupancy even after collection, validate physics and avoid forward spawn without moving shared HUD anchors. Flight dynamics clamps velocity: modifiers need gradual target convergence and tests against abrupt deceleration. VR UI and recovery require physical validation. Existing Android menu position and Quest pause alignment are out of scope.

Automated: condition bounds/rates/activity classification, pause and lifecycle, selector occupancy/spacing/no-valid-point retries, neutral and bounded modifier transitions, original mission regressions where feasible. Unity: compile, inspect scene references, play mode transitions and console. Manual: PC, Android touch and Quest rays/HUD/comfort, movement, refuge, respawn, pause/restart/recovery and mode isolation. Do not equate simulator with device validation.

## Academic alignment and December 7 scope

Local README and SDD describe bird-perspective woodland exploration, shared cross-platform interaction, feeding and future educational/environmental work. Supervisor requested implicit needs and effects; this is a gameplay simplification, not a precise physiological model. Both supplied Google documents were inaccessible on 2026-12-03, so direct comparison with their contents remains pending. Demo target: working mode selection, needs and HUD, consumption, safe modifiers and respawn, plus focused regressions on available devices. Prioritize a stable subset if verification is incomplete; do not claim a finished day cycle.

## Final refinement integration — 2026-12-05

CriticalHunger is a focused clock/condition observer, subscribed after SurvivalStatistics so each terminating step is recorded before the snapshot. GameplaySession handles its expiry using the same motor/input/needs/respawn stop path as nightfall, explicitly stopping the clock too. A SurvivalEndReason in the detached result lets SessionSummary/GameplayMenu distinguish outcomes. SurvivalHud reuses its warning area. Rates change in SurvivalCondition and the existing scene Inspector values, without modifying condition curves or flight math.

GameplayHapticFeedback is a separate bridge from motor observation events and food collection to the existing XRI HapticImpulsePlayers. GameplaySession gates it through existing input activation; no XR types enter BirdMotor and no input actions/configuration are changed. See Feature 002 for haptic acceptance. Pipeline preserves existing references and clean scene before integration. One accelerated smoke and compilation only; restore 300/150/60 defaults and leave device acceptance open.
