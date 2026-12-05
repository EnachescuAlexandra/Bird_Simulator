# Selected genuine AI-workflow excerpts

Earlier entries contain selected verbatim slices from user messages in an original Codex session log and the current conversation, not reconstructed prompts. Entries E17-E22 are explicitly labelled editorial prompt summaries of available Week 10 messages; they are not transcript quotations. IDE headers and all unselected surrounding content are omitted. The English wording and Markdown in each selected slice are unchanged; result paragraphs below are editorial summaries, not transcript quotations. Source aliases and message line numbers locate the earlier excerpts; later entries identify their source messages in the current conversation. No raw logs, hidden reasoning, tool payloads, screenshots, account paths or device identifiers are published.

Source S5 is defined in [sources.md](sources.md). Publication uses selected quoted slices and explicitly labelled editorial summaries, not complete messages. These entries show instructions and reports; they do not independently prove APK behavior or human code review.


## E01 — Inspect first and preserve the foundation

Source: S5, JSONL line 12, user message.

> **Do not rebuild, reconfigure or unnecessarily retest the completed foundation.**

**Result / interpretation:** The foundation was retained as a technical reference; later work evolved FlightPrototype instead of replacing the smoke scene. See c48c7a9 and b31efbc.

## E02 — Shared motor, separate inputs

Source: S5, JSONL line 12, user message.

> Use one shared flight motor with platform-specific input adapters.

**Result / interpretation:** FlightCommand/BirdMotor/FlightDynamics form the shared core; separate keyboard, Quest and touch adapters submit commands. See b31efbc and 50cca6b.

## E03 — Require genuine editable geometry

Source: S5, JSONL line 484, user message.

> Create genuine ProBuilder meshes with editable vertices, edges and faces. Do not rename ordinary Unity primitives to make them appear to be ProBuilder objects.

**Result / interpretation:** The scene contains actual ProBuilder meshes. The student subsequently confirmed editability; procedural primitives remain where appropriate. Evidence is in the T018 record.

## E04 — Challenge the camera-mode design

Source: S5, JSONL line 1269, user message.

> **Alternative:** reuse or minimally adapt FoundationMode in the existing FlightPrototype if this achieves the exact same behavior with fewer changes.

**Result / interpretation:** Direct FoundationMode reuse replaced the parallel StaticGrayboxView behavior. No third permanent scene was created. This was a design correction driven by the student, not an unsolicited architecture rewrite.

## E05 — Human Editor validation

Source: S5, JSONL line 2812, user message.

> - Wingbeat triggers one impulse per press, without repeating when held.

**Result / interpretation:** This is a student report of T014 Editor behavior, not an automated device test. Other touch checks are recorded in the same message and validation report.

## E06 — Physical Quest feedback and fallback

Source: S5, JSONL line 3118, user message.

> - Flight works using the left joystick, right trigger and real two-controller wingbeat gestures.

**Result / interpretation:** Recorded as functional physical Quest evidence. The same report says trigger fallback helps when arm movement is tiring; no comfort or performance certification follows.

## E07 — Physical Android feedback

Source: S5, JSONL line 3167, user message.

> Android: the APK launches and basic touch flight controls work.

**Result / interpretation:** Recorded as basic physical Android functionality. Simultaneous multi-touch and interruption edge cases remain follow-up validation, not passes.

## E08 — A limitation becomes future investigation

Source: S5, JSONL line 3167, user message.

> when restarting or re-entering the application on Quest 2, the user's initial viewpoint is sometimes offset relative to the bird, placing the user beside it rather than at the intended first-person or third-person position.

**Result / interpretation:** Recorded under T020. Tracking-origin initialization, recentering and viewpoint offsets are investigation targets, not established causes. Camera behavior was not changed.

## E09 — Seated-first VR viewpoint work

Source: current conversation, T020 diagnosis request, followed by Stage 1/Stage 2 implementation requests.

> Professor feedback: The experience should be playable mostly while seated, without requiring the user to physically turn or walk to follow the bird.

**Result / interpretation:** Codex inspected the existing rig and implemented bird-relative viewpoint placement, first/third-person switching, long-X recenter and optional gradual turn-follow while preserving HMD tracking. The student confirmed simulator behavior and later physically tested the viewpoint on Quest. Occasional incomplete yaw alignment after large turns remains open; comfort/recovery acceptance is not claimed.

