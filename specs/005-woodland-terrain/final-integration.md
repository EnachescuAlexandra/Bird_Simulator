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


## Quest alignment stabilization - 2026-11-20

Authorized follow-up after milestone 42caf5a, resumed without resetting partial edits. This section supersedes only the earlier proposal/pending-implementation status; physical acceptance is still pending.

### Minimal implementation

QuestFlightPosture now derives the lateral target from `Camera.transform.position - VRViewpoint.ViewAnchorPosition`, transformed with `Visual.parent.InverseTransformVector`. The existing first-person observation anchor is bird-relative and unshifted by the visual adjustment. Apply an absolute local offset from the cached original Visual position, never from the already-adjusted mesh. Camera/head rotation does not enter the calculation; physical position and bird heading are separate inputs to the coordinate conversion. The target remains bounded to +/-0.18m, smoothing remains 12/s. No lean-calibration/sample-distance gate controls visual alignment anymore; valid current HMD tracking is still required.

LateUpdate applies the adjustment after viewpoint placement. An Application.onBeforeRender callback (order 100) refreshes it after late tracked pose updates. Both evaluations reuse the same frame-start offset and exponential blend: there is one smoothing integration per rendered frame, even if the callback runs repeatedly. Disabling the component unregisters the callback and restores the original position; third-person, suspended following and disabled feature also restore it. Missing tracking targets zero; recovery does not need lean calibration for the visual correction. Existing view placement/tracking recovery and explicit X recenter remain untouched.

FlightPrototype's only serialized change is `VRViewpoint.turnFollowEnabled: 1 -> 0`, applied via Editor SerializedObject. The existing Inspector option and all other yaw-follow parameters remain available. BirdMotor, lean evaluator, QuestFlightInput, joystick arbitration, input actions, XR camera/Origin hierarchy, terrain, habitat, collision/boundary data and rendering/build settings are unchanged. No new automatic camera positioning or recentering is added.

### Behavior and tradeoffs

- Physical lateral lean still steers through the existing calibrated raw-position evaluator when the stick is neutral. An active stick retains priority; the two inputs are not added. Looking around is not a steering command. Lean neutral remains the explicitly calibrated tracking-space direction, not the current gaze direction.
- Reset/restart/tracking interruption retain their existing lean-calibration invalidation. Hold X while neutral to re-enable calibrated lean steering; visual alignment works independently before that. This change does not silently auto-calibrate the lean mechanic.
- Without automatic yaw-follow, bird heading changes do not rotate the XR Origin/view direction. Users must physically look/turn to face the changed heading or deliberately use the existing held-X recenter. The bird may be seen side-on or behind after large heading differences; lateral-only visual translation cannot solve that orientation difference without changing this comfort experiment. Do not rotate the mesh independently of its gameplay heading to hide it.
- Forward/vertical displacement, physical pivot translation, excursions beyond the lateral cap and smoothing lag remain visible limitations. The feature aligns only the bird-local lateral component; it cannot guarantee the mesh encloses the viewpoint for every 6DoF pose. XR frame timing/comfort and explicit recenter rotation require headset validation.

### Focused verification and repeatability

Unity compilation completed without errors. `tests/quest-alignment-regression.cs` is a reproducible Pipeline eval snippet outside Assets; it creates an additive unsaved test scene and a temporary XRHMD only if no HMD already exists, removes them in finally, and preserves the source scene's dirty state. Run in a stopped Editor using `unity command script eval_file <absolute-path-to-tests/quest-alignment-regression.cs> --project-path <Unity-project-path>`.

543 assertions passed: 75 combinations of bird/origin headings and lateral offsets, translated roots, invalid lean calibration, independent head looking, clamp, no camera/root/visual rotation changes, neutral return, single smoothing step across repeated before-render callbacks/latest poses, perspective/feature/suspend restore, tracking loss/recovery, explicit recenter target, shared reset translation, and unchanged lean signs/neutral/stick priority. These invoke production component paths with simulated poses/reflection. They do not prove real TrackedPoseDriver ordering, physical X/B events, actual motor reset/restart lifecycle or headset performance/comfort. Earlier inspection snippet errors were diagnostic harness errors, not gameplay compilation failures. No Play Mode or APK was needed for this isolated regression.

The main scene became dirty in the Editor after recompilation/reconnection; that unsaved state was preserved, not saved or discarded by the tests. The on-disk main-scene diff remains exactly the one yaw-follow flag. Existing unrelated ProBuilder settings, feature-002 task edits, StaticGrayboxView experiment and Resources metadata are preserved.

### Short physical Quest 2 acceptance

1. Start FlightPrototype first-person. Look forward and hold X in a neutral seated/standing posture. Without touching the stick, lean left/right repeatedly, returning to neutral. Bird turning must follow lean; body must settle laterally without persistent drift. Test the same while flying.
2. Hold a small lean through gradual 45/90-degree bird turns, then return neutral. Separately look left/right/up/down without translating; looking alone must not steer. Physically turn your torso/headset, noting that head pivot can translate the HMD and the lean axis remains the calibrated one.
3. Use joystick steering with and without lean. Verify stick priority, then release it and verify lean resumes. With yaw-follow off the view must not be automatically rotated; assess whether physical looking and deliberate X recenter are usable for the presentation.
4. Press B into third-person and back; check original third-person body position and smooth first-person lateral reacquisition. Recenter while offset, then perform Return to Nest and mission restart; verify no persistent body offset. Recalibrate X before testing lean again.
5. Briefly remove/resume the headset or interrupt tracking safely. Verify recovered visuals without lean calibration; then hold X neutral and confirm lean steering works again. Do not walk outside the physical safe area to test the compensation limit.
6. Complete three foods/refuge/restart; check visual jitter, late-pose lag, comfort and existing controls. Physical Quest results and Android regression remain pending; no claim of device acceptance is made.

