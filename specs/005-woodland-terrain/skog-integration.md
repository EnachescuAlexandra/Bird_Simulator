# Skog woodland habitat — playable integration candidate

Date: 2026-11-18. This subsequent user request authorizes a complete habitat in a separate playable copy, not replacement of FlightPrototype or expanded flight physics/bounds.

## Open the reviewed candidate

Open `Assets/WoodlandVegetation/Integrations/Habitat_19427 1/WoodlandHabitat_Playable.unity` in Unity 6000.3.25f1. This is the mesh-LOD candidate; the earlier `Habitat_19427` folder is retained as a superseded first candidate, not silently overwritten or deleted. Both contain copies of the existing Week 9 scene; build profiles still reference original FlightPrototype and are deliberately unchanged. Existing build guard does not authorize building this integration scene; no APK was built.

The `StaticObservation` object's existing FoundationMode selection controls Android/keyboard versus Quest simulator preview, exactly as before. Keyboard bindings remain Space/A/D/W/S/R/N. The candidate was opened/stopped after verification; Play Mode edits were not saved. Do not interpret Editor camera switching as physical Quest/touch acceptance.

## Source asset inspection

Read both local PDFs: `Assets/Skog/Documentation/SkogGettingStarted.pdf` and `SkogShaderGuide.pdf`. Skog v1.0 credits Emily Cornell (2025) and describes native URP shader graphs, channel-based tinting, native LODs and vertex-colour/wind-texture deformation. Imported inventory: 15 prefabs across Birch, Maple, two conifers, Bush, Juniper, Fern, Flower, Grass, two mushrooms and four rocks. Source tree materials use one material per mesh LOD plus a separate billboard material; native instancing is enabled. Local guides do not prove standalone Quest stereo/performance compatibility.

Representative native LOD triangle counts: Birch 418/209/2 billboard; Maple 2652/765/2 billboard; Bush 88/52/2 billboard; Fern 128/64; Grass 108; rocks 136–284 at LOD0. No source prefab runtime scripts were required; do not attach the supplied GPUInstancingDemo or import its 5,000-instance recipe into gameplay. No dedicated logs/branches are included.

User supplied the imported free Skog package. No asset was downloaded or invented as a substitute. Source package paths and metadata are retained. The PDFs identify the author but do not supply a separately found license text/source listing; retain the user's acquisition/license record before external distribution. This is provenance tracking, not a claim that free means unrestricted.

## Composition and editability

The new scene preserves all original GameObjects/hosts and mission references. `WoodlandHabitat` adds separate editable Terrain, Trees, Shrubs, Rocks, FallenWoodlandDetails, DecorativeBackground_NoCollision and OptionalGroundDetail hierarchies. OptionalGroundDetail contains independent Ferns/Grass/Mushrooms/Flowers/LeafLitter roots for review and performance A/B. There is no runtime density/quality script or Quest-only dependency.

| Category | Instances |
| --- | ---: |
| Woodland trees (Birch/Maple) | 70 |
| Outer/decorative trees | 90 |
| Bush/Juniper shrubs | 80 |
| Ferns | 100 + 11 feeding-edge accents |
| Grass clumps | 160 |
| Rocks | 36 |
| Mushrooms | 32 |
| Flowers | 24 |
| Leaf-litter patches | 32 |
| Fallen Birch instances | 2 |
| Total linked prefab instances | 637 |

A central elliptical clearing and canopy-aware protected corridors connect refuge/launch to all food positions. Food protection keeps tall/obstructive vegetation beyond 3.5m plus conservative footprint allowance; small details stay outside an 0.85m interaction buffer. Refuge and launch clearances are preserved. Distribution uses seeded sampling, finite attempt caps, terrain slope limits, obstacle exclusions, nonuniform noise patches and varying yaw/scale. Outer woodland extends across terrain slopes and the decorative mesh without creating a background collider.

Source TerrainData is copied from the currently saved 150m preview. All 66,049 sculpted height samples and existing alpha weights compare exactly with the source; terrain layer resources are project-owned copies, with the meadow layer referencing Skog's supplied grass texture/normal. No SetHeights, SetAlphamaps or terrain regeneration is used. The source terrain remains unchanged and the copy stays manually sculptable. Manual sculpting does not auto-move vegetation or mission anchors.

