# Feature 009 integration and validation — 2026-12-04

## Integrated functionality

The saved `Assets/Scenes/FlightPrototype.unity` uses its existing **Gameplay Session** object. Added components: SessionClock, DayCycleController, SurvivalStatistics and SessionSummary. Existing GameplaySession references all four; SurvivalHud references clock/controller; statistics references the existing SurvivalCondition. The environmental controller references the existing **Directional Light** and `Assets/Gameplay/DayCycle/DefaultDayCycle.asset`.

Only Survival starts the clock/environment/statistics. Day end captures the summary, disables player input, motor ticking, collection, conditions and respawn without teleporting the bird or changing any tracked camera transform. The nightfall environment remains while viewing results. Restart restores the motor before the existing reset path; menu/other modes restore the captured light rotation/colour/intensity, skybox/sun reference and all changed ambient settings. Existing recovery/view changes do not touch the new clock. No flight-dynamics, food-placement, XR/URP configuration or Blender edits were made for this feature.

## Inspector and reuse

- **Gameplay Session → SessionClock:** Duration Seconds **300**, Start Hour **6**, End Hour **20**. Use ascending hours within this same virtual day. Duration is active real-world time; pause is excluded. No five-minute test was run.
- **DayCycleController → Profile:** open **DefaultDayCycle**. Normalized phase starts are Morning .08, Midday .35, Afternoon .52, Sunset .78 and Nightfall .94. Keep them ascending. Edit sun elevation/azimuth and intensity curves, directional/sky/ambient gradients, star visibility curve and sky template. Ambient defaults intentionally retain navigation visibility.
- **SurvivalStatistics:** Severe Hunger 75%, Low Energy 20%. The severe-duration bucket is the union, with no double counting. These and Feature 008 values are gameplay choices, not validated biological measurements.
- **SurvivalHud:** retains existing background, bar colours and VR Offset controls. Added phase/time, countdown and progress above the Hunger/Energy bars in a 300×216 panel.
- Reuse in another scene/mission: add SessionClock and DayCycleController, assign a compatible directional light and profile, then call `clock.Begin()` and `controller.BeginCycle()`. Pause with `clock.SetPaused(...)`; on exit call `clock.Stop()` and `controller.RestoreEnvironment()`. No condition/food/motor references are needed. Clone the profile asset for different visual settings. Weather, seasons and overnight wrap are not implemented.

The sky is a single procedural skybox pass with gradients and sparse analytic stars; it uses one runtime material instance, no downloaded textures, extra lights, particles, probe updates or realtime GI. Optional moon omitted. The original panoramic material remains unchanged. Star appearance and mobile cost require manual/device validation.

## Actual checks and evidence

1. Pipeline inspection: scene was stopped and clean before integration; one existing directional light, panoramic skybox, Trilight ambient. CLI 1.3.0 was current. No package updates.
2. Unity `script recompile_status`: **completed**, failed=false, compilationFailed=false, errors=[] after the final runtime/shader changes. Integration also checked ShaderUtil messages: **[]**.
3. Pipeline added/wired components and created profile/material, then saved the scene. [Serialized integration evidence](../../tests/Feature009/integration-evidence.json): all eight checked session/statistics/HUD references true; controller configured; duration 300; original Skybox/Panoramic restored; six profile samples recorded. Scene dirty flag after Play was true; it was subsequently saved, not discarded. [Final save evidence](../../tests/Feature009/save-evidence.json): saved=true, dirty=false, duration=300, Play stopped.
4. Exactly **one 6-second accelerated Survival session**: **192 advancing frames**, countdown 00:06→00:00, progress 1, automatic completion and condition/motor suspension true. Summary duration=6, final/average hunger≈100, energy=100, food=0, resting=6, flying/gliding/ground movement=0, severe condition=6, near refuge=true. Activity durations partition the session. This stationary check does not validate active-flight/feeding statistics.
5. Same run returned to menu: exact original skybox/sun, sun rotation/colour/intensity, ambient mode/intensity/three colours restored; motor enabled again. Runtime test duration restored to 300 and saved scene default independently verified. [Raw smoke evidence](../../tests/Feature009/smoke-evidence.txt).
6. Console inspection after the run: **no new runtime errors**; ground-truth console errors/warnings=0. Pipeline retained one historical 08:51 Feature 008 screenshot path validation error (before Feature 009), not a new game exception.

**Smoke limitation:** the synchronous Pipeline eval blocked the first frame; unscaled active time consequently jumped from Sunrise into Afternoon in this six-second test. Runtime telemetry captured Sunrise, Afternoon, Sunset and Nightfall. The script's aggregate `Essential smoke PASS` flag is **false**, because it additionally demanded all six phase labels; mechanical countdown/completion/restoration checks individually passed. No second run was performed, as requested. Morning/Midday are represented by profile evaluation only. Do not treat those evaluations or shader compilation as visual acceptance.

