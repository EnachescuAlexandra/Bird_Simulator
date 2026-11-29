# Feature Specification: Cross-Platform Gameplay Modes

**Created**: 2026-11-27
**Status**: Implemented; acceptance validation pending
**Input**: Feature 006 request and existing flight and food prototype.

## User Scenarios & Testing

### User Story 1 - Choose an activity (P1)
A player opens a main menu and starts Free Exploration or Food for Survival in the existing woodland. Free Exploration imposes no objective. Food for Survival retains collection of three distinct portions and a physical grounded return to refuge.

**Independent test**: Start each mode from the menu and verify its initial state; complete the food mission.

### User Story 2 - Control a session (P1)
A player pauses, resumes, restarts the selected activity, or returns to the menu. Menu interaction cannot cause flight input. Starting or restarting a mode clears previous mission and bird state.

**Independent test**: Collect food, pause and restart; switch modes, return and verify fresh initial state. Verify pause does not alter progress and menu presses do not trigger a wingbeat.

### User Story 3 - Understand controls (P2)
A player reads instructions appropriate to Quest, touch or desktop. Quest menu text and interaction should be readable and comfortable.

**Independent test**: Open the instructions on each input platform; verify them against the actual controls, including physical headset and touchscreen checks.

### Edge Cases
- Repeated navigation and restart after completion or while holding an input must not replay commands or retain prior progress.
- Tracking interruption, application focus loss and resume must not cause a flight command.
- Unimplemented habitat, weather and gameplay variants are unavailable and cannot silently start an unfinished experience.

## Requirements

- **FR-001**: The initial experience presents a navigable menu with the two implemented gameplay modes.
- **FR-002**: Free Exploration has no mandatory mission or mission HUD.
- **FR-003**: Food for Survival preserves the existing three-food and grounded refuge rules and supports a clean restart.
- **FR-004**: Players can pause, resume, restart and return to the menu without unintentional flight commands.
- **FR-005**: The menu provides platform-specific instructions and works with desktop mouse, Android touch and Quest controllers.
- **FR-006**: Habitat, weather and gameplay selection are independent dimensions; unavailable combinations are not presented as implemented.
- **FR-007**: Existing environment, flight, camera, controls, profiles and references are preserved.
- **FR-008**: Current mode, food, bird placement and input state are consistently restored across transitions.
- **FR-009**: Audit existing environmental resources and report reusable paths and prioritized gaps without importing assets.
- **FR-010**: Document future scope separately; no water, terrain editing, wind physics, energy, wildlife NPC or environmental challenge implementation in this milestone.

## Key Entities

Activity mode, habitat state and weather are separate choices; a session combines one of each. Only normal woodland and clear weather are currently implemented.

## Success Criteria

- Both activities start independently, and the mission completes with three portions and a grounded return.
- Every tested restart and mode switch starts with zero stale food progress and the bird at the refuge.
- Pause, resume and menu navigation are usable on all three input platforms without triggering flight.
- Quest readability and comfort, touchscreen interruption and multitouch, and headset tracking are validated physically before acceptance.

## Assumptions

The player begins in normal woodland with clear weather. No scientific biological claims are introduced without separately validated references. Free Exploration has no energy constraint because no energy system exists yet.

## Current validation status — 2026-11-29

Manual Android and Quest 2 tests confirmed working gameplay modes, mission completion,
food collection, restart and recovery, menu interactions, HUD and flight controls; no
new tracking or recentering issue was encountered. The Android menu button can appear
outside a 6.7-inch display, and the Quest pause menu occasionally appears off-center.
See [tasks.md](tasks.md) for exact confirmed cases and remaining acceptance criteria.
All candidate locations, interruption/multitouch, complete profile validation, measured
performance and formal VR comfort remain open. Earlier milestone statements are historical.
