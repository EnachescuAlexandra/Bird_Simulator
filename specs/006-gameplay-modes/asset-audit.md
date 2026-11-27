# Environment asset audit ? 2026-11-27

Paths are relative to `BirdLifeSimulator/`. These are candidates, not evidence of tested Quest performance, license clearance, or ecological suitability. Audit is based on filenames, asset types and available project records; embedded meshes and sounds in binary assets have not been exhaustively inspected. The Skog license/acquisition record still needs confirmation.

## Reusable candidates

### Leaf particles and materials
- `Assets/Skog/Particles/Textures/BirchLeaf.png`
- `Assets/Skog/Particles/Textures/MapleLeaf.png`
- `Assets/Skog/Particles/Textures/RoundLeaf.png`
- `Assets/Skog/Particles/Materials/BirchLeaf_Mat.mat`
- `Assets/Skog/Particles/Materials/MapleLeaf_Mat.mat`
- `Assets/Skog/Particles/Materials/RoundLeaf_Mat.mat`
- `Assets/Skog/Particles/FallingLeaves.prefab`
- `Assets/Skog/Particles/Fireflies.prefab`
- `Assets/Flight/Materials/Atmosphere/WoodlandAmbientParticles.mat` (material; not evidence of a reusable particle prefab).

### Woodland floor
- `Assets/EnvironmentPrototype/Generated/Woodland_19427/WoodlandFloor.png`
- `Assets/EnvironmentPrototype/Generated/Woodland_19427/WoodlandFloor.terrainlayer`
- `Assets/EnvironmentPrototype/Generated/Woodland_19427/Meadow.png`
- `Assets/EnvironmentPrototype/Generated/Woodland_19427/Meadow.terrainlayer`
- `Assets/WoodlandVegetation/Integrations/Habitat_19427/Terrain/Soil_0.terrainlayer`
- `Assets/WoodlandVegetation/Integrations/Habitat_19427/Terrain/Soil_1.terrainlayer`
- `Assets/WoodlandVegetation/Integrations/Habitat_19427/Materials/LeafLitter.mat`
- `Assets/WoodlandVegetation/Integrations/Habitat_19427/Prefabs/MapleLeafLitter.prefab`
- `Assets/WoodlandVegetation/Integrations/Habitat_19427/Prefabs/MapleLeafPatch.asset`
- Corresponding assets exist under `Assets/EnvironmentPrototype/Generated/Woodland_19427 1/` and `Assets/WoodlandVegetation/Integrations/Habitat_19427 1/`; inspect scene references before choosing between copies.

### Grass and vegetation variants
- `Assets/Skog/Prefabs/Grass/GrassClump.prefab`
- `Assets/Skog/Prefabs/Grass/Materials/Grass.mat`
- `Assets/Skog/Prefabs/Grass/Textures/Grass_Card.png`
- `Assets/Skog/Textures/Grass.png`
- `Assets/Skog/Textures/Grass_Normal.png`
- `Assets/Skog/Shaders/SkogGrassShader.shadergraph`
- `Assets/WoodlandVegetation/Integrations/Habitat_19427/Materials/Grass_Habitat.mat`
- `Assets/WoodlandVegetation/Integrations/Habitat_19427/Prefabs/GrassClump_Habitat.prefab`
- `Assets/Skog/Scenes/TintingDemo_Assets/Materials/Fern_Variant.mat`
- `Assets/Skog/Scenes/TintingDemo_Assets/Materials/Maple_Variant.mat`
- `Assets/Skog/Scenes/TintingDemo_Assets/Materials/Juniper_Variant.mat`
- `Assets/Skog/Shaders/SubGraphs/Wind.shadersubgraph` and `Assets/Skog/Shaders/Textures/WindTexture.png` are vegetation shader resources, not bird wind physics. None of the named grass assets is confirmed to depict drought; tinting would need visual and ecological review.

### Water, dead wood, wetland vegetation and audio
No dedicated water material or shader, dead tree/stump/fallen branch prefab, reed/pond plant prefab, or environmental audio clip was identified in the asset filename/type audit. `Assets/Skog/Prefabs/Bush/Materials/BushBranch_Color.mat` is a bush material, not a confirmed fallen branch asset. The sole audio file located is `Assets/Samples/XR Interaction Toolkit/3.3.2/Starter Assets/DemoSceneAssets/Audio/Button Pop.wav`, a UI sample rather than environmental ambience. Name-based absence is not proof that no embedded material or mesh could be repurposed.

## Prioritized manual acquisition candidates

1. For the planned pond: lightweight URP-compatible water material/shader and low-poly reeds or pond plants, with clear license and Quest compatibility.
2. For drought and habitat loss: ecologically suitable dead trees, stumps, fallen branches, dry grass and drought ground textures or verified variants of existing assets.
3. For ambience: licensed woodland birds, wind, rain and pond recordings suitable for looping, with attribution and platform performance reviewed.
4. For future weather: suitable rain, dust and pollen particle textures/prefabs if existing textures and Unity built-ins cannot meet the design efficiently.

Do not import assets until their license, source, visual fit and runtime cost are reviewed. This audit does not add or download resources.