### Phase evidence: evaluated presentation values, not screenshots

| Phase / sample progress | Sun elevation | Intensity | Horizon RGB | Stars |
|---|---:|---:|---|---:|
| Sunrise / 0 | 7° | .650 | 1.000, .600, .370 | 0 |
| Morning / .20 | 31.19° | 1.014 | .820, .700, .665 | 0 |
| Midday / .43 | 64.67° | 1.226 | .640, .800, .960 | 0 |
| Afternoon / .65 | 35° | 1.082 | .712, .698, .792 | 0 |
| Sunset / .86 | 4.83° | .494 | .941, .283, .132 | .082 |
| Nightfall / 1 | -8° | .030 | .120, .180, .300 | 1 |

No per-phase screenshots or extensive visual comparisons were taken, per the efficient-verification request. All visual/comfort acceptance remains manual.

## Remaining manual checks

Temporarily lower SessionClock duration in Inspector (for example 60 seconds), enter Survival and observe all phases, stars, terrain visibility, HUD time/bars and the summary. Try feeding and several activities, pause/resume, recovery/view changes, end-of-day Restart Session/Main Menu, and switch to Exploration/Foraging to confirm original lighting/unlimited play. Restore duration 300 afterward. No new recovery or camera/input behaviour was introduced.

Free Exploration/Foraging regression is **static isolation inspection only**, not a new full gameplay/device pass. Feature 008's previous results and outstanding device tasks remain unchanged. Physical Android and Meta Quest checks remain open for controls, HUD/menu interaction/readability, tracking, comfort, sky/stars and performance. No APK was built.

## Exact Feature 009 file manifest

Paths below are relative to the repository. New Unity assets include their Unity-generated `.meta` files; existing metadata/GUIDs were preserved.

- New runtime files under `BirdLifeSimulator/Assets/Gameplay/Runtime/`: `SessionClock.cs`, `DayCycleProfile.cs`, `DayCycleController.cs`, `SurvivalStatistics.cs`, `SessionSummary.cs` (+ each `.meta`).
- Modified runtime files in the same folder: `GameplaySession.cs`, `GameplayMenu.cs`, `SurvivalHud.cs`, `SurvivalCondition.cs` (only exposes/reuses existing refuge proximity).
- New `BirdLifeSimulator/Assets/Gameplay/Shaders/DayCycleSky.shader` (+ `.meta`), `Shaders.meta`, `DayCycle.meta`, `DayCycle/DayCycleSky.mat` (+ `.meta`) and `DayCycle/DefaultDayCycle.asset` (+ `.meta`).
- Modified scene: `BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity` (existing Gameplay Session components/references; existing light only changes at runtime).
- New SDD: this record, `spec.md`, `plan.md`, `tasks.md`, `checklists/requirements.md` in `specs/009-day-cycle-and-session-summary/`.
- Updated `.specify/feature.json` (local feature selector), `specs/006-gameplay-modes/roadmap.md`, `docs/ai-usage.md`.
- New test/integration helpers/evidence under `tests/Feature009/`: `inspect.cs`, `integrate.cs`, `smoke.cs`, `verify-integration.cs`, `save.cs`, `smoke-evidence.txt`, `integration-evidence.json`, `save-evidence.json`. These are outside Assets and are not runtime installers or shipped gameplay.

No stage, commit, push, Feature 010, weather or difficulty work. Unrelated existing dirty assets/settings/prefabs and Feature 008 records were preserved.

## Original cloud appearance correction — 2026-12-04

The student manually confirmed the day cycle appears to work and requested restoration of the original clouds. Pipeline inspection identified `Assets/Flight/Materials/Atmosphere/WoodlandDaySky.mat` using Skybox/Panoramic and `WoodlandDayPanorama.png` (1024×512). Clouds are baked into this texture, not separate scene objects. Replacing that material with the procedural sky removed its cloud imagery.

The correction derives a **512×256 cloud coverage mask** from the original panorama: remove its row-wise blue background using the minimum red/blue ratio, retain the pale cloud silhouettes, then average down. The original panorama/material/import settings remain untouched. New `Assets/Gameplay/DayCycle/WoodlandCloudMask.png` and its `.meta` are saved with mipmaps, linear sampling, compression, horizontal repeat and vertical clamp. Shader cost adds one texture lookup and panoramic coordinate mapping in the existing sky pass; no cloud objects, lights, particles, downloads or volumetrics.

