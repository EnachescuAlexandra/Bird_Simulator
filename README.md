# Blackbird: First Flight

Blackbird: First Flight is my Computer Science bachelor's thesis project, an educational bird simulation exploring woodland habitats and environmental challenges through the perspective of a common blackbird (*Turdus merula*). The current alpha includes flight, exploration, a foraging mission and needs-based Survival; sourced educational content and environmental scenarios are planned.

Alexandra-Maria Enăchescu · Group 3E1, Faculty of Computer Science, Alexandru Ioan Cuza University of Iași

## Development progress

Weeks follow the project calendar; historical SDD feature labels are unchanged.

### Week 10 — Needs-Based Survival and a Virtual Day (30 November–6 December 2026)

**Progress:**

- Added Survival Experience alongside unrestricted Free Exploration and Predefined Missions → the existing three-portion Foraging Mission with physical refuge return.
- Implemented Hunger/Energy, food recovery, observed-activity energy costs, stationary/refuge recovery, gradual bounded flight penalties and continuous critical-hunger warning/early termination.
- Reused dynamic food distribution/respawn, retained all 20 candidates and improved feeding accessibility within the existing boundary.
- Added a configurable five-minute day, sunrise-to-nightfall lighting, sky, original woodland clouds and stars; compact time/condition HUD; statistics and a reason-specific final summary.
- Added event-driven Quest haptic feedback; corrected Android UI and the Quest gameplay Pause button; centralized supported restart commands through the session lifecycle.
- Completed a focused architecture review, compilation/reference checks, controlled Editor gameplay and accelerated smoke tests. Later UI checks used simulated camera geometry. Physical Quest Survival demonstrations are now available;

See [gameplay rules and exact configuration](docs/survival-mechanics.md), [architecture and concrete design patterns](docs/architecture.md), and Feature [008](specs/008-needs-based-survival/tasks.md) / [009](specs/009-day-cycle-and-session-summary/integration-and-validation.md) evidence.

**Demo Video:**