Project variants/material copies live in each integration folder's Prefabs/Materials/Terrain directories, under Assets/WoodlandVegetation. Meshes/textures continue referencing intact Skog assets. Native prefab links and original source assets are retained; no permanent combined forest mesh. The leaf patch is a small project-authored nine-card mesh using Skog's existing MapleLeaf opacity texture, not new third-party artwork. Fallen details use two actual Skog Birch instances rotated on their sides; original meaningful FallenLog remains as requested.

Original WoodlandGraybox stays active as reversible backup. Only old ground/clearing, visual ground skirt, old decorative forest and edge-marker renderers are hidden. The duplicate Ground_60x60m BoxCollider alone is disabled; original tree/obstacle/refuge colliders and important graybox landmark visuals remain until replacement validation is authorized. Those retained stylized obstacles are still visible; this increment does not claim every old visual has been safely replaced. Sky, sunlight, ambient, particles and environmental components are preserved. Flight bounds remain the original 60 × 60 × 12m box, so the 150m habitat is not yet a 120m-diameter playable expansion.

## LOD, materials and performance policy

Supplied distant billboard silhouettes disappeared from oblique/overview captures; forcing mesh LOD1 restored them. Final project variants disable the billboard renderers and use the supplied low-poly mesh fallback. Source billboard children/assets are retained; native LODGroups remain. The first candidate also exposed duplicate Juniper thresholds in the initial generic policy; the final mesh policy removes that invalid threshold sequence. Verify actual headset transitions; source package support alone is not proof.

Project foliage materials use cohesive green tints shared across mesh LODs, reduced gloss, instancing enabled, translucency disabled and native new-vegetation shadow casting off. Original scene lighting/shadows are not changed. Wind defaults off: the guide's vertex-colour/wind-map support is understood, but Quest stereo/frame cost has not been measured. Optional subtle wind must be evaluated later on project material copies, never enabled by changing source material/shader files.

Only three nearby new tree capsules plus the TerrainCollider are enabled in the new habitat. All new source rock collision and decorative/leaf collision is disabled; no new MeshCollider. Existing gameplay obstacle collision remains. Keep the same conservative geometry across Quest/Android/PC, then use LODs and the optional detail root for measured comparisons without changing current rendering profiles. Mesh fallback, alpha overdraw, shared source texture memory and hundreds of renderer instances remain performance risks; no Quest/Android timing or thermal claim is made.

## Reproducibility, reruns and rollback

Open **BirdLife → Environment → Build Skog Playable Habitat**. Choose bounded seed/category counts and generate a NEW candidate. The tool requires one clean, saved scene, reads the saved preview and never overwrites any prior output. Each folder contains a PlacementRecipe.json with parameters, source terrain hash, prefab references, exact positions/scale/yaw, hidden original renderer paths and the targeted old-ground collider change. It restores the previously open scene after generation. This is a candidate-scene workflow; do not rerun expecting it to update a manually edited scene or realign existing plants.

For rollback, stop Play and open original `Assets/Scenes/FlightPrototype.unity`; source gameplay and settings need no revert. Keep candidate folders for review/history as requested. Artist edits are made to the chosen candidate and its own copied Terrain/materials, never to Skog or the preview. Main-scene replacement, expanded boundaries and any realignment tool remain separate authorized work.

## Verification performed and limitations

