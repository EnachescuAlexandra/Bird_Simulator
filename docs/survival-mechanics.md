# Survival mechanics — Week 10 alpha

Baseline: local implementation commit `4f92810`. Values below come from its serialized [FlightPrototype scene](../BirdLifeSimulator/Assets/Scenes/FlightPrototype.unity), [DefaultDayCycle profile](../BirdLifeSimulator/Assets/Gameplay/DayCycle/DefaultDayCycle.asset) and referenced code. These are configurable **gameplay abstractions**, not validated blackbird physiology. Rest restores an activity-capacity variable; it does not create metabolic energy.

## Modes and lifecycle

| Menu choice | Active rules |
| --- | --- |
| Free Exploration | Unlimited duration, original environment, no food collection or condition penalties. |
| Predefined Missions → Foraging Mission | Three distinct portions, then a physical approach to the refuge and grounded arrival within **0.55 m**. Recovery teleport does not complete the return; leave and re-enter if necessary. No needs or day timer. Serialized enum remains `FoodForSurvival = 1`. |
| Survival Experience | Hunger, Energy, continuous food respawn, finite day and summary. No worm quota or mandatory refuge return. Initial Hunger **100%**, Energy **100%**. |

`GameplaySession.StartMode` prepares a safe food distribution/reset before committing the transition. `Restart` re-enters the current mode, resetting conditions, food, pending respawns, critical episode, day and statistics. The Pause menu and Survival summary call it directly; existing Keyboard **N**, Quest left `secondaryButton` and Touch restart events now route to it. Android's redundant direct gameplay Restart button was removed. Foraging's existing VR completion action reaches the same operation through `QuestFlightInput.RequestMissionRestart`.

Pause disables gameplay input/collection, sets `Time.timeScale = 0`, pauses the clock and gates haptics. Resume continues existing state. Recovery/Return to Nest and viewpoint changes preserve needs, food, elapsed time and the critical timer; resting after recovery can subsequently restore energy normally. Returning to the main menu stops Survival, clears its active state, resets the bird/food interaction and restores the original environment. Outside Survival all condition modifiers are **1**.

## Conditions and observed activity

Configured on **Gameplay Session → SurvivalCondition**. Rates use **percentage points per active second**, not a percentage of the remaining value. All condition updates clamp to `[0,100]`.

| Parameter / observed activity | Hunger rate | Energy rate | Classification |
| --- | ---: | ---: | --- |
| Active flight | +0.060 | −0.65 | Airborne with a recent accepted wingbeat. |
| Gliding | +0.060 | −0.10 | Airborne without that recent-wingbeat window, even with no input or no movement. |
| Ground movement | +0.035 | −0.05 | Controller grounded, not flying, actual speed > **0.08 m/s**. |
| Ground rest | +0.035 | +0.80 | Controller grounded, not flying, actual speed ≤ **0.08 m/s**. |
| Ground rest near refuge | +0.035 | +1.40 | Ground rest and 3D bird-to-refuge distance ≤ **2 m**. Replaces ordinary rest recovery. |
| Successful food collection | −28 points | +5 points | One event, independent of elapsed time. |

`SurvivalCondition` compares `BirdMotor.AcceptedWingbeats` to extend a **1 s** activity window; it uses actual motor speed and `CharacterController.isGrounded`, not joystick release. Ground classification takes precedence. The initial takeoff is its own event, not an accepted airborne wingbeat. `SurvivalConditionMath.Advance` implements `next = clamp(value + rate × deltaTime, 0, 100)`. Hunger rate is `0.035 + (airborne ? 0.025 : 0)`.

![Configured energy rates](figures/energy-rates.svg)

Analytic estimates at constant activity, with no feeding, switches or clipping: Energy **100→20** takes **123.1 s** of continuous wingbeat-classified flight, **800 s** gliding or **1,600 s** ground movement. Wingbeat-classified **100→0** takes **153.8 s**. Recovering **20 points** takes **25 s** resting or **14.3 s** at the refuge. These are calculated balances, not measured flight trials; typical play switches categories.

## Flight penalties and warnings

`SurvivalCondition` supplies separate target/applied speed, wingbeat and climbing factors. Inspector curves use Hunger/Energy percentages as X. Hunger curves serialize zero tangents at each key; Energy uses serialized clamped-auto tangents. Both are **unweighted cubic Hermite curves**, not straight interpolation between the listed keys.

| Hunger | Speed factor | Wingbeat factor | Climb factor |
| ---: | ---: | ---: | ---: |
| 0–30 | 1.00 | 1.00 | 1.00 |
| 50 | 0.95 | 0.95 | 0.90 |
| 75 | 0.80 | 0.80 | 0.70 |
| 100 | 0.65 | 0.65 | 0.50 |

![Configured hunger penalties](figures/hunger-penalties.svg)

| Energy | 90–100 | 80 | 60 | 40 | 20 | 10 | 0 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Additional penalty | 0% | 5% | 12% | 20% | 25% | 30% | 35% |

![Configured energy penalty](figures/energy-penalties.svg)

For each factor `i`, the actual target is:

