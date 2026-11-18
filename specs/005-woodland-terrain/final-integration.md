# Final woodland integration — 2026-11-18

Subsequent authorized scene cleanup: see [collision-cleanup.md](collision-cleanup.md) for the current replacement visuals, enabled Skog collision and clearing accents. Counts and retained graybox obstacle policy below describe the initial integration checkpoint.

Implemented in `Assets/Scenes/FlightPrototype.unity`; physical Quest/Android acceptance remains pending. This explicit main-scene integration authorization supersedes earlier preparation/candidate-only restrictions in this feature's history.

## Integration and rollback

The reviewed `Integrations/Habitat_19427 1/WoodlandHabitat_Playable.unity` supplied only its WoodlandHabitat root. The original main scene was retained, rather than replacing it with the candidate. No forest or terrain regeneration occurred. Main GUID remains `78e8c296706ce9043a8e26788c7e4e96`.

Before editing, AssetDatabase.CopyAsset created `Assets/Scenes/Backups/FlightPrototype_Week9_PreWoodland.unity`, whose content hash equals the original scene. For rollback, first preserve subsequent manual work, open that backup and Save As over FlightPrototype using the Editor, retaining the main .meta/GUID. Never replace the main .meta with the backup .meta. The backup has original box limits and circularBoundary defaults false, so the updated motor retains its old behavior there.

All original serialized objects survive. Among original script components, only BirdMotor bounds/options and automatic serialization of existing QuestFlightPosture alignment defaults changed. Mission/input/controller references and flight tuning are preserved. World transforms were preserved on reparenting. Original HMD source changes, Quest rendering, XR configuration, profiles, candidate, preview and Skog files remain identical to the protected baseline.

## Modular authoring

```text
WoodlandHabitat
  Terrain / EditableWoodlandTerrain_150m
  ProceduralVegetation
    Trees, Shrubs, Rocks, FallenWoodlandDetails
    OptionalGroundDetail / Ferns, Grass, Mushrooms, Flowers, LeafLitter
  ManualDecorations
  DecorativeBackground_NoCollision
WoodlandGraybox
  GameplayLandmarks
    Trees, Shrubs, Landmarks, Obstacles
    StartingRefuge, RestingSurfaces, FoodLocations
  GrayboxVisualBackup
    GroundAndClearing, VisualGroundSkirt, BackgroundForest
    BoundaryMarkers_60x60x12m, DecorativeDetails
  AmbientParticles
```

637 linked prefab instances reuse their generated materials, LODs and source meshes. Terrain remains editable, referencing the candidate's existing TerrainData with identical height/alpha data. Shared asset edits are visible in any scenes using those assets; explicitly duplicate TerrainData through the Editor if an independent experimental terrain fork is needed.

ManualDecorations is reserved for independently placed trees, rivers, ponds, rocks and future perch hosts. No automatic regeneration or anchor realignment runs after sculpting or in gameplay. Edit terrain, prefab transforms and manual additions independently; verify ground support after terrain changes near food/refuge. Perching/water behavior is future work.

SkogHabitatBuilder now refuses a source main scene already containing Terrain, before creating output folders. This was tested and prevents stacking a regenerated forest over final manual edits. Preview generation remains an independent unique-output Editor workflow. Runtime boundaries use serialized values and capsule geometry, without dependencies on habitat object names.

## Visibility and collision

Applied the candidate's 114 obsolete renderer disable flags, including twelve leaf/twig placeholders. WoodlandGraybox stays active. Visible meaningful trees, shrubs, landmarks, refuge and resting obstacles keep their colliders. The redundant old ground collider is disabled; Terrain supplies ground support. Four old invisible 60m-square edge BoxColliders are now disabled because the circular constraint replaces them. No new invisible collision walls or leaf MeshColliders were added. The habitat has one TerrainCollider and three new trunk capsules. Sky, lighting, environmental effects and both particle systems are retained.

## Shared flight boundaries

BirdMotor retains one platform-independent movement path and one CharacterController.Move per normal movement tick. The optional feature defaults off for other scenes/backups. Final Inspector values:

