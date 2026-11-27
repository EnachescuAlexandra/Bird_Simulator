# Implementation Plan: Dynamic Food Distribution

**Date**: 2026-11-27 | **Spec**: [spec.md](spec.md)

## Technical Context

Unity 6000.3.25f1, C#, URP 17.3, Input System and XR packages already installed; Quest, Android and Editor. No new packages or habitat changes.

## Constitution Check

Shared platform-independent placement, separate input and presentation, preserved existing scene, motor, references and profiles. Validate authoring against the actual scene, avoid moving the `FoodLocation_01` parent because it contains mission HUD. Explicitly report physical checks.

## Design

Create inspector-editable scene-local spawn markers and a distributor using a seven-portion pool without moving existing anchor transforms. Placement selects only eligible points and checks bounds, supporting ground, clearance and mutual separation using scene collision; explicit author review for walkable reachability is still required. Availability (5-7) and collection target (3) are independent. Selection uses a reproducible optional seed and excludes the previous unordered set when alternatives exist. Commit positions only after a complete valid selection is found. Preserve food visuals as child objects, existing collectible scripts and mission references; do not move shared HUD. Integrate at mission start/restart only, not recovery, pause or camera actions. Retain validated original positions as fallback; if no safe set exists, prevent new mission and clearly log why. Future habitat filtering uses per-point data without implementing habitat scenarios.

Scene authoring must use the Unity Editor, under a dedicated hierarchy, without changing terrain. Existing scene may have unsaved user edits; never overwrite them. Inspect, validate and adjust candidate points before claiming reachability.

## Verification

Focused automated checks for deterministic selection, distinctness, spacing, previous-set exclusion and failure; Editor checks actual ground/boundary/clearance, mission completion and transitions; device checks remain separate.

## Checkpoint status

Implementation and scene integration have progressed; see [tasks.md](tasks.md) for the evidence, student-reported Editor observations and outstanding regression and physical-device checks. Historical plans do not assert device acceptance.