```text
energyFactor = 1 − clamp(energyPenalty(Energy), 0, 0.35)
target[i] = clamp(hungerCurve[i](Hunger) × energyFactor, floor[i], 1)
floor[speed, wingbeat, climb] = [0.50, 0.55, 0.50]
applied[i] = MoveTowards(previous[i], target[i], 0.10 × deltaTime)
```

For example, Hunger **75**, Energy **40** produces targets **[0.64, 0.64, 0.56]**. Hunger **100**, Energy **0** gives **[0.50, 0.55, 0.50]** after floors. A change of 0.35 factor units takes at least **3.5 s** to settle at a fixed target. Feeding restores capability through the same smoothing; it does not instantly set modifiers to one. `StopSurvival` does restore neutral factors immediately on exit/end, with locomotion suspended on completion.

`BirdMotor.SetConditionModifiers` adds a defensive `[0.5,1]` clamp. `FlightDynamics.Step` applies speed to both forward and total-flight caps; wingbeat scales upward/forward impulses once; climb sets an ascent cap. Scene tuning is forward minimum/maximum **1/2.5 m/s**, total cap **3 m/s**, ascent maximum **3 m/s**, impulses **2 m/s upward / 0.5 m/s forward**, takeoff impulse **2.5 m/s**, throttle acceleration **1 m/s²**. For applied factors `S/W/C`, nominal limits are `max(1, 2.5×S)` forward, `3×S` total and `3×C` ascent (m/s); an accepted airborne beat adds `2×W` upward and `0.5×W` forward (m/s), before gravity/caps/contacts. The takeoff impulse itself is not multiplied by wing effectiveness, but subsequent caps still apply. Ground walking remains **0.6 m/s** at full throttle. Excess speed/ascent decays through existing acceleration/gravity envelopes rather than an immediate velocity cut. Floors are intended to retain recovery capability; they are not proof of reachability in every terrain situation.

The compact flight warning requires `Active && min(applied) < 1 − 0.05 − 0.0001`: a meaningful **applied** reduction slightly greater than 5%. It clears as all factors recover above that boundary. Critical hunger feedback takes precedence in the same HUD warning area.

## Food and critical hunger

| Component / location | Committed default |
| --- | --- |
| FoodLocations → `FoodDistribution` | **20** editable candidates, **7** pooled portions, randomly **5–7** initially available; fixed seed disabled. |
| Placement validation | Separation **3 m**; ground tolerance **0.4 m**; maximum slope **30°**; terrain hit, bird-capsule clearance and bounds checks. |
| Flight boundary / food inset | Circular radius **60 m**; food approach inset **11.5 m**, in addition to the bird capsule radius. Motor soft boundary width remains **10 m**. |
| Seven `FoodCollectible` components | Collection within **0.3 m** of bird root, while grounded and not flying. A proximity event, not a ray click. |
| Gameplay Session → `SurvivalFoodRespawn` | Delay **35 s**, failed-placement retry **3 s**, player-forward exclusion distance **4 m**. |
| Gameplay Session → `CriticalHunger` | Enabled; threshold **100%**, tolerance **0.001 points**, recovery **90%**, warning after **60 s**, expiry after **150 s**. |

Initial distribution and respawn reuse `FoodDistribution.TryValidate`. Respawn chooses another eligible unoccupied candidate where possible; it may reuse the consumed location only if alternatives fail. The forward exclusion rejects points within 4 m where the horizontal bird-forward dot product is **>0.3**; this uses bird heading, not HMD gaze, and is not an all-directions exclusion. Unconsumed portions stay in place. If no safe location is available, the consumed portion remains pending and retries. Initial placement may safely reduce availability, fall back to three validated historical anchors, or refuse to start; 5–7 is the normal configuration, not an unconditional guarantee.

The critical episode begins at `Hunger >= 100 − 0.001`. Once started, its clock continues even below maximum until Hunger is **strictly below 90**. Feeding from 100 to 72 therefore resets it on the next active clock step. Separate episodes do not accumulate. Starting at 100 has a full grace period. Warning displays a countdown after 60 s; expiry emits `Expired` at 150 s. Pause freezes it; recovery/view changes preserve it; restart, leaving Survival, disable or turning failure off clears it. These are balancing rules, not biological survival limits.

Candidate relocation, geometric validation and controlled reduced-capability approach evidence are recorded in [Feature 007](../specs/007-dynamic-food-distribution/tasks.md) and [Feature 008](../specs/008-needs-based-survival/tasks.md). These do not replace fresh physical-device accessibility checks.

## Day, results and feedback

**Gameplay Session → SessionClock**: **300 active real seconds**, virtual **06:00→20:00**. `progress = elapsed / duration`, `hour = lerp(6,20,progress)`. It advances using bounded `unscaledDeltaTime` only while running, unpaused and `timeScale > 0`. Conditions/respawn use scaled time; the session lifecycle normally uses timeScale 0/1.