## E10 — Shared ground locomotion

Source: current conversation, T019 implementation request.

> Reuse the shared BirdMotor and existing Quest, Android and keyboard input adapters.

**Result / interpretation:** Codex added configurable slow ground movement to the shared dynamics, preserving flight and walking–flight transitions. The student confirmed Editor/XR Device Simulator ground walking; this is not a physical Android/Quest regression pass.

## E11 — One reusable food portion

Source: current conversation, feature 003 implementation request.

> Scope: ONE collectible food portion only, as a small, reusable foundation for future feeding missions.

**Result / interpretation:** Codex reused one feeding placeholder, added automatic ground-only proximity collection and visual feedback, and later moved FoodCollectible into Assets/Gameplay/Runtime with its GUID/references preserved. The student confirmed collection, visual disappearance, feedback, single collection and Return to Nest persistence in XR Device Simulator. Flight-only rejection and physical food acceptance remain pending.

## E12 — Physical observations guide follow-up

Source: current conversation, focused end-of-week review request.

> The latest Quest APK builds and runs successfully.

**Result / interpretation:** The same student report identified occasional yaw misalignment after large turns, possible tree collision gaps and controller visibility near ground level. Codex performed a focused read-only diagnosis and recorded follow-up checks; it did not generate a build or claim that these issues were fixed. This week's requested prototype work is implemented, while physical validation continues.

## E13 — Independent scenario dimensions

Source: current conversation, Feature 006 implementation request.

> Weather must remain independent of habitat state. For example, wind should be available in both normal and drought-affected woodland.

**Result / interpretation:** Scenario data separates gameplay mode, habitat and weather. Future habitat and weather effects were documented rather than implemented.

## E14 — Food availability and mission target

Source: current conversation, Feature 007 final refinements request.

> Randomly spawn between 5 and 7 food portions per mission.
>
> Keep the mission objective at three collected portions.

**Result / interpretation:** Availability and mission target are configured independently. Selector tests and the later reported device checks have different scopes; see [Feature 007 tasks](../../specs/007-dynamic-food-distribution/tasks.md).

## E15 — Preserve the flight architecture

Source: current conversation, custom bird visual integration correction request.

> Never directly override the tracked HMD camera transform.

**Result / interpretation:** The visual work was constrained to the bird presentation. A later read-only comparison found no changes to the existing motor or tracked viewpoint and posture components; the preliminary bird still requires visual refinement.

## E16 — Manual device-test results

Source: current conversation, final Week 9 documentation and validation request.

> - Both gameplay modes work.
> - Main menu and mode selection work.
> - Pause, resume, restart and return-to-menu functionality work.

**Result / interpretation:** These are reported manual test results on Android and Quest 2. The same report identified an Android menu button outside the screen and an occasionally off-center Quest pause menu; detailed performance and comfort validation remain open.


## E17 — Needs-based Survival, balancing and accessibility

Source: current conversation, Week 10 roadmap/Feature 008 implementation, gameplay balancing and food-accessibility requests.

**Prompt summary (editorial, not a quotation):** Following the supervisor's implicit-needs feedback, the student approved Hunger/Energy Survival alongside unrestricted exploration and the original three-food mission. The student supplied balancing targets, requested actual-movement classification and meaningful applied-penalty warnings, and reported inaccessible food points. Later requests specified progressive Energy penalties without changing hunger curves or recovery rates.

**Result / evidence:** AI-assisted SDD, condition/modifier/HUD/respawn work and focused Editor checks are recorded in [Feature 008](../../specs/008-needs-based-survival/tasks.md). Shared candidate validation/relocation and controlled accessibility evidence are in [Feature 007](../../specs/007-dynamic-food-distribution/tasks.md). Targets and gameplay choices are human-directed abstractions, not scientific measurements; existing measurements have their recorded configurations and limits.

## E18 — Modular day, procedural sky and original clouds

Source: current conversation, Feature 009 implementation and original-cloud restoration requests.

