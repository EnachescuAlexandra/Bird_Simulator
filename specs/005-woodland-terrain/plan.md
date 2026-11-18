# Implementation plan: woodland terrain Phase 1

Unity 6000.3.25f1; URP 17.3.0, OpenXR 1.16.1, Input System 1.20.0. Manifest and lock inspected; no dependency updates. Existing SDD feature 004 history and active-feature pointer are preserved; this separate feature documents the new milestone.

## Existing scene findings

FlightPrototype has no Unity Terrain. Ground_60x60m is a box from Y=-0.4 to 0. WoodlandGraybox holds 48 collider components including disabled ones; BackgroundForest has no colliders. BoundaryMarkers has four 0.4m-high edge colliders and visual height markers, while BirdMotor enforces the actual 60 × 60 × 12 m movement bounds. Current food anchors: (-13,0,-7), (12,0,13), (-9,0,20). StartingRefuge=(0,0,-18), landing top Y=0.4, FutureBirdStart=(0,0.4,-17). LargeTreeLandmark=(-18,0,10), standing stone centre=(18,2.5,17). All are within the preserved flat region.

## Architecture

One Editor-only `WoodlandTerrainPreview` window owns bounded generation parameters, seed and authoring. It reads the saved main scene, captures anchor coordinates/GlobalObjectIds in Recipe.json, and creates a unique Generated/Woodland_seed folder. It builds a new additive scene temporarily, saves/closes it and restores the previous active scene; it does not leave overlapping preview colliders in the main scene.

Terrain: 257² samples across 150m (0.586m spacing), 16m height encoding at base Y=-2, alpha 128²/base map 256². Noise wavelength 45m, rolling amplitude 2.8m, edge hills parameter 5m, depression subtraction 0.65m. The full square within +/-31m remains Y=0; smooth transition reaches full terrain variation at +/-45m. Clamp world heights to [-1.5,12]m; measure actual generated range/slope during verification. Preserve flat mission terrain rather than trying to move anchors onto new heights.

Two generated 128² periodic-color textures are temporary meadow/woodland-floor materials, not imported photorealistic assets. A single TerrainLit material reuses the installed shader. Decorative square-annulus hills begin exactly at Terrain edges, share sampled edge heights, extend to +/-160m for default size, use 4096 vertices/6144 triangles and no collision. Preview-only linear distance fog blends the far skirt into the preview sky colour; main scene lighting/sky are untouched. Horizon concealment at flight altitude remains subject to review and later vegetation.

Preview only: three visual food patches, refuge platform/nest marker, empty anchors at the two existing navigation landmarks. One normal non-XR camera and one shadowless directional light; no audio listener, mission, player, input or runtime boundary manager. Scene-view rings/labels are drawn by the Editor window and are not player geometry.

## Later integration gate — not implemented

1. Obtain preview/asset approval and separate integration authorization. Capture the source scene, serialized mission/input/XR references, anchor transforms, renderer/collider states and environmental effects again. Keep FlightPrototype as the single main gameplay scene; never substitute the preview's lighting, camera or fog wholesale.
2. Integrate the selected editable TerrainData and approved vegetation under separate terrain/vegetation/decorative-background hierarchies. Keep existing gameplay landmark hosts/references in place. Vegetation stays as reusable prefab instances. Preserve WoodlandGraybox, original assets, preview and generation recipes as reversible sources.
3. Hide only obsolete renderers or an audited visual-only root. Audit colliders independently: selectively disable only redundant ground collision after verifying Terrain support; retain important tree/obstacle collision until replacements pass checks. Record old enable states for reversal. Do not disable gameplay objects, scripts or the entire WoodlandGraybox root.
4. Preserve all three FoodCollectible components and mission links, refuge landing height/launch clearance, existing sky/light/particles/ambience/VFX, XR/HMD alignment and input systems. Verify grounded collection, return/completion, reset/restart and references after terrain placement. No blind anchor moves.
5. Phase 2 asset integration, only when authorized: record user-selected asset licenses, configure URP materials/LODs, seed placement around no-spawn clearings/routes and use limited trunk/perch colliders. Retain individual prefab editability and manual placements; generator reruns create candidates without overwriting manual work. Profile draw calls, shadows, alpha overdraw and Quest/Android frame timing before accepting density.
6. Optionally implement a separately authorized height-realignment tool: explicit selection, before/after placement preview, support-surface and intentional-offset handling, confirmation and Undo. Feed/refuge/vegetation positions never change automatically after sculpting or regeneration.
7. Separately approve expanded BirdMotor bounds/vertical policy and shared boundary behavior for the approximately 120m-diameter playable region. Prevent all escape into decorative background while preserving VR comfort; scenery alone cannot contain flight. Device inputs remain adapters, with no Quest-only terrain logic or second motor.
8. Final acceptance requires the approved 150m Terrain in FlightPrototype, functioning Week 9 mission/inputs/effects and tested containment. Run focused compile/reference/mission/collider checks and platform regressions; actual Quest boundary/comfort testing is mandatory. Record Android/PC checks and performance evidence, leaving any unexecuted acceptance open. The habitat stays editable for future details without rebuilding gameplay.

