# Feature 005: Woodland terrain — Phase 1 isolated prototype

Date: 2026-11-18. Status: prototype implementation; main-scene integration is not authorized in this stage.

## Outcome and scope

Provide a reproducible, reviewable Unity Terrain proposal around the existing woodland-edge mission. Author only a separate preview scene and Editor tool. Preserve FlightPrototype, FoundationSmoke, every existing GUID, all local HMD/rendering changes, input, mission logic, motor, build profiles and packages. Shared world-space geometry must work on Quest 2, Android Touch and a future PC build without device dependencies. No APK, commit or push.

## Requirements and acceptance

- Default Terrain is 150 × 150 m, unit scale, centred on the original world origin. Low-resolution heightfield (257²), gentle continuous hills, a shallow depression and space for later vegetation/rocks/perches. No terrain generation runs in a player.
- Preserve the existing 60 × 60 m mission footprint at world Y=0, with a small flat margin and smooth transition to surrounding slopes. Food areas remain flat and accessible; the refuge's raised landing surface and launch height must be retained in later integration.
- Capture the three food anchors, StartingRefuge, FutureBirdStart and two navigation landmarks from the saved main scene, including stable source IDs. Preview markers are not live collectibles or mission references.
- Separate a proposed playable radius of 60 m, advisory band from 50 m, and decorative terrain/background beyond it. Editor guides may show the proposal. Do not add movement rules, teleportation, forced camera rotation or a second motor in Phase 1.
- Create separate output on every generation; never overwrite a previous preview or touch the source scene. Reject unstable Edit Mode, unsaved source-scene changes and invalid parameters.
- Keep assets lightweight: two terrain layers in one terrain pass, no grass/detail instances, no new trees, no runtime scripts, one terrain collider and only a refuge-reference collider. A single coarse decorative hill mesh has no collider. No new rendering features or platform settings.
- Verify compilation, seed reproducibility, seed variation, finite/bounded heights, mission flatness, slopes, terrain collision, layer/material/scene references and source preservation. Visual review and actual device performance remain separate pending acceptance.

## Boundary architecture proposed for later review

Terrain and dense woodland in Phase 2 provide visual cues, not reliable containment of a flying bird. Use continuous uneven hills and background extending beyond the playable region, with visibility checked from the approved flight ceiling. No visible wall or isolated ring of vertical cliffs.

The current BirdMotor clamps its collider inside a 60 × 60 × 12 m box. Keep this unchanged now. Later integration must explicitly approve expanded motor bounds and a shared boundary policy: visual warning first, optionally gentle outward-speed attenuation/inward intent through the sole existing motor command path, with a hard containment fallback. Never move XR Origin/HMD or teleport to enforce normal boundaries. Automatic yaw also rotates the world under current turn-follow and requires separate physical VR comfort approval; it is not enabled by this prototype. Define player override, outward-heading handling, reset, corner/radial behavior and a terrain-compatible vertical ceiling before implementation.

## Manual acceptance pending

Review terrain from refuge, each food area, low flight and the maximum approved altitude. Approve clearings, slopes, backdrop seams and horizon. Later integration must test three-food collection, grounded return/reset, obstacle support, touch/keyboard/Quest controls and boundary comfort. Quest 2/Android CPU/GPU timing, thermal behavior, memory and LODs are unmeasured. Phase 1 does not establish a polished finished forest; Phase 2 supplies selected optimized vegetation assets and licensed materials.

## Binding future integration constraints — recorded 2026-11-18

These requirements govern a later phase only. They do not authorize integration, boundary changes, asset replacement or implementation of the optional alignment tool now. Approval of the preview/assets must precede any FlightPrototype edit; integration and boundary expansion require their own explicit authorization.