- Determinism check: both generated recipes have identical category, position, yaw, scale and collision values for all 637 instances after excluding candidate-specific asset paths. Neither candidate was overwritten. Final Editor state: Play stopped, reviewed candidate open, scene clean.
- Final Editor tool compilation: zero reported errors/warnings. Final candidate saved/reopened clean, zero missing scripts and zero unsupported/error materials. Seven original gameplay/landmark positions stay untouched; three original FoodCollectible components retain their motor/mission links and required count=3.
- Terrain height/paint equality passed; three food-position ground rays each hit only TerrainCollider at Y=0.00012207m. Refuge platform top still Y=0.4. Exactly one XR Origin and both original ParticleSystems retained.
- Saved-scene comparison retains all 1,223 original serialized chunks. Changes to old components are 102 renderer enable flags, one ground collider flag, scene-root additions, and serialization of the existing HMD alignment defaults (enabled/0.18m/12) into the copied QuestFlightPosture. No HMD behavior/settings were changed. Original RenderSettings/lighting/navigation settings remain equal.
- Actual Play Mode frames advanced (3119 to 15605). The focused programmatic route used BirdMotor.Tick and real CharacterController contacts, followed by the normal food/mission update methods: 1,983 steps, three grounded collections, ReturnToRefuge, takeoff, grounded physical arrival, Completed and successful restart. No teleport or state assignment was used to complete the mission. This bypasses physical device inputs and is not a human route/flight-feel test.
- Runtime camera-mode selection retained one active camera in Android and Quest. However Android touch activation during this Editor test emitted Input System errors: `Could not create device with layout 'Gamepad'` / `Cannot instantiate device layout 'Dpad' as child of '/Gamepad'`. Touch validation is NOT passed. No input code/layout change was attempted within the environment scope, and the cause is not attributed to the habitat without a separate reproduction investigation.
- SHA-256 comparison preserved all 1,163 pre-existing Assets/Packages/ProjectSettings files at the protected-source checkpoint, including every Skog file, FlightPrototype, terrain preview, code, profiles, XR settings and .meta. New asset metadata pairs checked. Root workflow README updates are intentional documentation changes after that checkpoint.
- Isolated overview/refuge/feeding-area/forest-height renders inspected; geometric placement and mesh fallback look correct in those views. Original graybox obstacles remain visibly stylized, distant material transitions/forest coverage need human review, and wind remains disabled. No APK/commit/push, physical touch/keyboard/controller test, Quest stereo/comfort/performance or Android/PC player test was performed.

## Authorized visual cleanup — 2026-11-18

Only the reviewed `Habitat_19427 1/WoodlandHabitat_Playable.unity` candidate was edited. Inspected all 327 WoodlandGraybox transforms, renderer states, colliders and scripts. Disabled only the twelve MeshRenderer components under `WoodlandGraybox/DecorativeDetails`: `LeafLitter_01` through `_06` and `FallenTwig_01` through `_06`. These have no colliders or scripts and are superseded by Skog-based leaf litter and fallen details. No GameObject was disabled or deleted. Undo is available in the editing session; persistent reversal is to re-enable these twelve renderers.

Previously hidden ground/clearing/skirt/background/boundary-marker renderers remain hidden. Original eight trees, six shrubs and LargeTreeLandmark remain visible because their trunk/crown/box colliders are active and nearby Skog instances do not constitute validated shape-matched replacements. StandingStoneLandmark, Boulder, FallenLog, RestStump, RestRockShelf and the refuge/nest retain visible collision cues and meaningful landmarks. FeedingPatch and FoodPlaceholder meshes remain visible to identify collectible interactions; their mission references and normal runtime visibility behavior are unchanged. Both ambient ParticleSystems remain visible. This is a deliberately limited cleanup: hiding collision-bearing primitives without replacing their visible shapes would create invisible obstacles. Existing hidden edge colliders are preserved containment geometry, not newly introduced invisible obstacles; boundary redesign remains separate.

All 605 candidate LODGroups have strictly descending thresholds. The captured console and subsequent Play test did not reproduce SetLODs warnings; no LOD level or prefab was changed in this cleanup. Earlier first-candidate generation warnings and its superseded policy are historical, not a reason to remove valid levels from this candidate.

Verification: saved-scene chunk comparison shows exactly twelve MeshRenderer enabled flags changed, with no other serialized changes. Final reference/material/terrain checks passed: three foods at original positions with mission/motor links, zero height/paint differences, one TerrainCollider hit per feeding point, refuge support intact, zero missing scripts/error materials, 637 linked prefabs, one XR Origin, two ParticleSystems and no script compilation-failure flag. No C# source change or fresh project recompilation was needed. The programmatic BirdMotor/CharacterController mission route again passed 1,983 steps, three portions, takeoff, grounded refuge completion and restart. This bypasses physical inputs; sampled Play frame counters did not advance between remote samples, so it is not evidence of continuous real-time flight. Existing Input System Gamepad/Dpad touch errors reproduced and were left untouched.

Play was stopped. An Editor dirty flag was investigated by saving a separate ignored snapshot: it was byte-identical to the saved candidate, then the candidate was safely reopened and reference-checked. Representative saved-scene renders were inspected. Temporary Pipeline test configuration serialization was restored to its exact baseline SHA-256; original FlightPrototype, Skog assets, TerrainData, gameplay/input/XR/settings/profiles and metadata remain unchanged. Physical Quest/Android/PC controls, performance and human visual acceptance remain pending. No APK, commit or push.
