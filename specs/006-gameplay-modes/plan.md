# Implementation Plan: Cross-Platform Gameplay Modes

**Branch**: main | **Date**: 2026-11-27 | **Spec**: [spec.md](spec.md)

## Summary

Reuse FlightPrototype and its shared motor, existing mission, input adapters, world-space XR UI infrastructure and separate build profiles. Add a small session coordinator and menu presentation; configure only implemented modes, normal habitat and clear weather. Preserve independent dimensions when future variants are introduced. Avoid a separate scene per combination.

## Technical Context

Unity 6000.3.25f1, C#, URP 17.3.0, Input System 1.20.0, XR Interaction Toolkit 3.3.2, OpenXR 1.17.0. No new packages. Quest standalone and Android touch are targets; desktop Editor supports mouse and keyboard. Quest performance and comfort require device verification, not assumptions from simulation.

## Constitution Check

Pass by design: shared rules and separated input, no new dependencies or future simulation, preserve references and FoundationSmoke, report physical validation as pending. Do not bypass FoundationBuildGuard.

## Design

- Represent independently selectable gameplay, habitat and weather with small data assets where useful; only valid implemented selections are exposed.
- A scene-local session owner coordinates enabling the existing mission and feedback, resetting all portions and the motor, and entering menu/paused/running states. Restart must call existing reset while its prerequisites are active; ensure disabled collectibles cannot mutate during free mode.
- Block all flight adapters during menu and pause, clear pending input and restore held-input safety on resume. Preserve viewpoint and tracking components.
- Reuse existing input event systems, XR tracked-device ray interaction and screen-space UI for non-VR. Keep panel placed at a comfortable readable distance and test physically.
- Keep Free Exploration independent of mission progression and UI. Re-enable and reset mission before a fresh food session.
- Inspect active profile and OpenXR policy using existing validation without applying settings. No APK builds.

## Verification

Compile in the current Editor; exercise both session modes, mission state resets, pause/resume, mode switching and input gating with focused tests; verify no motor, XR alignment, terrain or profile regression. Record device-only checks separately in tasks.md.

## Risks

Mission restart requires the active bird/controller and mission; scene load order, XR UI event routing, held triggers and paused time can cause stale state or accidental propulsion. Existing user changes to XR configuration must remain untouched. Profile guard validation cannot prove a build succeeds.

## Current validation status — 2026-11-29

Manual Android and Quest 2 tests confirmed working gameplay modes, mission completion,
food collection, restart and recovery, menu interactions, HUD and flight controls; no
new tracking or recentering issue was encountered. The Android menu button can appear
outside a 6.7-inch display, and the Quest pause menu occasionally appears off-center.
See [tasks.md](tasks.md) for exact confirmed cases and remaining acceptance criteria.
All candidate locations, interruption/multitouch, complete profile validation, measured
performance and formal VR comfort remain open. Earlier milestone statements are historical.
