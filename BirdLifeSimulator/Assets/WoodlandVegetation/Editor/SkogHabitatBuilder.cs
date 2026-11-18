using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace BirdLife.Woodland.Editor
{
    // Editor-time authoring only. Each invocation produces a new playable scene and asset set.
    public sealed class SkogHabitatBuilder : EditorWindow
    {
        public const string SourceScene = "Assets/Scenes/FlightPrototype.unity";
        public const string PreviewScene = "Assets/EnvironmentPrototype/Generated/Woodland_19427/WoodlandTerrainPreview.unity";
        private const string Output = "Assets/WoodlandVegetation/Integrations";
        [Serializable]
        public sealed class Settings
        {
            public int seed = 19427;
            public int woodlandTrees = 70;
            public int outerTrees = 90;
            public int shrubs = 80;
            public int ferns = 100;
            public int grass = 160;
            public int rocks = 36;
            public int mushrooms = 32;
            public int flowers = 24;
            public int leafPatches = 32;
        }

        [Serializable]
        private sealed class Record
        {
            public string category, prefab;
            public Vector3 position;
            public float yaw, scale;
            public bool collision;
        }
        [Serializable]
        private sealed class Recipe
        {
            public Settings settings;
            public string sourceScene, terrainSource, terrainSourceHash, scene;
            public List<Record> placements = new List<Record>();
            public List<string> hiddenRenderers = new List<string>();
            public List<string> disabledColliders = new List<string>();
            public List<string> notes = new List<string>();
        }
        private sealed class Species
        {
            public GameObject prefab;
            public Bounds bounds;
            public string name;
        }
        private sealed class Surface
        {
            public TerrainData data;
            public Material material;
            public Vector3 position;
            public Mesh backdrop;
            public Material backdropMaterial;
            public Vector3[] vertices;
            public int[] triangles;

            public float Height(float x, float z)
            {
                Vector3 size = data.size;
                float u = (x - position.x) / size.x, v = (z - position.z) / size.z;
                if (u >= 0f && u <= 1f && v >= 0f && v <= 1f)
                    return position.y + data.GetInterpolatedHeight(u, v);
                // Authoring-only support on the decorative mesh: never add a background collider.
                for (int i = 0; i < triangles.Length; i += 3)
                {
                    Vector3 a = vertices[triangles[i]], b = vertices[triangles[i + 1]], c = vertices[triangles[i + 2]];
                    float denominator = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
                    if (Mathf.Abs(denominator) < 0.00001f) continue;
                    float wa = ((b.z - c.z) * (x - c.x) + (c.x - b.x) * (z - c.z)) / denominator;
                    float wb = ((c.z - a.z) * (x - c.x) + (a.x - c.x) * (z - c.z)) / denominator;
                    if (wa >= -0.0001f && wb >= -0.0001f && wa + wb <= 1.0001f)
                        return wa * a.y + wb * b.y + (1f - wa - wb) * c.y;
                }
                throw new InvalidOperationException("No terrain/background support at candidate point.");
            }

            public float Slope(Vector2 p)
            {
                float dx = (Height(p.x + .2f, p.y) - Height(p.x - .2f, p.y)) / .4f;
                float dz = (Height(p.x, p.y + .2f) - Height(p.x, p.y - .2f)) / .4f;
                return Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz)) * Mathf.Rad2Deg;
            }
        }

        [SerializeField] private Settings settings = new Settings();
        [SerializeField] private string lastScene;
        [MenuItem("BirdLife/Environment/Build Skog Playable Habitat")]
        private static void OpenWindow() => GetWindow<SkogHabitatBuilder>("Skog habitat");

        private void OnGUI()
        {
            EditorGUILayout.HelpBox("Creates a NEW playable copy of FlightPrototype using the current saved preview Terrain. Never overwrites a previous habitat, manual edits, source Terrain or Skog. Existing flight bounds stay unchanged.", MessageType.Info);
            settings.seed = EditorGUILayout.IntField("Seed", settings.seed);
            settings.woodlandTrees = EditorGUILayout.IntSlider("Woodland trees", settings.woodlandTrees, 20, 110);
            settings.outerTrees = EditorGUILayout.IntSlider("Outer/background trees", settings.outerTrees, 40, 130);
            settings.shrubs = EditorGUILayout.IntSlider("Shrubs", settings.shrubs, 20, 120);
            settings.ferns = EditorGUILayout.IntSlider("Ferns", settings.ferns, 20, 140);
            settings.grass = EditorGUILayout.IntSlider("Grass clumps", settings.grass, 20, 220);
            settings.rocks = EditorGUILayout.IntSlider("Rocks", settings.rocks, 8, 50);
            settings.mushrooms = EditorGUILayout.IntSlider("Mushrooms", settings.mushrooms, 8, 48);
            settings.flowers = EditorGUILayout.IntSlider("Flowers", settings.flowers, 0, 40);
            settings.leafPatches = EditorGUILayout.IntSlider("Leaf litter patches", settings.leafPatches, 8, 48);
            if (GUILayout.Button("Build new playable habitat copy"))
            {
                try { lastScene = Build(settings); }
                catch (Exception e) { Debug.LogException(e); }
            }
            if (!string.IsNullOrEmpty(lastScene) && GUILayout.Button("Open last habitat"))
            {
                RequireCleanScene();
                EditorSceneManager.OpenScene(lastScene);
            }
            EditorGUILayout.HelpBox("Each run is a separate candidate. Use Undo while editing the generated scene; never rerun to replace a manually edited candidate. OptionalGroundDetail can be toggled for performance comparison. No APK/build-profile changes.", MessageType.None);
        }

        public static string BuildDefaults() => Build(new Settings());

        public static string Build(Settings config)
        {
            RequireCleanScene();
            Validate(config);
            string original = SceneManager.GetActiveScene().path;
            if (string.IsNullOrEmpty(original)) throw new InvalidOperationException("Open a saved scene first.");
            // The final scene is artist-owned. Never copy it and stack a second generated habitat over it.
            var sourceScene = SceneManager.GetSceneByPath(SourceScene);
            bool openedSource = !sourceScene.IsValid() || !sourceScene.isLoaded;
            if (openedSource) sourceScene = EditorSceneManager.OpenScene(SourceScene, OpenSceneMode.Additive);
            try
            {
                if (sourceScene.GetRootGameObjects().Any(r => r.GetComponentsInChildren<Terrain>(true).Length > 0))
                    throw new InvalidOperationException("The main scene already contains an editable Terrain. Edit its habitat/manual decorations directly; procedural replacement requires an explicit new workflow.");
            }
            finally
            {
                if (openedSource) EditorSceneManager.CloseScene(sourceScene, true);
            }
            var surface = ReadSurface();
            string terrainSource = AssetDatabase.GetAssetPath(surface.data);
            string terrainHash = AssetDatabase.GetAssetDependencyHash(terrainSource).ToString();
            EnsureFolder(Output);
            string folder = AssetDatabase.GenerateUniqueAssetPath(Output + "/Habitat_" + config.seed);
            AssetDatabase.CreateFolder(Output, Path.GetFileName(folder));
            foreach (string child in new[] { "Prefabs", "Materials", "Terrain", "Documentation" }) AssetDatabase.CreateFolder(folder, child);
            string scenePath = folder + "/WoodlandHabitat_Playable.unity";
            if (!AssetDatabase.CopyAsset(SourceScene, scenePath)) throw new IOException("Cannot copy the gameplay scene.");
            var recipe = new Recipe { settings = config, sourceScene = SourceScene, terrainSource = terrainSource, terrainSourceHash = terrainHash, scene = scenePath };
            try
            {
                var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                var transforms = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                Transform Find(string name) => transforms.Single(t => t.name == name);
                Vector2[] food = new[] { "FoodLocation_01", "FoodLocation_02", "FoodLocation_03" }.Select(n => XZ(Find(n).position)).ToArray();
                Vector2 refuge = XZ(Find("StartingRefuge").position), launch = XZ(Find("FutureBirdStart").position);
                var materialCache = new Dictionary<Material, Material>();
                var species = new Dictionary<string, Species>();
                string[] paths = { "Birch/Birch", "Maple/Maple", "Bush/Bush", "Juniper/Juniper", "Fern/Fern", "Grass/GrassClump", "Flower/Flower", "Mushrooms/Mushroom_01", "Mushrooms/Mushroom_02", "Rocks/Rock_01", "Rocks/Rock_02", "Rocks/Rock_03", "Rocks/Rock_04" };
                foreach (string path in paths)
                {
                    string name = Path.GetFileName(path);
                    species[name] = CreateVariant(folder, path, materialCache);
                }
                var habitat = new GameObject("WoodlandHabitat").transform;
                var terrainRoot = Group("Terrain", habitat);
                var treesRoot = Group("Trees", habitat);
                var shrubsRoot = Group("Shrubs", habitat);
                var detailRoot = Group("OptionalGroundDetail", habitat);
                var fernsRoot = Group("Ferns", detailRoot);
                var grassRoot = Group("Grass", detailRoot);
                var mushroomsRoot = Group("Mushrooms", detailRoot);
                var flowersRoot = Group("Flowers", detailRoot);
                var litterRoot = Group("LeafLitter", detailRoot);
                var rocksRoot = Group("Rocks", habitat);
                var fallenRoot = Group("FallenWoodlandDetails", habitat);
                var backgroundRoot = Group("DecorativeBackground_NoCollision", habitat);
                InstallTerrain(folder, surface, terrainRoot, backgroundRoot);
                Species litter = CreateLeafLitter(folder);

                // Keep original hosts, scripts, gameplay references and obstacle colliders as a reversible backup.
                foreach (var t in transforms)
                {
                    bool obsolete = t.name == "GroundAndClearing" || t.name == "VisualGroundSkirt" || t.name == "BackgroundForest" || t.name.StartsWith("BoundaryMarkers_", StringComparison.Ordinal);
                    if (!obsolete) continue;
                    foreach (var renderer in t.GetComponentsInChildren<Renderer>(true)) Hide(renderer, recipe);
                }
                var oldGround = Find("Ground_60x60m").GetComponent<Collider>();
                oldGround.enabled = false;
                recipe.disabledColliders.Add("WoodlandGraybox/GroundAndClearing/Ground_60x60m: original ground only; TerrainCollider replaces it");
                // Existing meaningful tree obstacles remain fully visible and collidable until replacements are validated.
                // New vegetation surrounds them; do not silently change their collision/visual correspondence.

                var random = new System.Random(config.seed);
                var occupiedTrees = new List<Vector3>(); // x,z plus canopy footprint radius.
                var solidObstacles = transforms.SelectMany(t => t.GetComponents<Collider>()).Where(c => c && c.enabled && !c.isTrigger && c.bounds.size.y > .6f).Select(c => c.bounds).ToArray();

                bool Protected(Vector2 p, float footprint, bool obstructive)
                {
                    if (food.Any(f => Vector2.Distance(p, f) < (obstructive ? 3.5f : .85f) + footprint)) return true;
                    if (Vector2.Distance(p, refuge) < (obstructive ? 4f : 2.5f) + footprint || Vector2.Distance(p, launch) < 2f + footprint) return true;
                    float ellipse = Mathf.Pow(p.x / 10f, 2f) + Mathf.Pow((p.y + 2f) / 12f, 2f);
                    if (ellipse < (obstructive ? 1.35f : .65f)) return true;
                    if (obstructive && food.Any(f => SegmentDistance(p, launch, f) < 2.7f + footprint)) return true;
                    if (obstructive && SegmentDistance(p, food[0], food[2]) < 2.5f + footprint) return true;
                    if (obstructive && SegmentDistance(p, food[1], food[2]) < 2.5f + footprint) return true;
                    if (solidObstacles.Any(b => Mathf.Abs(p.x - b.center.x) < b.extents.x + footprint + .3f && Mathf.Abs(p.y - b.center.z) < b.extents.z + footprint + .3f)) return true;
                    return false;
                }

                void Populate(string category, int requested, Species[] palette, Transform root, float minRadius, float maxRadius, float minScale, float maxScale, float maxSlope, bool obstructive, bool decorative)
                {
                    int placed = 0;
                    for (int attempt = 0; attempt < requested * 100 && placed < requested; attempt++)
                    {
                        var item = palette[random.Next(palette.Length)];
                        float yaw = Next(random, 0f, 360f), scale = Next(random, minScale, maxScale);
                        float radius = Mathf.Sqrt(Next(random, minRadius * minRadius, maxRadius * maxRadius));
                        float angle = Next(random, 0f, Mathf.PI * 2f);
                        Vector2 p = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                        float footprint = Mathf.Max(item.bounds.extents.x, item.bounds.extents.z) * scale;
                        // Trees use trunk/canopy-aware spacing and full canopy exclusion from flight corridors.
                        if (Protected(p, obstructive ? footprint * .65f : .12f, obstructive)) continue;
                        if (!decorative && (Mathf.Abs(p.x) > 73f - footprint * .3f || Mathf.Abs(p.y) > 73f - footprint * .3f)) continue;
                        if (surface.Slope(p) > maxSlope) continue;
                        if (category.Contains("Trees") && occupiedTrees.Any(o => Vector2.Distance(p, new Vector2(o.x, o.y)) < (o.z + footprint) * .65f)) continue;
                        // Irregular patches, avoiding uniformly spaced plantation rows.
                        if (category.Contains("Trees") && Mathf.PerlinNoise(p.x * .045f + 13f, p.y * .045f + 27f) < .28f) continue;
                        float y = surface.Height(p.x, p.y) - item.bounds.min.y * scale;
                        bool collision = category == "WoodlandTrees" && radius < 28f;
                        Place(item, root, new Vector3(p.x, y, p.y), yaw, scale, collision, category, recipe);
                        if (category.Contains("Trees")) occupiedTrees.Add(new Vector3(p.x, p.y, footprint));
                        placed++;
                    }
                    recipe.notes.Add(category + ": " + placed + "/" + requested + " placed; finite attempt cap and exclusions enforced");
                }

                var treePalette = new[] { species["Birch"], species["Birch"], species["Maple"] };
                Populate("WoodlandTrees", config.woodlandTrees, treePalette, treesRoot, 15f, 62f, .32f, .62f, 26f, true, false);
                Populate("OuterTrees", config.outerTrees, treePalette, backgroundRoot, 63f, 108f, .55f, .95f, 32f, true, true);
                Populate("Shrubs", config.shrubs, new[] { species["Bush"], species["Juniper"] }, shrubsRoot, 12f, 70f, .7f, 1.25f, 28f, true, false);
                Populate("Ferns", config.ferns, new[] { species["Fern"] }, fernsRoot, 9f, 65f, .65f, 1.2f, 30f, false, false);
                Populate("Grass", config.grass, new[] { species["GrassClump"] }, grassRoot, 7f, 58f, .65f, 1.3f, 25f, false, false);
                Populate("Rocks", config.rocks, new[] { species["Rock_01"], species["Rock_02"], species["Rock_03"], species["Rock_04"] }, rocksRoot, 13f, 70f, .65f, 1.7f, 30f, true, false);
                Populate("Mushrooms", config.mushrooms, new[] { species["Mushroom_01"], species["Mushroom_02"] }, mushroomsRoot, 12f, 48f, .75f, 1.25f, 25f, false, false);
                Populate("Flowers", config.flowers, new[] { species["Flower"] }, flowersRoot, 10f, 42f, .55f, .95f, 24f, false, false);

                // Curated feeding-area edge dressing, outside the interaction/flight corridors.
                foreach (Vector2 f in food)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float a = i * Mathf.PI * .5f + .4f;
                        Vector2 p = f + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 1.7f;
                        if (Protected(p, .1f, false)) continue;
                        var fern = species["Fern"]; float scale = .55f;
                        Place(fern, fernsRoot, new Vector3(p.x, surface.Height(p.x, p.y) - fern.bounds.min.y * scale, p.y), i * 83f, scale, false, "FeedingAreaFerns", recipe);
                    }
                }
                Populate("LeafLitter", config.leafPatches, new[] { litter }, litterRoot, 11f, 52f, .7f, 1.25f, 24f, false, false);
                foreach (Vector2 p in new[] { new Vector2(-37f, 32f), new Vector2(40f, -29f) })
                {
                    var fallen = Place(species["Birch"], fallenRoot, new Vector3(p.x, surface.Height(p.x, p.y) + .15f, p.y), 27f, .24f, false, "FallenBirch", recipe);
                    fallen.transform.rotation = Quaternion.Euler(0f, 27f, 82f);
                    foreach (var group in fallen.GetComponentsInChildren<LODGroup>())
                    {
                        // A standing-camera billboard is inappropriate for a fallen tree.
                        var lods = group.GetLODs(); if (lods.Length > 2) group.SetLODs(lods.Take(2).ToArray());
                    }
                }
                recipe.notes.Add("Flight bounds, all mission/input/XR scripts, original tree obstacles, refuge, sky/light/particles and original FallenLog retained. No boundary expansion.");
                recipe.notes.Add("Native billboard LODs are retained disabled in variants: distant overview inspection showed disappearing silhouettes; low-poly mesh LOD fallback is used instead. Wind disabled pending headset checks; no runtime demo script. OptionalGroundDetail is an artist-controlled A/B toggle.");
                recipe.notes.Add("No dedicated log asset supplied: two fallen instances use the actual Skog Birch mesh; the original FallenLog remains. Leaf litter reuses Skog MapleLeaf opacity texture.");
                File.WriteAllText(folder + "/Documentation/PlacementRecipe.json", JsonUtility.ToJson(recipe, true));
                AssetDatabase.ImportAsset(folder + "/Documentation/PlacementRecipe.json");
                if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Habitat scene save failed.");
                return scenePath;
            }
            finally
            {
                EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
            }
        }

        private static Species CreateVariant(string folder, string relative, Dictionary<Material, Material> materials)
        {
            string sourcePath = "Assets/Skog/Prefabs/" + relative + ".prefab";
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath);
            if (!source) throw new InvalidOperationException("Missing Skog asset: " + sourcePath);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(source);
            try
            {
                if (go.GetComponentsInChildren<MonoBehaviour>(true).Length != 0) throw new InvalidOperationException("Unexpected runtime script in source prefab.");
                foreach (var collider in go.GetComponentsInChildren<Collider>(true)) { collider.enabled = false; PrefabUtility.RecordPrefabInstancePropertyModifications(collider); }
                foreach (var renderer in go.GetComponentsInChildren<Renderer>(true))
                {
                    renderer.sharedMaterials = renderer.sharedMaterials.Select(m => ProjectMaterial(folder, m, materials)).ToArray();
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                }
                foreach (var group in go.GetComponentsInChildren<LODGroup>(true))
                {
                    var lods = group.GetLODs();
                    // Mesh LOD fallback avoids the supplied billboard's disappearing silhouettes at oblique/distant viewpoints.
                    // Retain the source child/reference, but disable its renderer in the project variant only.
                    var billboardLods = lods.Where(l => l.renderers.Any(r => r.sharedMaterials.Any(m => m.shader.name.Contains("Billboard")))).ToArray();
                    foreach (var lod in billboardLods) foreach (var renderer in lod.renderers) { renderer.enabled = false; PrefabUtility.RecordPrefabInstancePropertyModifications(renderer); }
                    lods = lods.Except(billboardLods).ToArray();
                    bool tree = relative.StartsWith("Birch", StringComparison.Ordinal) || relative.StartsWith("Maple", StringComparison.Ordinal);
                    for (int i = 0; i < lods.Length; i++)
                        lods[i].screenRelativeTransitionHeight = tree ? (i == 0 ? .30f : .008f) : Mathf.Max(lods[i].screenRelativeTransitionHeight, i == lods.Length - 1 ? .018f : .12f);
                    if (relative.StartsWith("Grass", StringComparison.Ordinal)) lods[lods.Length - 1].screenRelativeTransitionHeight = .025f;
                    group.SetLODs(lods); group.fadeMode = LODFadeMode.None; PrefabUtility.RecordPrefabInstancePropertyModifications(group);
                }
                string path = folder + "/Prefabs/" + source.name + "_Habitat.prefab";
                var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
                return new Species { name = source.name, prefab = prefab, bounds = BoundsOf(prefab) };
            }
            finally { DestroyImmediate(go); }
        }

        private static Material ProjectMaterial(string folder, Material source, Dictionary<Material, Material> cache)
        {
            if (!source || !source.shader || !source.shader.isSupported) throw new InvalidOperationException("Unsupported Skog material");
            if (cache.TryGetValue(source, out var existing)) return existing;
            var material = new Material(source) { name = source.name + "_Habitat", enableInstancing = true };
            if (material.HasProperty("_Wind")) material.SetFloat("_Wind", 0f);
            if (material.HasProperty("_WindStrength")) material.SetFloat("_WindStrength", 0f);
            if (material.HasProperty("_Translucency")) material.SetFloat("_Translucency", 0f);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", .12f);
            if (material.HasProperty("_SlopeEffect")) material.SetFloat("_SlopeEffect", 0f);
            bool foliage = !source.name.Contains("Rocks") && !source.name.Contains("Mushroom");
            if (foliage)
            {
                if (material.HasProperty("_RColor")) material.SetColor("_RColor", new Color(.43f, .56f, .25f, 1f));
                if (material.HasProperty("_GColor")) material.SetColor("_GColor", source.name.Contains("Birch") ? new Color(.85f, .83f, .75f, 1f) : new Color(.55f, .48f, .36f, 1f));
                if (material.HasProperty("_TopColor")) material.SetColor("_TopColor", new Color(.46f, .54f, .25f, 1f));
                if (material.HasProperty("_BottomColor")) material.SetColor("_BottomColor", new Color(.24f, .34f, .16f, 1f));
            }
            string path = AssetDatabase.GenerateUniqueAssetPath(folder + "/Materials/" + material.name + ".mat");
            AssetDatabase.CreateAsset(material, path); cache.Add(source, material); return material;
        }

        private static Surface ReadSurface()
        {
            var original = SceneManager.GetActiveScene();
            var preview = SceneManager.GetSceneByPath(PreviewScene);
            bool opened = !preview.IsValid() || !preview.isLoaded;
            if (opened) preview = EditorSceneManager.OpenScene(PreviewScene, OpenSceneMode.Additive);
            try
            {
                if (preview.isDirty) throw new InvalidOperationException("Save/review manual preview edits before integration.");
                var terrain = preview.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Terrain>()).Single();
                if (terrain.transform.rotation != Quaternion.identity || terrain.transform.lossyScale != Vector3.one) throw new InvalidOperationException("Unit Terrain rotation/scale required.");
                if (terrain.terrainData.size.x != 150f || terrain.terrainData.size.z != 150f) throw new InvalidOperationException("Expected the approved 150m Terrain.");
                var background = preview.GetRootGameObjects().Single(r => r.name.StartsWith("DecorativeBackground", StringComparison.Ordinal));
                var mesh = background.GetComponent<MeshFilter>().sharedMesh;
                return new Surface { data = terrain.terrainData, material = terrain.materialTemplate, position = terrain.transform.position, backdrop = mesh, backdropMaterial = background.GetComponent<Renderer>().sharedMaterial, vertices = mesh.vertices.Select(v => background.transform.TransformPoint(v)).ToArray(), triangles = mesh.triangles };
            }
            finally { if (opened) EditorSceneManager.CloseScene(preview, true); SceneManager.SetActiveScene(original); }
        }

        private static void InstallTerrain(string folder, Surface surface, Transform parent, Transform background)
        {
            string path = folder + "/Terrain/HabitatTerrain.asset";
            if (!AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(surface.data), path)) throw new IOException("Cannot copy current TerrainData.");
            var data = AssetDatabase.LoadAssetAtPath<TerrainData>(path);
            // Preserve exact sculpted heights and alpha weights. Only clone/swap surface resources.
            var layers = new TerrainLayer[data.terrainLayers.Length];
            for (int i = 0; i < layers.Length; i++)
            {
                layers[i] = Instantiate(data.terrainLayers[i]); layers[i].name = "HabitatSoil_" + i;
                if (i == 0)
                {
                    layers[i].diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Skog/Textures/Grass.png");
                    layers[i].normalMapTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Skog/Textures/Grass_Normal.png");
                    layers[i].normalScale = .3f; layers[i].tileSize = new Vector2(6f, 6f);
                }
                layers[i].smoothnessSource = TerrainLayerSmoothnessSource.Constant; layers[i].smoothness = .04f;
                AssetDatabase.CreateAsset(layers[i], folder + "/Terrain/Soil_" + i + ".terrainlayer");
            }
            data.terrainLayers = layers; EditorUtility.SetDirty(data); AssetDatabase.SaveAssetIfDirty(data);
            var go = Terrain.CreateTerrainGameObject(data); go.name = "EditableWoodlandTerrain_150m"; go.transform.SetParent(parent); go.transform.position = surface.position;
            var terrain = go.GetComponent<Terrain>();
            var material = new Material(surface.material) { name = "HabitatTerrainSurface" }; AssetDatabase.CreateAsset(material, folder + "/Materials/HabitatTerrain.mat");
            terrain.materialTemplate = material; terrain.heightmapPixelError = 8f; terrain.basemapDistance = 80f; terrain.drawTreesAndFoliage = false; terrain.shadowCastingMode = ShadowCastingMode.Off;
            var hills = new GameObject("DistantHills_NoCollider"); hills.transform.SetParent(background);
            hills.AddComponent<MeshFilter>().sharedMesh = surface.backdrop;
            var hillMaterial = new Material(surface.backdropMaterial) { name = "HabitatBackground" };
            if (hillMaterial.HasProperty("_BaseColor")) hillMaterial.SetColor("_BaseColor", new Color(.28f, .34f, .19f));
            AssetDatabase.CreateAsset(hillMaterial, folder + "/Materials/HabitatBackground.mat");
            var renderer = hills.AddComponent<MeshRenderer>(); renderer.sharedMaterial = hillMaterial; renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static Species CreateLeafLitter(string folder)
        {
            // Small reusable leaf patch, using the imported leaf opacity map rather than invented art.
            var mesh = new Mesh { name = "MapleLeafPatch" };
            var vertices = new List<Vector3>(); var uv = new List<Vector2>(); var indices = new List<int>();
            var random = new System.Random(1703);
            for (int i = 0; i < 9; i++)
            {
                var centre = new Vector3(Next(random, -.45f, .45f), .008f + i * .0007f, Next(random, -.45f, .45f));
                var q = Quaternion.Euler(0f, Next(random, 0f, 360f), 0f); float half = Next(random, .06f, .10f); int start = vertices.Count;
                foreach (var corner in new[] { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, 1), new Vector3(1, 0, -1) }) vertices.Add(centre + q * corner * half);
                uv.AddRange(new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right });
                indices.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
            }
            mesh.SetVertices(vertices); mesh.SetUVs(0, uv); mesh.SetTriangles(indices, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, folder + "/Prefabs/MapleLeafPatch.asset");
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "MapleLeafLitter", renderQueue = 2450, enableInstancing = true };
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Skog/Particles/Textures/MapleLeaf.png"));
            material.SetColor("_BaseColor", new Color(.38f, .27f, .12f, 1f)); material.SetFloat("_AlphaClip", 1f); material.SetFloat("_Cutoff", .45f); material.SetFloat("_Smoothness", 0f); material.EnableKeyword("_ALPHATEST_ON"); material.SetOverrideTag("RenderType", "TransparentCutout");
            AssetDatabase.CreateAsset(material, folder + "/Materials/LeafLitter.mat");
            var go = new GameObject("MapleLeafLitter");
            try
            {
                go.AddComponent<MeshFilter>().sharedMesh = mesh; var renderer = go.AddComponent<MeshRenderer>(); renderer.sharedMaterial = material; renderer.shadowCastingMode = ShadowCastingMode.Off;
                var prefab = PrefabUtility.SaveAsPrefabAsset(go, folder + "/Prefabs/MapleLeafLitter.prefab");
                return new Species { name = "LeafLitter", prefab = prefab, bounds = mesh.bounds };
            }
            finally { DestroyImmediate(go); }
        }

        private static GameObject Place(Species species, Transform parent, Vector3 position, float yaw, float scale, bool collision, string category, Recipe recipe)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(species.prefab, parent.gameObject.scene);
            go.name = species.name + "_" + recipe.placements.Count.ToString("0000"); go.transform.SetParent(parent);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f)); go.transform.localScale = species.prefab.transform.localScale * scale;
            if (collision)
                foreach (var capsule in go.GetComponentsInChildren<CapsuleCollider>(true)) { capsule.enabled = true; PrefabUtility.RecordPrefabInstancePropertyModifications(capsule); }
            PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
            recipe.placements.Add(new Record { category = category, prefab = AssetDatabase.GetAssetPath(species.prefab), position = position, yaw = yaw, scale = scale, collision = collision });
            return go;
        }

        private static Bounds BoundsOf(GameObject prefab)
        {
            var group = prefab.GetComponent<LODGroup>();
            var renderers = group && group.GetLODs().Length > 0 ? group.GetLODs()[0].renderers : prefab.GetComponentsInChildren<Renderer>(true);
            var bounds = renderers[0].bounds; foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds); return bounds;
        }
        private static void Hide(Renderer renderer, Recipe recipe) { recipe.hiddenRenderers.Add(Hierarchy(renderer.transform)); renderer.enabled = false; }
        private static string Hierarchy(Transform t) => t.parent ? Hierarchy(t.parent) + "/" + t.name : t.name;
        private static Transform Group(string name, Transform parent) { var go = new GameObject(name); go.transform.SetParent(parent, false); return go.transform; }
        private static Vector2 XZ(Vector3 p) => new Vector2(p.x, p.z);
        private static float Next(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);
        private static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b) { var d = b - a; return Vector2.Distance(p, a + d * Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(.001f, d.sqrMagnitude))); }
        private static void EnsureFolder(string path) { if (AssetDatabase.IsValidFolder(path)) return; string parent = Path.GetDirectoryName(path).Replace('\\', '/'); EnsureFolder(parent); AssetDatabase.CreateFolder(parent, Path.GetFileName(path)); }
        private static void RequireCleanScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || BuildPipeline.isBuildingPlayer) throw new InvalidOperationException("Stable Edit Mode required");
            if (SceneManager.sceneCount != 1 || SceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Start from one saved, clean scene; manual edits will not be overwritten.");
        }
        private static void Validate(Settings p)
        {
            if (p == null || p.woodlandTrees < 20 || p.woodlandTrees > 110 || p.outerTrees < 40 || p.outerTrees > 130 || p.shrubs < 20 || p.shrubs > 120 || p.ferns < 20 || p.ferns > 140 || p.grass < 20 || p.grass > 220 || p.rocks < 8 || p.rocks > 50 || p.mushrooms < 8 || p.mushrooms > 48 || p.flowers < 0 || p.flowers > 40 || p.leafPatches < 8 || p.leafPatches > 48) throw new ArgumentException("Use the bounded authoring window settings");
        }
    }
}
