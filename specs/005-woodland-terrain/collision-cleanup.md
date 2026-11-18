# Habitat collision and graybox cleanup — 2026-11-18

Authorized scene-only cleanup in FlightPrototype. User additionally confirmed that remaining graybox stones/primitives should disappear while natural Skog rocks and functional refuge remain. No regeneration or gameplay code change.

## Diagnosis

BirdMotor already uses one CharacterController.Move per normal movement tick, collision normals and velocity clipping. The bird controller has detectCollisions enabled and its layer collides with the environment layer. The candidate authoring policy had disabled nearly all Skog colliders; only three nearby trunks were enabled. Source rocks supplied disabled MeshColliders. Pass-through was primarily missing scene collision geometry, not a reason to rewrite flight physics.

## Visible primitive classification and treatment

| Original group/object | Classification | Final treatment |
| --- | --- | --- |
| Eight graybox trees and LargeTreeLandmark, trunk/crown meshes | Obstacle/navigation placeholders | Hide original meshes, disable ALL their old capsules/crown spheres/trunk MeshColliders; add linked Birch/Maple visual replacement child at the same host/location with scaled height and enabled trunk capsule. |
| Six shrubs | Obsolete vegetation obstacles | Replace with linked Skog Bush children; hide original renderers and disable original boxes. Bush foliage deliberately has no solid collider. |
| Boulder, StandingStoneLandmark, RestRockShelf | Solid obstacles/useful landmarks | Replace primitive visuals with linked Rock_03 instances fitted to the old landmark dimensions; original primitive colliders disabled, new simple boxes fitted to replacement mesh bounds. Tall rock remains recognizable at the standing-stone host. |
| RestStump, old FallenLog | Obsolete primitive details | Hide meshes and disable old colliders. Keep original objects/components for reversibility. Existing two fallen Skog Birch instances remain and have trunk capsules. No new perch behavior. |
| RefugeLandingSurface and four tiny nest meshes | Functional refuge/landing cue | Preserve geometry, support height, colliders and serialized links. Landing surface uses existing project rock material instead of generic gray material; the small nest marker remains until a suitable nest asset exists. |
| Three FeedingPatch/FoodPlaceholder pairs | Gameplay/interaction cues | Preserve visibility behavior, positions, FoodCollectible components and mission references. |
| Old ground/skirt/background/boundary/decorations | Already obsolete backup visuals | Keep hidden with redundant ground/boundary collision disabled as previously audited. |
| AmbientParticles | Existing environmental effects | Preserve. |

Exactly eleven original MeshRenderers remain visible: refuge landing surface, four nest pieces and six feeding-area/food cues. No original visible tree spheres, generic stones, stump or log remain. Source hosts were not deleted or disabled.

## Collision policy

Enable the native simple trunk capsules on reachable Skog tree instances, including the two fallen trees and nine replacements. Final count: 83 trunk capsules. Add simple BoxCollider component overrides on relevant reachable rocks at least 0.3m tall and 0.4m wide; final count 30, including the three landmark replacements. Disable source rock MeshColliders. Total relevant Skog solid volumes tested: 113.

Reachability conservatively uses mesh bounds intersecting the 60m playable region; some trunks near the outer edge may have collision beyond that boundary. Decorative background stays non-collidable and inaccessible via the existing motor boundary. No colliders on grass, ferns, mushrooms, leaves or bushes; small pebbles below the threshold remain decorative. Capsules cover woody trunk cores, not every branch or crown. Rock boxes are approximate bounds, so rounded corners and upper-surface contact need visual/device review. No detailed foliage MeshCollider was added.

## Modest clearing accents

Add 36 linked GrassClump and eight Fern instances in `WoodlandHabitat/ProceduralVegetation/OptionalGroundDetail/ClearingAccents_20261118`. A bounded seeded local placement pass adds only these new objects; it does not touch existing vegetation or Terrain. Plants use conservative 0.5–0.7 scale multipliers, Terrain sampling, obstacle/spacing checks, 3m food clearance, 5m refuge clearance, 3.5m central takeoff clearance and 2m corridor half-width. No plant colliders. ManualDecorations and its child identities are preserved.

Final linked instance counts: 681 under WoodlandHabitat, 18 replacements under preserved landmark hosts, total 699. TerrainData/material/prefab/source asset files remain unchanged; instance material assignment/collider overrides are saved only in the main scene. The 150m Terrain, radius 60m, ceiling 18m, XR/input/URP/profiles and generation safeguards are unchanged.

## Verification and limits

- Source code unchanged, compilation-failure flag false; no fresh project recompilation needed for these serialized scene edits. Zero missing scripts/error materials, all 667 LOD groups have strictly descending thresholds.
- Ground rays at all three unchanged feeding positions each hit one TerrainCollider. Heights and alpha weights exactly match the approved source. Refuge support at Y=0.4 retained. One XR Origin, both original particle systems.
- Actual bird CharacterController.Move against 113 enabled Skog volumes, at 0.1m increments: no sampled geometric penetration (maximum 0). 104 yielded a side block; seven low rocks and two fallen capsules did not yield a side-block classification in that axis/setup, so do not claim every approach is fully validated. Low-object support/overflight and oblique approaches still require human inspection. This is a controlled geometry test, not a device flight session.
- Programmatic BirdMotor/CharacterController mission after final graybox changes: 1,983 steps, three food portions, takeoff, grounded refuge completion, restart passed. Test bypasses physical device input. Play frame samples advanced 3295→3650.
- Existing on-screen leftStick/buttonSouth/buttonNorth/buttonWest resolve on Gamepad, no captured switching errors, one active camera in each Android/Quest mode. No input adapter or action changed.
- Representative saved-scene low-flight/refuge/food/overview renders inspected. Graybox spheres and generic stones are absent; retained refuge/food cues are intentional.
- Baseline SHA-256 comparison of 1,326 existing Assets/Packages/ProjectSettings files: only FlightPrototype.unity changed. Original Skog, generated assets, candidate/preview, TerrainData, ManualDecorations, scripts, settings and metadata protected. Editor had three preexisting unsaved particle curve-mode fields at start; a separate ignored snapshot captured them and they were retained, not overwritten from the earlier disk state.
- Play stopped, main scene clean. Ignored before/after snapshots, audit inventory and test results are in local-notes/habitat-collision. Original Week 9 backup scene remains intact. No APK/commit/push.

Remaining: on Quest/Android, test slow and normal-speed trunk/rock impacts from several directions/heights, sliding near rounded rocks, fallen wood, no invisible old obstacles, all food/refuge/restart/reset actions, input and suspend/resume. Recheck VR comfort and sustained frame timing with the added static colliders and 44 plants. Branch/perch landing and wind physics are not implemented.
