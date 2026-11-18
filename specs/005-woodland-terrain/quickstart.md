# Preview and review

1. Open the existing Unity project with 6000.3.25f1 and wait for compilation.
2. Open **BirdLife → Environment → Woodland Terrain Preview**. Default seed 19427 generates a 150m Terrain; sliders expose height amplitude, wavelength, boundary hills and depression depth.
3. Click **Generate new isolated preview**. Output goes into a new `Assets/EnvironmentPrototype/Generated/Woodland_19427` folder (or a unique suffixed folder on later runs). It never overwrites earlier outputs or FlightPrototype. Recipe.json records parameters and source anchor IDs.
4. Click **Open last preview (separate scene)**, or open the generated WoodlandTerrainPreview.unity asset directly. Resolve unsaved scene edits first. Keep the tool window open to see cyan/amber scene-view rings and anchor labels. Use Unity Scene view navigation; Game view uses the overview camera. Play does not provide a bird or movement controls.
5. Inspect the flat mission footprint and refuge marker, then outer slopes, depression and hill background. Rings at 50/60m are proposals only. No boundary behavior is active.
6. Return by opening `Assets/Scenes/FlightPrototype.unity`; build profiles still target that original scene. Do not add the preview to a build profile during this review.

Rollback: close the preview scene/window and remove only the new EnvironmentPrototype folder through Unity if the experiment is rejected. Nothing in the main scene or existing settings needs reverting. Preserve other uncommitted work. Each unique generated folder can also be removed independently.

The generated scene is a terrain/layout study, not a finished polished forest. Current material transition to the decorative mesh and the horizon need human review with Phase 2 vegetation in place; the original scene's forest objects are intentionally not copied into the prototype. Keep the proposed 60m playable radius inside the 75m terrain half-width. Inspect high viewpoints as well as ground level before approving edge concealment.

Pending: main-scene integration, actual expanded gameplay bounds, any soft containment, detailed vegetation/material polish, mission regression and cross-platform device performance/comfort validation. Current main-scene flight boundaries remain 60 × 60 × 12 m.