| Setting | Value |
| --- | --- |
| flightBounds center / size | (0,8,0) / (120,20,120) |
| circularBoundary | enabled |
| boundaryRadius | 60m |
| boundarySoftWidth | 10m |
| ceilingSoftWidth | 4m |
| vertical envelope | world Y -2 to 18m, including capsule extents |

The approximately 120m diameter stays inside Terrain's +/-75m edges. At current terrain heights (about -0.44..6m), the world-space 18m ceiling allows about 12m above the highest hills. It is not terrain-following: review ceiling height after major terrain elevation edits.

Across the last 10m, smoothstep progressively removes only outward displacement. Inward/tangential motion and normal steering remain available. Positive vertical movement tapers across the last 4m below the capsule ceiling. Final geometric containment covers overshoot/large delta time. There is no automatic return turn, heading override, teleport, camera operation or XR Origin adjustment. Sustained outward input slows toward a stop; turn inward to resume. Existing box handling retains the floor/ceiling contact semantics. Flight tuning, wingbeat, gravity and input adapters remain unchanged.

Forest/hills supply visual context. No boundary HUD/audio cue was added; physical review must determine whether the slowdown is understandable and comfortable, including at altitude. Mathematical containment does not prove VR comfort.

## Verification

- Compilation: zero reported errors/warnings. Zero missing scripts/error materials; all 605 LOD groups have descending thresholds.
- Three foods retain exact positions and motor/mission links; refuge support retained. Each food ground ray hits only TerrainCollider. Height/alpha data unchanged; 637 linked prefabs, one XR Origin, two original ParticleSystems.
- 4,320 mathematical cases: containment across headings/radii/displacements, inward/tangential preservation, no forced inward acceleration, ceiling taper and invalid-configuration rejection passed.
- Programmatic BirdMotor/CharacterController mission: 1,983 steps, three portions, takeoff, grounded refuge completion and restart. It bypasses physical inputs.
- Actual motor boundary test: eight headings, 1,200 steps. Maximum capsule envelope radius 59.30178m, top 17.69330m, step displacement 0.05463m in that test; heading remained unforced. Test setup temporarily seeded edge positions in Play, then ResetToRefuge restored the bird. No runtime edits saved.
- Input switching: four on-screen controls resolved on Gamepad without captured errors; one camera active per Quest/Android mode. Play frame samples advanced 2307 to 2745. OpenXR 1.17 fix retained; physical input is not accepted by this test.
- Generator refusal tested; ManualDecorations intact. Backup byte identity checked. Existing production files intentionally changed only: FlightPrototype.unity, BirdMotor.cs, SkogHabitatBuilder.cs. Added boundary helper/metadata and backup scene/metadata. Preexisting unrelated local changes are preserved.
- Both AndroidTouch and QuestStandalone profile scene overrides still reference FlightPrototype and its original GUID. Global EditorBuildSettings retains its preexisting SampleScene entry; it was not altered because platform profiles override it. Use the existing platform profiles.

## Physical acceptance pending

1. Quest 2: in a separately authorized device build, test tracking, lean/body alignment, independent looking/physical turns, recenter, wingbeat/controller buttons and suspend/resume.
2. Approach several edges and diagonals at low and high altitude. Check gradual slowdown, controllable inward/tangential flight and no access to decorative background. Hold outward input near the limit.
3. Climb repeatedly toward the ceiling, then descend. Check gradual stopping without heading/camera snaps or discomfort; assess whether forest context explains the limit.
4. Collect all three portions, complete at refuge, restart and reset during exploration. Inspect collision correspondence and support near food/refuge.
5. Android: repeat joystick, wingbeat, reset/restart, full mission, edge/ceiling, multitouch and resume checks. PC keyboard testing uses the existing adapter; no new PC profile was introduced.
6. Measure Quest/Android frame time, dropped frames and sustained thermal performance, including OptionalGroundDetail A/B. These device/performance checks remain unexecuted.

No APK, commit or push.


## Local woodland MVP milestone ? 2026-11-18