Revert experiment through the existing turnFollowEnabled Inspector checkbox, with a clean saved scene and explicit device A/B review. To reverse this implementation, restore only the two adapter script edits and the scene flag from milestone 42caf5a after preserving subsequent work; never reset the whole working tree. No commit, push, APK, habitat regeneration or unrelated configuration change was performed.

Resume verification (2026-11-20): preserved the partial implementation and all unrelated local edits. The final read-only live scene audit timed out (504 after 30s); status then reported STATUS_ALL_UNREACHABLE. That audit was not counted as passed. Prior successful compilation/543-assertion results apply to the unchanged implementation. Final static checks confirm the scene differs only by the yaw-follow flag; all landmark/reference/habitat data are unchanged. Lean/calibration/tracking evaluator source, BirdMotor, QuestFlightInput, manifest/lock, QualitySettings and existing script/scene metadata match HEAD. Scoped whitespace checks passed. No additional live Play Mode or physical device validation was performed on resume.


## Restored heading-follow with corrected pivot - 2026-11-20

This authorized follow-up supersedes the previous no-yaw-follow experiment as the intended final behavior. Keep the calibration-independent actual camera-to-anchor visual alignment, 0.18m cap and single smoothing integration. Restore the main scene's existing turnFollowEnabled=true (matching 42caf5a), preserving both first- and third-person heading-follow.

Root cause: rotating XR Origin about the leaned camera makes the tracking-space neutral point orbit the camera. Returning the physical head to its original local neutral position then leaves an artificial world-space offset. At 0.15m/90 degrees, the geometric residual is sqrt(2)*0.15m. Visual correction alone cannot remove that reference-frame error, especially its longitudinal component, within a lateral-only cap.

VRViewpoint now rotates only XR Origin around the current unshifted observation anchor, using world up, after its existing anchor translation. This transports the neutral head point with the bird and rotates physical displacement consistently. No tracked camera local position/rotation write is introduced. Normal immediate steering-follow retains its existing response; the optional limited mode, calibrated yaw offset, explicit X recenter and B controls remain. Physical looking never sets bird heading.

Discontinuities now engage the configured recovery speed (25 degrees/s, timestep capped at 0.05s), even in normal immediate mode. Suspend/resume retains the calibrated yaw reference and engages recovery instead of storing a transient offset. Explicit successful X recenter clears recovery. Initialize previous bird pose in Awake to avoid a false first-frame discontinuity. Reset/restart may temporarily leave a heading lag during safe catch-up; it is not claimed to be visually instant. Existing tracking-settle Origin placement and deliberate X recenter remain unchanged.

The loaded main scene was already dirty. Only the requested serialized flag was restored on disk and through Editor SerializedObject, without saving/discarding other unsaved Editor work. Main-scene bytes again match the milestone; no habitat, mission, input, XR/URP or build-profile changes were needed. Changes remain uncommitted.

Extended regression snippet covers actual hierarchical pivot rotations, both perspectives, repeated quarter-turns with 15cm lean and neutral return, preserved camera local pose, restart and suspend recovery rate/convergence, recenter geometry, original lean/stick arbitration and the prior calibration-independent compensation checks. Compilation passed; extended Editor result is recorded below when available. These are isolated simulated-pose tests, not a physical device acceptance.

Physical acceptance: calibrate X neutral; fly/lean left and right with no stick; repeat lean 15cm -> gradual 90-degree turn -> neutral in both directions; repeat several full turns, independently look around, and combine stick/lean to check stick priority. Repeat B switching, X recenter while offset, Return to Nest, mission restart and headset tracking interruption/recovery. Confirm no persistent separation after settling, stable wings/body, viewpoint follows steering in both modes and recovery causes no uncomfortable snap. Complete the food/refuge/restart loop. Physical pivot translations, beyond-cap/forward/vertical excursions, smoothing lag and explicit recenter comfort remain device-test limitations. No APK, commit or push.

Verification result: compilation completed without errors; 6,361 assertions passed in the expanded isolated Editor regression. The negative control reproduces ~0.212132m with the former pivot, while 960 gradual steering ticks across 16 quarter-turns in both perspectives return to neutral without persistent geometric error. Numerical tolerance is 0.0002m (0.2mm) for positions and 0.0002 degrees for yaw; the initial tighter tolerance rejected ordinary float rounding (0.0000305 degrees), not a visual alignment failure. Recovery tests verify the first 20ms step is <=0.5 degrees at 25deg/s and convergence thereafter. Source scene dirty state was preserved, temporary scene/HMD cleaned up; no saved runtime edits. Main scene, motor, input adapter, package lock/manifest, Quest/Mobile rendering assets, quality assignments and existing metadata match 42caf5a. The 543-assertion/no-yaw-follow record above remains historical; this restored-follow result supersedes it. Physical Quest remains pending.

Final live inspection: stopped Editor, compilation-failure false, yaw-follow enabled, 0.18m cap, Visual at original local position, zero missing scripts, one Terrain and one active TerrainCollider, no temporary HMD. Scene was clean after recompilation/asset reload; no explicit save/discard of the prior dirty scene was issued. The isolated test itself preserved its starting dirty state. Physical input/lifecycle tests remain pending.