- Keep `FlightPrototype.unity` as the single main gameplay scene. Retain all Week 9 flight systems, XR Origin/hierarchy, HMD alignment, Quest/controller input, Android touch controls, keyboard/mouse input, missions, collection and refuge interactions. Preserve existing GUIDs, serialized references and local work.
- Preserve the existing sky, lighting, environmental particles, ambience and visual effects wherever possible. Any unavoidable replacement must be identified for review rather than silently applied. Preview lighting/fog/camera are not an approved replacement for the main scene's environment or XR systems.
- Keep `WoodlandGraybox` and original assets as a reversible backup. Hide obsolete visuals through Renderer visibility or an explicitly scoped visual root. Never deactivate an entire gameplay-bearing hierarchy or disable its scripts to hide geometry. Important trees and working obstacle collision remain until suitable replacements are validated.
- Inspect each collider separately from renderer visibility. Prevent overlapping ground/Terrain collision and coplanar surfaces while retaining ground detection, refuge landing support and working obstacles. Any approved disabling of redundant colliders must be targeted, recorded and reversible; visual hiding alone does not solve duplicate collision.
- Preserve all three feeding areas, their original FoodCollectible components, mission links and behavior; preserve the refuge and navigation landmarks. Keep their hosts/references and valid support surfaces. Any later positional adjustment requires an approved, verified terrain-height placement operation, not blind relocation.
- Keep Unity TerrainData editable and manually sculptable. Store terrain, reusable vegetation prefab instances, decorative background and gameplay landmarks in separate logical hierarchies; retain existing gameplay hosts/IDs instead of reparenting them merely for tidiness. Do not bake all vegetation into one permanent combined mesh.
- Generation must produce a new candidate or require an explicit reviewed replacement; never silently overwrite hand-sculpted TerrainData, manual vegetation placements, mission objects or prefab references. Retain the original graybox, preview scene and generated source/recipe files.
- An optional future height-realignment Editor tool may preview changes to feeding areas, refuge and vegetation. It must require explicit confirmation before applying, support Undo, preserve intentional offsets and refuge launch clearance, and leave unselected objects untouched. Regeneration or terrain sculpting must never trigger automatic snapping.
- Use shared gameplay geometry and boundary behavior across Quest 2, Android Touch and PC. Rendering quality may vary per platform without introducing Quest-only terrain dependencies. Preserve existing build profiles and controls.

## Final integration acceptance — future, not implemented

The final playable FlightPrototype must include the approved editable 150 × 150m Terrain, all existing Week 9 gameplay and functional exploration boundaries. The intended playable area is approximately 120m in diameter (60m radius), with visually continuous decorative forest beyond it. The bird must not escape into the non-collidable background, including through corners, at speed, or near the approved altitude limit; scenery alone is insufficient containment. The proposed advisory start at 50m is tuning, not a frozen final comfort decision.

Boundary expansion is a separate controlled step. Confirm shared containment behavior, player input handling, altitude policy and recovery without forced HMD placement; test actual boundary behavior and comfort on Quest before final acceptance. Complete focused compilation/reference/collider checks, three-portion collection, grounded return/completion, reset/restart and all platform input regressions. Record physical Quest/Android performance and PC verification separately; unperformed checks remain pending.

The integrated habitat must remain modular and editable for later trees, bushes, rocks, rivers, ponds, perchable branches and other habitat details without rebuilding gameplay systems. This is an extensibility requirement, not authorization to implement those additional features now. No APK build, commit or push is authorized by these future requirements.

## Phase 2 preparation scope — 2026-11-18

Inspect the saved preview/generation recipe and prepare a small model-import palette, organized folders and a proposed Terrain-aware prefab placement design. Preserve the clearing, feeding/refuge/landmark buffers, boundary review band, manual sculpting, source assets and all existing local work. Download/invent no third-party art and place no placeholder forest. Actual models are selected/imported manually by the user. This preparation may add documentation/scaffolding but does not authorize main-scene integration or implementing the proposed placement/realignment engine. Detailed design and provisional asset budgets: [vegetation-workflow.md](vegetation-workflow.md).

## Skog playable integration increment — authorized 2026-11-18

The user's subsequent instruction authorizes the complete woodland habitat in a NEW playable scene copied from FlightPrototype, using their imported Skog package. This supersedes the preparation-only freeze for project-specific material/prefab variants, deterministic editor-time placement and isolated terrain integration. Original FlightPrototype, Skog, generated preview/source assets, manual Terrain edits, gameplay/input/mission code, XR/HMD alignment, rendering settings and build profiles remain protected. Main-scene replacement and flight/boundary expansion are still not authorized.

Acceptance for this increment: a populated playable copy with the same food/refuge positions and internal mission references, editable copied TerrainData with identical source heights/paint weights, modular native LOD prefab instances, central clearing/flight corridors and feeding buffers, denser outer habitat, limited meaningful trunk collision, conservative optional ground detail and preserved existing sky/light/particles. Keep the existing WoodlandGraybox and important obstacles; disable only obsolete ground visuals and the duplicate ground collider in the copy. Inspect supplied URP shader guide and do not infer Quest performance or stereo acceptance from desktop compatibility. Wind stays disabled until physical evaluation. Retain original FallenLog; do not substitute invented primitive logs for absent Skog log assets.

## Final integration authorization — 2026-11-18

The later user request authorizes FlightPrototype as the final playable woodland scene, reusing the approved 150m Terrain and Skog candidate. Requirements: approximately 120m-diameter shared containment with comfortable gradual stopping and no camera/heading forcing; editable modular Terrain/procedural vegetation/ManualDecorations/gameplay landmarks/graybox backup; preserved gameplay references and existing platform configurations. Implementation and remaining physical acceptance are recorded in final-integration.md. Earlier integration gates are historical; physical Quest comfort and device performance remain acceptance gates.
