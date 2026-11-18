# Proposed placement data

The full habitat authoring tool now lives in Editor/SkogHabitatBuilder.cs; each unique Integrations/Habitat_seed candidate contains Documentation/PlacementRecipe.json. This folder remains reserved for future shared presets. No in-place regeneration/realignment tool exists.

Planned controls: seed, explicit Terrain and approved prefab palette, category/region, requested count and attempt cap, slope/height range, minimum footprint separation, yaw, bounded uniform scale, ground offset and collision policy. Preview candidate points and exclusion zones without creating GameObjects. Apply only on confirmation into a new named batch with Undo and prefab links. Revalidate after Terrain/palette/mask edits; never auto-snap existing instances or overwrite hand edits.