- [Meta Quest 2 — Survival: Full 5-minute Session](https://youtu.be/oeDSuj1336I)
- [Meta Quest 2 — Survival: Critical Hunger Scenario](https://youtu.be/ajJuo8wYfi0)

**AI Usage:**

- [AI Usage and Development Contributions](docs/ai-usage.md#week-10-documentation-and-contribution-summary--2026-12-05)
- [Week 10 Prompt Summaries and Evidence](docs/ai-evidence/selected-excerpts.md#e17--needs-based-survival-balancing-and-accessibility)

### Week 9 — Gameplay Expansion and Visual Integration (23–29 November 2026)

**Progress:**

- Adopted the Blackbird: First Flight title and added a main menu, scenario selection, Free Exploration and Food for Survival, with platform-specific instructions and cross-platform UI.
- Added pause, resume, restart and return-to-menu transitions, with flight-input gating and HUD visibility management.
- Implemented randomized food distribution across 20 editable candidate locations: 5–7 portions are normally available and collecting three starts the return-to-refuge objective.
- Created an original animated earthworm model and a preliminary blackbird model in Blender and integrated both into Unity.
- Implemented spatial ambient audio using blackbird recordings, played intermittently from different locations in the woodland to enhance immersion (spatial blackbird audio can be heard clearly after 1:00 meta demo).
- Reviewed modularity, separation of concerns and SOLID tradeoffs. A read-only comparison confirmed that bird visual integration did not modify the existing motor, camera components, HMD compensation, lean steering, yaw-follow or recentering code.
- Manually tested both modes, menu transitions, HUD and flight controls in the Editor, on Android and on Quest 2. Food collection, three-portion mission completion, randomized restart, recovery and state preservation also worked in the device tests.
- Recorded updated Android, Quest and Blender demonstrations. Two device-specific menu positioning issues and preliminary bird visuals remain for future work.

**Demo Video:**

- [Meta Quest 2 — Updated Gameplay Demo](https://youtu.be/mWvTrV0-bmU)
- [Android — Updated Gameplay Demo](https://youtu.be/o5giAwRZrok)
- [Blender — Original Earthworm Model and Animation](https://drive.google.com/file/d/17KiLtlmHOFGt_EDvSAfgmGhxokN09VIR/view?usp=drive_link)

**AI Usage:**

- [AI Usage and Development Contributions](docs/ai-usage.md)
- [Selected Week 9 Interaction Excerpts](docs/ai-evidence/selected-excerpts.md#e13--independent-scenario-dimensions)

### Week 8 — Partial Presentation and Prototype Validation (16–22 November 2026)

**Progress:**

- Demonstrated a cross-platform woodland prototype with takeoff, landing, steering, wingbeats, gliding and ground movement on Android and Quest.
- Integrated tracked Quest viewpoints, lean steering, yaw-follow and recentering with the shared flight motor; earlier device reports recorded remaining alignment and visual-quality concerns.
- Developed the woodland habitat, terrain, vegetation, obstacle collisions, flight boundary and refuge.
- Completed the food mission: collect three portions, then physically return to the refuge and land. Tested and recorded the prototype on both target platforms.

**Demo Video:**

- [Partial Presentation — Gameplay Recordings](https://youtu.be/0auMEFcCduk)
- [Partial Presentation — Android](https://youtu.be/VdesTKArf44)

### Week 7 — Preparation for the Partial Presentation (9–15 November 2026)

**Progress:**

- Extended the feeding mission to track three distinct portions and require a physical return to the refuge.
- Improved Quest yaw-follow, seated lean, arm-glide and mission UI, with focused checks and device observations.
- Refined woodland landmarks, collision handling and atmosphere, and prepared the prototype for presentation.
- Documented the remaining viewpoint alignment and visual-quality concerns from Quest testing.

**Demo Video:**

- No separate recording is linked for this milestone.

### Week 6 — Movement, Viewpoints and Food Collection (2–8 November 2026)

**Progress:**

- Added ground movement, bird-relative VR viewpoints, recentering and a reusable food collectible.
- Continued Editor, simulator and Quest testing; some viewpoint and device edge cases remained open.

**Demo Video:**

- [Week 6 — Meta Quest](https://youtu.be/03YimunzMkQ)
- [Week 6 — Android](https://youtu.be/R94lK_2XW2E)

These recordings originally used the development label “Week 3”; they remain in project-calendar Week 6 here.

### Week 5 — Woodland Graybox and Flight (26 October–1 November 2026)

**Progress:**

- Defined and documented the application's [Main Modules](https://docs.google.com/document/d/1s0xvUugMEB8GFLSb5C0Golx6jKGv3lgCni7PzFzqHis/edit?tab=t.0).
- Created an editable woodland graybox with a refuge, landmarks, feeding placeholders and a temporary bird.
- Added a shared flight motor and separate Quest, Android touch and keyboard inputs; tested the prototype on Quest 2 and Android.

**Demo Video:**

- No separate recording is linked for this milestone.

### Week 4 — Technical Foundation (19–25 October 2026)

**Progress:**

- Worked on the [State of the Art Research](https://docs.google.com/document/d/18zvAq05GNr29XjrC6TAuxqI5UiN1kP1nkBq7VYK1ikQ/edit?tab=t.0#heading=h.bcldxwdefncd).
- Set up the Unity project, separate Android and Quest configurations, and a shared technical foundation scene.
- Built both platform prototypes and performed basic device tests; detailed comfort and performance checks remained open.

**Demo Video:**

- No separate recording is linked for this milestone.

## Current prototype

Choose Free Exploration, Predefined Missions or Survival Experience. Free Exploration has no needs or time limit. Predefined Missions contains the original Foraging Mission: collect three portions, physically return to the refuge and land. Survival starts with Hunger/Energy at 100%, runs a 300-second virtual day, and lets the player choose when to forage and rest; prolonged critical hunger can end it early. The HUD shows conditions/time rather than a collection quota.

Restart resets the current session and selects a new food distribution where applicable. Use the Pause menu or available completion/summary action; Android no longer has a separate gameplay Restart button. Return to Nest preserves needs/food/day state and does not itself complete the mission return. Unsafe food placement can use a validated fallback or refuse to start. See [mechanics](docs/survival-mechanics.md) for formulas, timers and limits.

The shared motor handles walking, takeoff, landing, steering, wingbeats and gliding. Platform adapters provide input without duplicating movement rules. The environment is the editable `FlightPrototype` woodland, with terrain, trees, plants, rocks, refuge, feeding locations and a circular flight boundary. Some foliage and decorative background elements are not solid. See the [woodland integration record](specs/005-woodland-terrain/final-integration.md) and [collision policy](specs/005-woodland-terrain/collision-cleanup.md).

The blackbird is my preliminary static Blender model. It still needs visual refinement, a final rig and animations; the earlier primitive placeholder remains available as an inactive fallback.

### Controls

| Platform | Controls and presentation |
| --- | --- |
| Meta Quest 2 | Left joystick for steering and speed; seated lean steering; two-controller wingbeats or right-trigger fallback; glide, first/third-person view and recentering. |
| Android | On-screen steering, wingbeat, recovery and Pause with a non-VR follow camera; restart through menus. |
| Unity Editor | Keyboard and mouse in non-VR mode; XR Device Simulator for Quest development. |

For keyboard debugging, focus the non-VR Game view: **A/D** steer, **W/S** control speed, **Space** takes off or triggers a wingbeat, **R** returns to the refuge and **N** restarts the current session. On Quest, active joystick input takes priority over lean; hold **X** to recenter and calibrate seated lean, and press right-controller **B** to switch viewpoints. See the [flight quickstart](specs/002-flight-system/quickstart.md) and [setup guide](docs/manual-setup.md) for details.

## Architecture and setup

`BirdMotor` and shared flight dynamics are independent of platform inputs. `GameplaySession` coordinates modes and transitions; `FoodDistribution`, `FoodCollectible` and `FoodMission` handle placement, collection and mission state, while UI components present feedback. The bird's visual hierarchy is separate from the physics root. `VRViewpoint` and Quest posture/input components work with the tracked rig. The [current architecture](docs/architecture.md) describes the concrete dependencies and patterns; the earlier [architecture review](specs/006-gameplay-modes/architecture-review.md) remains historical context.

The project uses **Unity 6000.3.25f1**, C# and URP 17.3.0, with Input System 1.20.0, XR Interaction Toolkit 3.3.2, OpenXR 1.17.0 and ProBuilder 6.1.4. Package versions are in [manifest.json](BirdLifeSimulator/Packages/manifest.json) and [packages-lock.json](BirdLifeSimulator/Packages/packages-lock.json).

Install the matching Unity Editor and Android Build Support with SDK, NDK and OpenJDK. Open `BirdLifeSimulator/` and then `Assets/Scenes/FlightPrototype.unity`; `FoundationSmoke.unity` remains the technical reference scene. For a device build, stop Play mode, choose **BirdLife > Select AndroidTouch** or **BirdLife > Select QuestStandalone**, wait for synchronization, run **BirdLife > Validate Active Profile**, and check the matching build profile and enabled scene. See the [manual setup guide](docs/manual-setup.md) and [build handoff](specs/002-flight-system/quickstart.md#user-build-handoff-t011-prepared-no-apk-built-by-codex).

## Testing and known limitations

Week 10: I reported functional Survival/day-cycle Editor play and supplied the two physical Quest Survival demonstrations above. Existing ledgers record compilation, controlled movement/food/lifecycle checks and accelerated completion/restart tests; final UI corrections have static/geometric evidence. **Android recordings and remaining physical Android/Quest acceptance are pending.** Historical Week 9 results below do not validate the latest APKs.

On 29 November 2026, I manually verified both gameplay modes, main menu and mode selection, pause/resume/restart/return, HUD visibility and flight controls on Android and Meta Quest 2. Quest menu text and rays were usable, and no new tracking or recentering issue was encountered. Android touch and menu interactions worked apart from the positioning issue below.

I also verified 5–7 food portions, three-portion mission completion and return to the refuge, randomized restart and progress reset, preservation of distribution during pause, viewpoint switching and recovery, and clean Free Exploration transitions. Earthworms, animation, indicators and food collection were visible and working on both devices; the locations encountered were accessible. This does not establish accessibility of every candidate point.

Known limitations:

- **Confirmed Quest 2 observations:** right-trigger wingbeat fallback works intermittently; physical controller wingbeats work correctly. Lean steering becomes functional only after manual recentering with **X** (pre-existing issue). Root causes have not been established.
- **Preliminary Quest 2 observation:** haptic feedback appears functional; event coverage, intensity and comfort are not yet fully validated.
- **Pending validation:** the Android Pause safe-area correction and latest Quest gameplay Pause-button/main-menu positioning fixes still need final physical confirmation. These observations do not close remaining UI/ray checks or Week 10 device acceptance.
- The preliminary blackbird needs geometry and first-person presentation refinement, rigging and final animations.
- Android multitouch/interruption cases, full profile validation, measured frame timing, sustained thermals and formal VR comfort evaluation remain open.

Separate [technical debt](docs/architecture.md#technical-debt-and-potential-risks): legacy Feature 006 installer, potential scaled/unscaled time discrepancies, and optional Runtime directory organization. These are not additional confirmed device bugs.

Next, I will complete the remaining Android/Quest checks and supply the Week 10 Android demonstrations. Educational feedback/quiz and environmental scenarios remain future work; model refinement is separate. See the [validation report](docs/foundation-validation.md) and Feature [006](specs/006-gameplay-modes/tasks.md) and [007](specs/007-dynamic-food-distribution/tasks.md) task records.

## Credits and documentation

I created the preliminary blackbird and animated earthworm models in Blender. The original graybox and gameplay layout were developed with Codex/Editor assistance. The woodland includes the Skog package, whose local documentation credits Emily Cornell (2025); its acquisition and license record still needs confirmation before redistribution. The ambience uses [Blackbird (isolated) by richwise](https://freesound.org/people/richwise/sounds/811988/), listed as CC0. Unity packages and samples retain their own notices. See [third-party attribution](docs/third-party-assets.md) and [Skog integration notes](specs/005-woodland-terrain/skog-integration.md).

Codex assisted with planning, implementation, debugging and documentation under my direction. My modelling, animation, design decisions and manual tests are distinguished in the [AI Usage Documentation](docs/ai-usage.md) and [selected interaction excerpts](docs/ai-evidence/selected-excerpts.md).

- [Main Modules](https://docs.google.com/document/d/1s0xvUugMEB8GFLSb5C0Golx6jKGv3lgCni7PzFzqHis/edit?tab=t.0) · [State of the Art research](https://docs.google.com/document/d/18zvAq05GNr29XjrC6TAuxqI5UiN1kP1nkBq7VYK1ikQ/edit?tab=t.0#heading=h.bcldxwdefncd)
- [Partial Presentation Specification](specs/004-week9-gameplay/spec.md) · [plan](specs/004-week9-gameplay/plan.md) · [task and evidence ledger](specs/004-week9-gameplay/tasks.md)
- [Technical setup](docs/manual-setup.md) · [validation and outstanding checks](docs/foundation-validation.md)
- Foundation [specification](specs/001-technical-foundation/spec.md), [plan](specs/001-technical-foundation/plan.md) and [tasks](specs/001-technical-foundation/tasks.md); the [dashboard](docs/dashboard.html) is a historical snapshot.
