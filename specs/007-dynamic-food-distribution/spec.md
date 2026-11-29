# Feature Specification: Dynamic Food Distribution

**Created**: 2026-11-27 | **Status**: Implemented; acceptance validation pending

## User Scenarios & Testing

### US1 - Discover food (P1)
A Food for Survival session selects five to seven distinct, valid accessible feeding locations in the existing woodland. Collection and a grounded physical return to the refuge complete the existing mission.

**Independent test**: Start the mission, inspect the selected positions, collect any three and return to the refuge.

### US2 - Restart and recovery (P1)
Restart selects a different combination when at least one alternative valid combination exists. Return to Nest, pause and perspective switching retain food positions and progress.

**Independent test**: Collect food, invoke recovery/pause/switch, compare positions and count; restart and compare combination and cleared progress.

### US3 - Author and test locations (P2)
An author adjusts or adds feeding locations under a dedicated scene hierarchy. A reproducible seed permits repeated selection tests. Location eligibility can later be filtered by habitat data.

**Independent test**: Move or add a point in Inspector, repeat a seeded selection, disable a point and verify it cannot be selected.

### Edge cases

- Fewer than the configured target of valid and mutually separated points: retain or fall back to three independently validated existing locations; if none are safe, stop the new mission with a clear diagnostic without presenting an unwinnable objective.
- Exactly the target number of usable locations cannot yield a different selection; retain the valid combination and report that no alternative exists.
- Invalid references, obstructed ground, boundary changes, duplicate points or inaccessible points must not produce a partially moved or unwinnable mission.

## Functional Requirements

- **FR-001**: Choose five to seven distinct valid and mutually separated feeding locations per normal food mission (or use a validated fallback with at least the target count), avoiding the previous combination where another valid combination exists.
- **FR-002**: Reset chooses again; recovery, pause and viewpoint changes do not change placement or progress.
- **FR-003**: All selected locations are on reachable terrain, inside the existing boundary and free of blocking obstacles; existing collection and refuge rules remain unchanged.
- **FR-004**: Separate authorable spawn point hierarchy from collection and food visuals; support future habitat eligibility and deterministic test seeds.
- **FR-005**: Free Exploration has no mandatory food collection; no habitat, weather or energy implementation is introduced.
- **FR-006**: With insufficient valid sites use a safe validated fallback or explicitly prevent the mission from starting; never present an uncompletable mission.
- **FR-007**: Preserve Quest, Android and desktop behavior, existing serialized references and flight rules.

## Success Criteria

- Every started food mission has at least three distinct safely placed portions and completes after any three and a grounded refuge return.
- With at least two valid combinations, consecutive restarts select different sets; identical seeds and conditions reproduce selections.
- Recovery, pause and viewpoint changes preserve position and progress; restart resets progress.
- Automated and Editor tests cover invalid and duplicate points, selection, restart, mode transitions and mission completion; physical-device checks remain distinct.

## Availability refinement

Normal Woodland configures 5-7 available portions independently of the collection target of 3. A future drought scenario is planned to offer exactly 3 portions with a target of 3; drought behavior is not implemented. Floating food markers and obsolete fixed feeding patches are removed; animated earthworms use configurable beige ground indicators.

## Current validation status — 2026-11-29

Manual Android and Quest 2 tests confirmed working gameplay modes, mission completion,
food collection, restart and recovery, menu interactions, HUD and flight controls; no
new tracking or recentering issue was encountered. The Android menu button can appear
outside a 6.7-inch display, and the Quest pause menu occasionally appears off-center.
See [tasks.md](tasks.md) for exact confirmed cases and remaining acceptance criteria.
All candidate locations, interruption/multitouch, complete profile validation, measured
performance and formal VR comfort remain open. Earlier milestone statements are historical.
