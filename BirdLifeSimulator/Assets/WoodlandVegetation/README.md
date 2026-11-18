# Woodland vegetation staging

Current stage: a Skog habitat builder and populated playable candidates now exist under Editor/ and Integrations/. Original FlightPrototype, terrain preview and imported Assets/Skog remain untouched. Open the mesh-LOD candidate at `Integrations/Habitat_19427 1/WoodlandHabitat_Playable.unity`. Full evidence/limitations: specs/005-woodland-terrain/skog-integration.md.

Start with 2 deciduous tree models, 1 shrub and 1 fern/ground-plant clump. Prefer FBX plus textures or a Unity URP package with reusable prefabs and LODs. Preserve vendor package folder structure and metadata; do not relocate an existing imported package just to fit this folder. No new render pipeline/package dependencies are authorized.

- Source: original loose-file vendor model/texture/material/license folders.
- Prefabs/Trees, Prefabs/Shrubs, Prefabs/GroundPlants: project-owned wrappers or prefab variants after validation.
- Materials: project-owned URP material variants; never bulk-convert source/shared materials.
- Placement: future reviewed presets and placement records; no executable generator yet.
- Documentation: provenance/license records; see specs/005-woodland-terrain/vegetation-workflow.md for the complete proposed process.

The implemented builder creates new playable scene copies of FlightPrototype and copies the current saved preview TerrainData; each run creates unique variants/materials and a placement recipe. No placement or regeneration occurs in original FlightPrototype. Prior import-preparation notes below remain guidance for future additional assets.