This milestone records the existing integrated prototype; it does not fix or change flight, tracking or viewpoint behavior. The user reports a physical Meta Quest 2 test confirming the complete three-food/refuge/restart loop, generally smooth VR flight, improved rendering clarity, woodland terrain/vegetation and basic tree/rock collisions. This supersedes the earlier blanket statement that no headset run occurred. It does not establish measured frame timing, thermal stability, every boundary/contact case or complete VR comfort acceptance. Android physical-device validation remains pending; T024 stays open.

### Known VR issues retained for the next iteration

- Intermittent first-person visual body drift and inconsistent perceived body rotation were observed on Quest. Natural independent head rotation and physical 6DoF movement are expected; persistent body displacement after returning to neutral is not.
- The current scene retains automatic yaw-follow (`turnFollowEnabled` and `immediateTurnFollow` enabled, deadzone 3 degrees, configured speed 25 degrees/second). VRViewpoint rotates the XR Origin around the current camera, while QuestFlightPosture derives visual compensation from the calibrated neutral displacement transformed through the changing tracking frame. A 0.15m lean / 90-degree yaw / neutral-return mathematical example leaves approximately 0.212m of horizontal frame error; this illustrates the coordinate interaction, not a measured headset displacement. The 0.18m compensation cap is not diagnosed as the root cause.
- The existing turn-follow path does not consume its detected discontinuity; SuspendView does not clear turnFollowReady, and immediate follow bypasses the configured speed cap. Reset/restart or perspective transitions therefore need focused review for discontinuous yaw behavior.
- Visual alignment shares the lean calibration gate. Tracking/focus interruption, reset/restart and rejected samples may invalidate calibration until the explicit held-X recenter action; joystick input can remain available. Fixed neutral-right lean steering and joystick priority must be distinguished from independent head looking or physical turning.
- Smoothed lateral-only Visual correction runs in LateUpdate, while tracked pose can update again before rendering. This can add transient lag and cannot fully correct forward/vertical displacement. No camera, XR Origin, motor root or collider correction is introduced by this milestone.

Future work should separately review automatic yaw-follow and derive bird-local visual error from the actual head/visual anchor relationship, independently of lean calibration, with safe reset/tracking recovery and XR update timing. Keep changes configurable and reversible, preserve independent head rotation, third-person restoration and the current offset limit until device evidence supports a change. This is a proposal, not implemented behavior.

### Commit contents and checkout checks

Include the main scene with its original GUID, original-scene backup, retained preview/candidate scenes and editable TerrainData, Skog source assets and project variants, Editor authoring tools, shared boundary helper, existing HMD visual compensation, OpenXR 1.17.0 manifest/lock and settings, build-profile/Quest quality configuration and SDD history. No forest or terrain regeneration is performed. Quest uses render scale 1.0 / MSAA 2x; AndroidTouch retains its existing mobile quality assignment.

Exclude ignored build/cache/log/local-notes output, the unreferenced StaticGrayboxView experiment and empty Resources folder metadata, unrelated ProBuilder Editor preferences and older feature-002 task edits. Preserve these local files without discarding them. Prior compilation/Editor mission/reference results remain recorded in this feature; this commit operation does not repeat Play Mode or produce an APK. Fresh-checkout metadata/GUID/package checks are static and do not replace importing the project in a clean Unity installation.


Static checkout audit: no missing asset/file metadata or duplicate project GUIDs were found. No original scene objects were removed; the original-scene backup matches HEAD. Both profile scene overrides use the main scene path (the profile format does not serialize its GUID here). Two unresolved texture GUIDs originate in the supplied Skog package: Conifer _BaseMap/_MainTex (`4b39b9607b49af54a91dda45d818ec29`) and Rocks _EffectTexture (`1c4d04d385f75424db9fb8e9fe4eab34`, also inherited by project rock variants). Conifers are not used in the habitat; project rock variants disable _SlopeEffect. These are source-package completeness limitations, not files silently excluded from Git; no replacement texture or source modification was invented. Other unresolved legacy references are confined to already-tracked sample/template assets (XRI UI/demo, default volume/PC renderer and tutorial icon), outside the new habitat changes. The package-cache scan is not proof of successful clean import; a fresh Unity import remains a separate validation. Auto-created PerformanceTestRunInfo/Settings JSON and metadata are temporary test output and excluded.