**Prompt summary (editorial, not a quotation):** The student requested a configurable 300-second day, distinct visual phases, lightweight stars, statistics and a summary; then reported missing original clouds and asked to reuse their appearance without changing gameplay.

**Result / evidence:** AI assisted with independent clock/profile/environment components, procedural sky/stars, original-panorama-derived cloud mask and summary integration. [Feature 009 validation](../../specs/009-day-cycle-and-session-summary/integration-and-validation.md) separates accelerated clock/end/restoration evidence from visual/device acceptance. The student reported Editor visual functionality; this is not an AI-performed physical test.

## E19 — Critical hunger, session termination and haptics

Source: current conversation, Final Survival Refinements and VR Haptic Feedback request.

**Prompt summary (editorial, not a quotation):** The student specified continuous critical-hunger grace/warning/reset rules, safe early termination through the existing summary, stronger activity-based Energy balancing and short actual-event Quest haptic impulses.

**Result / evidence:** [Feature 008 refinement records](../../specs/008-needs-based-survival/tasks.md) disclose AI implementation, serialized rates and the accelerated critical-end/restart/normal-end smoke. Haptics use a separate event bridge and existing XRI outputs. The student later reported apparently functional physical haptics; complete event coverage, intensity and comfort remain pending. No new test is inferred from this summary.

## E20 — Architecture review and focused UI/restart corrections

Source: current conversation, pre-commit technical/architecture review and Final Focused Corrections Before Commit requests, including the Pause-button clarification.

**Prompt summary (editorial, not a quotation):** The student requested a read-only concrete SOLID/regression/commit review, then authorized removal of Android's redundant direct Restart and centralized remaining restart routes. The student clarified that the original Quest issue concerned the gameplay Pause BUTTON and requested restoration of the previously satisfactory main menu after the overly broad LateUpdate correction.

**Result / evidence:** AI reviewed existing responsibilities and tradeoffs without a broad refactor. [Feature 006 final correction record](../../specs/006-gameplay-modes/tasks.md) and [Feature 008](../../specs/008-needs-based-survival/tasks.md) document button removal, existing-event routing to GameplaySession.Restart, restored full-panel behavior and objective-HUD-style Pause-button reanchoring. [Feature 009](../../specs/009-day-cycle-and-session-summary/integration-and-validation.md) records the superseding summary placement. Earlier placement work was revised, not presented as final headset success. Latest Pause-button/main-menu physical confirmation remains open.

## E21 — Technical documentation and reproducible figures

Source: current conversation, Week 10 Technical Documentation, Architecture and Gameplay Rules request and subsequent documentation-only refinements.

**Prompt summary (editorial, not a quotation):** The student requested concise documentation based on committed configuration, four prioritized figures, concrete patterns rather than generic SOLID explanations, and separation of known bugs, potential risks and optional debt. The student requested removal of commit labels from figures while preserving the Markdown reproducibility reference.

**Result / evidence:** AI drafted [mechanics](../survival-mechanics.md), [architecture](../architecture.md) and [the portable figure generator](../figures/generate.py). Source configuration is commit `4f92810`; graph curves use serialized Hermite tangents, and calculated rates are not experimental or biological evidence. Independent clock consumers and actual event/data directions are distinguished. Documentation checks cover local links, UTF-8, SVG and deterministic regeneration; they are not runtime validation.

## E22 — Human physical observations and Quest recordings

Source: current conversation, final documentation refinements and Week 10 Quest Demonstrations and AI Evidence Update.

**Prompt summary (editorial, not a quotation):** The student reported intermittent right-trigger fallback, working physical wingbeats, pre-existing lean steering requiring initial X recenter, and apparently functional haptics. The student supplied physical Quest recordings labelled [full five-minute Survival](https://youtu.be/oeDSuj1336I) and [critical hunger](https://youtu.be/ajJuo8wYfi0), explicitly retaining remaining control/UI acceptance and Android recordings as pending.

**Result / evidence:** Testing, controller operation, gameplay observations and recordings are human contributions. AI added links and bounded disclosure; it did not view/independently assess the videos or perform new device tests. The supplied recordings demonstrate current Survival, not comprehensive control, ray, performance or comfort acceptance. No root cause is assigned to the trigger/lean observations, and latest Pause-button/main-menu fixes are not marked physically confirmed.