Modified runtime/presentation files: `DayCycleProfile.cs` (Cloud Mask, Cloud Opacity, Cloud Rotation and Cloud Color gradient), `DayCycleController.cs` (binds those properties on its existing runtime material), `DayCycleSky.shader` (cloud overlay with soft horizon fade and star attenuation), and `DefaultDayCycle.asset` (serialized mask/settings). No scene component/reference, gameplay, flight, timing, statistics or lifecycle code changed. Existing sky, sun and star curves are unchanged.

**Inspector:** on DefaultDayCycle, Cloud Opacity defaults to **1.5**; use **0** to hide clouds or increase up to 3 for stronger coverage. Cloud Rotation rotates the panorama in degrees. Cloud Color sets day-progress tints: warm dawn (.96,.72,.57), pale daylight (.93,.96,1), warm sunset (.95,.48,.30), muted blue night (.16,.20,.30). This is a lightweight artistic lighting approximation, not physical cloud scattering. Cloud Mask may be replaced by another compatible equirectangular coverage mask.

Essential checks: Unity compilation completed, failed=false, compilationFailed=false, errors=[]; shader messages=[] after import and verification. [Integration evidence](../../tests/Feature009/cloud-integration-evidence.json): nonempty source-derived coverage, saved profile, original sky unchanged, scene dirty=false. [Material-binding evidence](../../tests/Feature009/cloud-verification-evidence.json): correct 512×256 mask reference, texture binding=true, configured tints/opacity, original panoramic sky still active, scene stopped/clean, session duration remains 300. No Play Mode run, screenshots, full regression suite or device validation for this correction; the student will verify the visual result. Geometry/mask reuse does not establish exact pixel-for-pixel reproduction after recolouring/downsampling.

Additional helpers/evidence: `tests/Feature009/inspect-clouds.cs`, `integrate-clouds.cs`, `verify-clouds.cs`, `cloud-integration-evidence.json`, `cloud-verification-evidence.json`. Updated this record, existing tasks and AI usage only; no new feature.

## Final refinement - early termination integration - 2026-12-05

Feature 008 now has an explicitly authorized optional critical-hunger termination. SurvivalSessionResult includes SurvivalEndReason (Nightfall=0, CriticalHunger=1); SessionSummary supplies a reason-specific title/feedback, and GameplayMenu retains existing navigation. GameplaySession.EndSurvival shares the existing safe motor/input/needs/respawn stop and now explicitly stops SessionClock for both reasons. The day controller/profile/lighting/clouds/stars and normal 300-second clock configuration are unchanged.

One accelerated sequence confirmed critical termination at 2.5094s, clean Restart Session, and normal Nightfall at 2s with failure temporarily disabled. Snapshot durations/reasons were preserved. Default 300/150/60 values and enabled critical rule were restored/verified, scene stopped/clean. See [Feature 008 evidence](../008-needs-based-survival/tasks.md#final-refinement-evidence---2026-12-05) and [raw smoke](../../tests/Feature008/refinements-smoke.json). No repeat day-cycle visual or device test is claimed.

## Summary VR placement follow-up - 2026-12-05

The existing shared GameplayMenu now places full VR panels in LateUpdate after viewpoint compensation, resamples the current viewing pose on every opening and keeps the full menu/summary world-stable while open. Summary state/logic, statistics, termination reasons, timing and environment are unchanged. Essential preview-scene projection check for a summary panel: centre (.5,.5), distance 1.7m, XR raycaster enabled. This is Editor geometry, not physical Quest acceptance; both normal and critical summary placement/ray use remain for the student. See [Feature 006 record](../006-gameplay-modes/tasks.md#final-vr-pausesummary-placement-correction---2026-12-05).


## Superseding VR placement correction - 2026-12-05

Physical feedback identified the gameplay Pause button as the original issue and a regression in the subsequent full-menu placement change. Full main/Pause/summary panels now use their original Update placement, camera rotation and observer translation; only the small gameplay Pause button gains the objective HUD viewing-region correction in LateUpdate. Summary geometry checked in a temporary untracked Editor scene: centre (.5,.5), distance 1.7m, XR raycaster enabled. Summary callbacks remain GameplaySession.Restart / ReturnToMenu. Timing, statistics, termination and environmental presentation are unchanged. Physical Quest positioning/ray acceptance remains open. See Feature 006 final focused correction record.


## Human Quest demonstration evidence update

The student's [full-session and critical-hunger Quest recordings](../008-needs-based-survival/tasks.md#human-quest-demonstration-evidence-update) are now linked in the Week 10 README. They are physical Survival demonstrations, not comprehensive validation of day visuals, statistics accuracy, summary rays or the latest menu positioning. Existing Editor evidence retains its original scope; remaining physical acceptance and Android recordings stay pending. No new AI-run test or independent video assessment was performed.