| Profile phase starts | Progress | Elapsed real time | Virtual time, HH:mm floored |
| --- | ---: | ---: | --- |
| Sunrise | 0 | 0 s | 06:00 |
| Morning | 0.08 | 24 s | 07:07 |
| Midday | 0.35 | 105 s | 10:54 |
| Afternoon | 0.52 | 156 s | 13:16 |
| Sunset | 0.78 | 234 s | 16:55 |
| Nightfall | 0.94 | 282 s | 19:09 |
| Normal completion | 1 | 300 s | 20:00 |

The visual Nightfall label starts before completion. `DefaultDayCycle.asset` exposes phase boundaries; sun elevation/azimuth/intensity curves; directional, sky and ambient colour gradients; star visibility; original-woodland cloud mask, opacity **1.5** and rotation **0°**. Sun elevation keys are **7°, 65°, 5°, −8°** at progress **0, .45, .85, 1**; intensity keys **.65, 1.25, 1.15, .5, .03** at **0, .35, .6, .85, 1**. Stars curve keys are **(0,0), (.83,0), (1,1)**. The controller instances its sky material, uses the existing directional light and trilight ambient settings, and restores originals outside Survival. Clouds are a single panoramic mask; stars are procedural shader samples, not individual lights. There is no weather or moving cloud simulation.

Both clock completion and prolonged critical hunger enter `GameplaySession.EndSurvival(reason)`: finish statistics first, freeze clock/needs/respawn/collection/input, gate haptics and suspend `BirdMotor`. Physical HMD tracking stays active. The current environment remains behind the summary, including an early-end sky; it is restored on menu/exit. Neither end requires shelter or triggers a fall/death animation. Summary offers Restart Session and Main Menu.

`SurvivalStatistics` integrates Hunger against active clock steps: `average = Σ(Hunger × dt) / Σdt`. It snapshots duration, final/average Hunger, Energy, food eaten, exclusive wingbeat-flight/gliding/rest/ground-movement times, severe-condition time and proximity to the refuge. Severe means **Hunger ≥75 OR Energy ≤20**, counted once per step. “Flying” in the summary is the wingbeat-classified category, separate from gliding. Ground-movement time is stored but not displayed. Ending near the refuge means the same **2 m** proximity test, not verified grounded shelter occupancy.

`SessionSummary.Feedback` uses ordered deterministic rules: critical end; else average Hunger ≥70; else final Energy <30; else severe time >40% of duration; else balanced-activity message. It is gameplay coaching, not yet sourced educational content or a quiz.

## Haptics and configuration boundary

**Gameplay Session → GameplayHapticFeedback**, existing left/right XRI `HapticImpulsePlayer` outputs:

| Actual event | Amplitude, normalized | Duration |
| --- | ---: | ---: |
| `BirdMotor.WingbeatAccepted` | 0.10 | 0.035 s |
| `BirdMotor.TookOff` | 0.16 | 0.060 s |
| `BirdMotor.Landed` | 0.12 | 0.050 s |
| `FoodCollectible.Collected` | 0.18 | 0.070 s |

Enabled by default; shared cooldown **0.12 s** across events, so close events can be suppressed. Requires active gameplay, positive timeScale and application focus. Missing/inactive outputs do not deliver impulses. Pause/end gates output and requests cancellation of an owned in-progress pulse. Amplitude, duration, enabled flag and cooldown are Inspector-editable. The student reports that haptics appear functional in preliminary Quest 2 physical testing; complete event delivery, intensity and comfort acceptance remain pending.

The tables are the committed **scene values**, not only script initializer defaults. Conditions, respawn, critical hunger, clock, statistics thresholds and haptics live on Gameplay Session; placement lives on FoodLocations; per-portion radius lives on collectibles; motor tuning lives on BirdMotor; visual settings live in the reusable DayCycleProfile asset. Future difficulty profiles are discussed briefly in [architecture](architecture.md).

## Evidence and reproduction

No new gameplay tests were run for this documentation. Existing records distinguish Editor compilation, controlled movement/collection/lifecycle checks, accelerated day/critical-end smoke tests and later static UI checks: [Feature 008 ledger](../specs/008-needs-based-survival/tasks.md), [Feature 009 validation](../specs/009-day-cycle-and-session-summary/integration-and-validation.md), [Feature 006 UI corrections](../specs/006-gameplay-modes/tasks.md). Earlier measurements predate the final fatigue curve/UI changes; they are not measurements of the final device build. The portable [offline condition project](../tests/SurvivalCondition/SurvivalCondition.csproj) checks pure classification/clamping; its illustrative rates are not the current balancing configuration.

Regenerate the four figures with `python docs/figures/generate.py --revision 4f92810` from the repository root (Python 3 and Git only). This Markdown reference identifies the source configuration; commit identifiers are omitted inside figures. Curves are reconstructed from serialized keys/slopes; graphs show configured/theoretical values. Student-reported Quest trigger/lean limitations and preliminary haptic operation are recorded in [known limitations](../README.md#testing-and-known-limitations), without inferred causes. Latest Pause-button/main-menu fixes and remaining Android/Quest validation, haptic comfort, UI/rays, reachability and performance remain pending. The student has supplied [Week 10 physical Quest Survival demonstrations](../README.md#week-10--needs-based-survival-and-a-virtual-day-30-november6-december-2026); Android recordings and remaining physical acceptance are pending.
