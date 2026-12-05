# Feature Specification: Needs-Based Survival

**Created**: 2026-12-03 | **Status**: Draft | **Input**: supervisor feedback and Week 10 brief

## User Scenarios & Testing

### User Story 1 ? Choose an experience (P1)
A player chooses unrestricted Free Exploration, the existing Foraging Mission, or Survival in the same woodland. Independently test each mode from the menu.

1. Given Free Exploration, when exploring, then there are no needs penalties, objectives or time limit.
2. Given Foraging Mission, when collecting three distinct portions and physically returning and landing at the refuge, then the existing mission completes; recovery teleport cannot substitute for arrival.
3. Given Survival, when starting, then conditions are visible without a worm count or mandatory return objective.

### User Story 2 ? Respond to needs (P1)
The player observes hunger and energy and makes their own decisions. Independently test flight, gliding, ground movement, resting and eating.

1. Hunger begins at configurable 100%, rises over time and falls on eating; energy starts full, falls during activity and recovers when stationary on the ground, faster at the refuge.
2. Wingbeats cost more energy than gliding, ground movement costs less, and gliding never restores energy. Hunger continues to rise while resting.
3. Increasing hunger or falling energy gradually reduces flight performance with a subtle warning; the bird retains useful movement and takeoff capability.

### User Story 3 ? Continue and recover (P2)
Consumed food returns after a delay at another safe available location where possible. Pause freezes needs and respawn timers; resume continues. Recovery, Return to Nest and viewpoint switches preserve food and condition; restart resets them. Returning to menu and entering other modes leaves no active Survival effects.

### Edge Cases

- Clamp needs at 0?100; handle zero delta time and long pauses without accumulated changes.
- If no safe respawn location exists, keep the portion unavailable and retry; never move unconsumed portions or place directly ahead of the bird.
- Placement failure on session start must leave the preceding session intact. Reset teleport is not ordinary movement or refuge arrival.
- Food collection, restart and mode transitions must not double-count events or leak subscriptions. Location validity and reachability require scene review.

## Requirements

### Functional Requirements

- **FR-001**: Offer three clearly distinguished modes while preserving existing exploration and three-portion mission acceptance.
- **FR-002**: Survival has no explicit collection target or required refuge return. Feature 009 supplies the finite virtual day; until then Survival has no automatic completion and must be labelled as a prototype.
- **FR-003**: Maintain independently configurable hunger and energy in [0,100], initially 100 and 100 respectively. Eating reduces hunger and may restore energy.
- **FR-004**: Use actual grounded state, resolved movement and accepted wingbeats to classify activity; distinguish gliding from resting, apply configured rates, and allow faster refuge rest.
- **FR-005**: Gradually apply bounded, configurable speed, wingbeat and climb modifiers; preserve useful takeoff and neutral values outside Survival. Avoid abrupt velocity or camera changes.
- **FR-006**: Reuse the existing 20 editable candidate locations, 5?7 initial portions and validation rules. Respawn only consumed portions in Survival after a configurable delay, at a different eligible unoccupied location where possible, avoiding the player's forward vicinity.
- **FR-007**: Show hunger, energy and subtle reduced-performance warnings, readable on Android and Quest without blocking central vision. Reserve time-of-day display for Feature 009.
- **FR-008**: Pause freezes needs and respawns; restart resets all Survival state. Viewpoint switching, recovery and Return to Nest preserve needs and food; mode exit removes modifiers and stale state.
- **FR-009**: Retain shared flight and separate input adapters, existing assets, XR tracking, audio and build profiles. Parameters are gameplay simplifications, not measured physiology.

### Key Entities

- **Condition**: bounded hunger and energy, configured rates and performance effect.
- **Activity**: observed grounded/moving, gliding or accepted wingbeat activity and refuge proximity.
- **Food portion**: availability, consumption, location and pending Survival respawn.
- **Session**: selected experience, pause and restart lifecycle; later features own time and educational results.

## Success Criteria

- **SC-001**: All three modes start independently; the existing three-food and physical-return flow still completes and Free Exploration has no conditions.
- **SC-002**: In a controlled test, all five activities produce their specified condition trends and both values remain within 0?100.
- **SC-003**: Pausing for at least 30 seconds changes neither condition nor pending respawn; recovery and viewpoint changes preserve both.
- **SC-004**: Across repeated consumption and respawn, no two available portions occupy the same candidate; untouched portions remain in place and invalid candidates are rejected.
- **SC-005**: Android and Quest users can read both conditions without central obstruction and retain controllable takeoff at worst configured condition; device comfort and performance require manual evaluation.

## Assumptions

Prototype rates, warning thresholds, minimum performance and respawn delay will be Inspector-configurable and balanced through testing, not represented as biological measurements. Refuge proximity uses a configured scene reference and radius. No biological precision is implied by numeric percentages. Features 009 and 010 are separate future specifications; no quiz, clock or additional habitat is delivered here.

## Authorized refinement — 2026-12-05

The student explicitly extends the original no-failure prototype: optionally end Survival after one continuous critical-hunger episode. Defaults: enabled, critical threshold 100%, tolerance .001 points, maximum 150 active seconds, warning after 60s, reset below 90%. Crossing below recovery clears the episode; hunger between recovery and critical retains it. Pause freezes it; recovery/view changes preserve it; restart/exit reset it. Reuse safe session completion/summary with a distinct reason, without death/falling/camera changes. Add a compact contextual warning/countdown in the existing HUD. These are gameplay abstractions, not biological survival times. Existing modes remain unaffected.

Energy tuning uses the existing observed-activity system: wingbeats -.65, gliding -.10, ground movement -.05, rest +.8, refuge rest +1.4 points/active second; feeding remains +5 points. Keep all values configurable and preserve hunger curves and bounded low-energy modifiers. Acceptance: serialized values/compilation, one accelerated early-end/restart smoke, normal completion path retained; physical perceived balance and HUD remain manual.