The steps above are recorded future work, not current authorization. Do not edit the main scene before preview approval or expand bounds as part of visual-only integration. No APK, commit or push.

Constitution: shared geometry, isolated platform configuration, incremental scope and protected metadata pass by design. AI-authored Editor tool and procedural preview textures/mesh have no external assets; human visual and physical-device review remain pending.

## Phase 2 preparation — authorized 2026-11-18

The current authorization covers inspection, folder scaffolding and the proposed prefab-placement workflow in [vegetation-workflow.md](vegetation-workflow.md). No imported asset, placement engine, placeholder forest or scene change is implemented. Use `Assets/WoodlandVegetation` for loose source imports, approved category prefab wrappers/variants, project-owned materials, future placement records and license documentation. Native vendor package paths may remain unchanged. Tool implementation, actual placement, main-scene integration, realignment and boundary expansion retain separate review/authorization gates.

## Skog habitat implementation — subsequent authorization 2026-11-18

Implement only a new playable scene copied with AssetDatabase.CopyAsset, preserving serialized gameplay references. `Assets/WoodlandVegetation/Editor/SkogHabitatBuilder.cs` creates unique `Integrations/Habitat_seed` output per run; no in-place regeneration or automatic scene saving of manual edits. It reads the current saved preview Terrain, copies its TerrainData, retains height/alpha data and substitutes project-owned surface-layer resources. Read original Skog prefabs/materials, create linked prefab variants/material copies under the new output, retain LODGroups and use shared source meshes/textures.

Editor authoring samples actual Terrain height/slope and decorative mesh support without adding a decorative collider. A central takeoff ellipse, food/refuge buffers, corridor segments, obstacle footprint exclusions and canopy spacing define the composition. Native seeded randomness controls yaw/scale/species/placement with bounded attempts. Trees/shrubs, optional ferns/grass/mushrooms/flowers/leaf litter, rocks, fallen-tree instances and decorative forest remain separate editable prefab hierarchies. Ground detail has a named optional root for matched performance comparisons; no runtime quality switch or profile edit.

Copy retains the old WoodlandGraybox and all existing gameplay obstacles. Hide obsolete old ground, visual ground skirt, background forest and edge marker renderers; disable only the replaced ground BoxCollider. Do not disable source gameplay objects/scripts or alter important trees until validated replacements exist. Preserve sky, sunlight, ambient, particles and the original FallenLog. No flight physics/boundary expansion; gameplay continues inside the original 60m box for this review increment. Asset/scene review does not authorize changing the build guard or profile scene list.

## Final main-scene integration — authorized 2026-11-18

Explicit user authorization now permits integration and boundary expansion. Existing FlightPrototype receives the reviewed candidate habitat root without regeneration or replacement of original gameplay hosts. See final-integration.md for modular hierarchy, backup, collision audit, circular boundary policy, performed checks and physical acceptance pending. Existing generation paths are blocked from replacing the final artist-edited Terrain/habitat.
