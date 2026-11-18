using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace BirdLife.EnvironmentPrototype.Editor
{
    // Authoring only. Never edits the flight scene, motor, profiles or shared materials.
    public sealed class WoodlandTerrainPreview : EditorWindow
    {
        private const string MainScene = "Assets/Scenes/FlightPrototype.unity";
        private const string OutputRoot = "Assets/EnvironmentPrototype/Generated";
        [Serializable]
        public sealed class Parameters
        {
            public int seed = 19427;
            public float size = 150f;
            public float rollingAmplitude = 2.8f;
            public float wavelength = 45f;
            public float boundaryHillHeight = 5f;
            public float depressionDepth = 0.65f;
        }

        [Serializable]
        public sealed class Landmark
        {
            public string name;
            public Vector3 position;
            public Vector3 euler;
            public string sourceId;
        }

        [Serializable]
        public sealed class Recipe
        {
            public Parameters parameters;
            public string sourceScene;
            public string sourceSceneHash;
            public Landmark[] landmarks;
            public string note = "Geometry preview only; no flight, mission or boundary controller. Flat mission footprint +/-30m; proposed advisory radius 50m, playable radius 60m. Background is decorative.";
        }

        [SerializeField] private Parameters parameters = new Parameters();
        [SerializeField] private string lastScene;

        [MenuItem("BirdLife/Environment/Woodland Terrain Preview")]
        private static void ShowWindow() => GetWindow<WoodlandTerrainPreview>("Woodland terrain");

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Isolated woodland terrain prototype", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Creates a new preview scene and assets each time. FlightPrototype and build profiles are never edited. Open the preview separately; it contains no gameplay or XR rig.", MessageType.Info);
            parameters.seed = EditorGUILayout.IntField("Seed", parameters.seed);
            parameters.size = EditorGUILayout.Slider("Terrain size (m)", parameters.size, 140f, 170f);
            parameters.rollingAmplitude = EditorGUILayout.Slider("Rolling amplitude (m)", parameters.rollingAmplitude, 0.5f, 4f);
            parameters.wavelength = EditorGUILayout.Slider("Hill wavelength (m)", parameters.wavelength, 35f, 65f);
            parameters.boundaryHillHeight = EditorGUILayout.Slider("Boundary hills (m)", parameters.boundaryHillHeight, 2f, 7f);
            parameters.depressionDepth = EditorGUILayout.Slider("Depression depth (m)", parameters.depressionDepth, 0f, 1f);
            if (GUILayout.Button("Generate new isolated preview"))
            {
                try { lastScene = Generate(parameters); }
                catch (Exception e) { Debug.LogException(e); }
            }
            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(lastScene)))
                if (GUILayout.Button("Open last preview (separate scene)")) OpenPreview(lastScene);
            EditorGUILayout.HelpBox("Scene view: cyan = advisory band start (50m), amber = proposed playable limit (60m). These are editor guides, not colliders or steering. Vegetation/LOD integration and device validation are pending.", MessageType.None);
        }

        private void OnEnable() => SceneView.duringSceneGui += DrawGuides;
        private void OnDisable() => SceneView.duringSceneGui -= DrawGuides;

        private static void DrawGuides(SceneView view)
        {
            var scene = SceneManager.GetActiveScene();
            if (!scene.path.StartsWith(OutputRoot + "/", StringComparison.Ordinal)) return;
            var terrain = FindTerrain(scene);
            if (!terrain) return;
            foreach (float radius in new[] { 50f, 60f })
            {
                Handles.color = radius == 50f ? Color.cyan : new Color(1f, 0.65f, 0.15f);
                var points = new Vector3[129];
                for (int i = 0; i < points.Length; i++)
                {
                    float a = i * Mathf.PI * 2f / (points.Length - 1);
                    Vector3 p = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
                    p.y = terrain.SampleHeight(p) + terrain.transform.position.y + 0.15f;
                    points[i] = p;
                }
                Handles.DrawAAPolyLine(2f, points);
            }
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "MissionLayoutReference")
                    foreach (Transform child in root.transform)
                        Handles.Label(child.position + Vector3.up * 1.2f, child.name);
        }

        public static void OpenPreview(string path)
        {
            RequireEditMode();
            for (int i = 0; i < SceneManager.sceneCount; i++)
                if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Resolve unsaved scene changes before opening the preview.");
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var terrain = FindTerrain(SceneManager.GetActiveScene());
            if (terrain) { Selection.activeGameObject = terrain.gameObject; SceneView.lastActiveSceneView?.Frame(new Bounds(Vector3.zero, new Vector3(160f, 30f, 160f)), false); }
        }

        public static string GenerateDefaults() => Generate(new Parameters());

        public static string Generate(Parameters p)
        {
            RequireEditMode();
            Validate(p);
            var original = SceneManager.GetActiveScene();
            // Reading from a loaded main scene avoids opening it twice or changing its serialization.
            var source = SceneManager.GetSceneByPath(MainScene);
            bool openedSource = !source.IsValid() || !source.isLoaded;
            if (openedSource) source = EditorSceneManager.OpenScene(MainScene, OpenSceneMode.Additive);
            Scene preview = default;
            try
            {
                if (source.isDirty) throw new InvalidOperationException("Source mission scene has unsaved changes; inspect the saved layout first.");
                var landmarks = ReadLandmarks(source);
                var terrainShader = Shader.Find("Universal Render Pipeline/Terrain/Lit");
                var litShader = Shader.Find("Universal Render Pipeline/Lit");
                if (!terrainShader || !litShader) throw new InvalidOperationException("Installed URP shaders unavailable.");
                EnsureFolder(OutputRoot);
                string folder = AssetDatabase.GenerateUniqueAssetPath(OutputRoot + "/Woodland_" + p.seed);
                AssetDatabase.CreateFolder(OutputRoot, Path.GetFileName(folder));
                preview = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                SceneManager.SetActiveScene(preview);

                var data = new TerrainData { name = "Woodland150_Heightfield", heightmapResolution = 257, alphamapResolution = 128, baseMapResolution = 256, size = new Vector3(p.size, 16f, p.size) };
                data.SetHeights(0, 0, Heights(p));
                var grass = Layer(folder, "Meadow", new Color(0.29f, 0.36f, 0.18f), new Color(0.40f, 0.43f, 0.24f), p.seed);
                var soil = Layer(folder, "WoodlandFloor", new Color(0.24f, 0.20f, 0.12f), new Color(0.36f, 0.31f, 0.19f), p.seed + 1);
                data.terrainLayers = new[] { grass, soil };
                var paint = new float[128, 128, 2];
                for (int z = 0; z < 128; z++) for (int x = 0; x < 128; x++)
                {
                    float wx = (x / 127f - 0.5f) * p.size, wz = (z / 127f - 0.5f) * p.size;
                    float forest = Mathf.SmoothStep(0.1f, 0.9f, Mathf.InverseLerp(20f, 65f, new Vector2(wx, wz).magnitude));
                    float patch = Mathf.PerlinNoise(wx * 0.06f + 35f, wz * 0.06f + 62f);
                    float dirt = Mathf.Clamp01(forest * 0.7f + (patch - 0.5f) * 0.4f);
                    paint[z, x, 0] = 1f - dirt; paint[z, x, 1] = dirt;
                }
                data.SetAlphamaps(0, 0, paint);
                AssetDatabase.CreateAsset(data, folder + "/WoodlandTerrain.asset");
                var ground = Terrain.CreateTerrainGameObject(data);
                ground.name = "WoodlandTerrain_150m";
                ground.transform.position = new Vector3(-p.size * 0.5f, -2f, -p.size * 0.5f);
                var terrain = ground.GetComponent<Terrain>();
                terrain.materialTemplate = Material(folder, "TerrainSurface", terrainShader, Color.white);
                terrain.heightmapPixelError = 8f; terrain.basemapDistance = 70f;
                terrain.drawTreesAndFoliage = false; terrain.allowAutoConnect = false;
                terrain.shadowCastingMode = ShadowCastingMode.Off;

                var backdropMaterial = Material(folder, "DistantHills", litShader, new Color(0.30f, 0.32f, 0.18f));
                Backdrop(folder, p, backdropMaterial, data);
                var marker = Material(folder, "LayoutMarkers", litShader, new Color(0.73f, 0.54f, 0.19f));
                var wood = Material(folder, "RefugePreview", litShader, new Color(0.32f, 0.24f, 0.14f));
                var references = new GameObject("MissionLayoutReference");
                foreach (var landmark in landmarks)
                {
                    var anchor = new GameObject(landmark.name); anchor.transform.SetParent(references.transform);
                    anchor.transform.SetPositionAndRotation(landmark.position, Quaternion.Euler(landmark.euler));
                    if (landmark.name.StartsWith("FoodLocation", StringComparison.Ordinal))
                        Shape("Food area reference (not collectible)", anchor.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.015f, 0f), new Vector3(2f, 0.015f, 2f), marker, false);
                    if (landmark.name == "StartingRefuge")
                    {
                        Shape("Refuge platform reference", anchor.transform, PrimitiveType.Cube, new Vector3(0f, 0.2f, 0f), new Vector3(4f, 0.4f, 3f), wood, true);
                        Shape("Nest reference", anchor.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.43f, 0f), new Vector3(0.3f, 0.03f, 0.3f), marker, false);
                    }
                }
                new GameObject("AdvisoryBand_50m_EditorGuideOnly");
                new GameObject("PlayableLimit_60m_ProposalOnly");
                var light = new GameObject("Preview Sun").AddComponent<Light>();
                light.type = LightType.Directional; light.intensity = 1.1f; light.color = new Color(1f, 0.94f, 0.83f); light.shadows = LightShadows.None;
                light.transform.rotation = Quaternion.Euler(35f, -30f, 0f);
                RenderSettings.sun = light; RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.48f, 0.53f, 0.57f);
                RenderSettings.skybox = null;
                RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
                RenderSettings.fogStartDistance = 105f; RenderSettings.fogEndDistance = 190f;
                RenderSettings.fogColor = new Color(0.57f, 0.67f, 0.70f);
                var camera = new GameObject("Preview Camera (no XR or flight)").AddComponent<Camera>();
                camera.transform.position = new Vector3(58f, 45f, -65f);
                camera.transform.LookAt(new Vector3(0f, 1f, 0f)); camera.farClipPlane = 230f;
                camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = RenderSettings.fogColor;
                var recipe = new Recipe { parameters = p, sourceScene = MainScene, sourceSceneHash = AssetDatabase.GetAssetDependencyHash(MainScene).ToString(), landmarks = landmarks };
                File.WriteAllText(folder + "/Recipe.json", JsonUtility.ToJson(recipe, true));
                AssetDatabase.ImportAsset(folder + "/Recipe.json");
                string scenePath = folder + "/WoodlandTerrainPreview.unity";
                if (!EditorSceneManager.SaveScene(preview, scenePath)) throw new IOException("Preview scene save failed.");
                return scenePath;
            }
            finally
            {
                if (preview.IsValid() && preview.isLoaded) EditorSceneManager.CloseScene(preview, true);
                if (openedSource && source.IsValid() && source.isLoaded) EditorSceneManager.CloseScene(source, true);
                if (original.IsValid() && original.isLoaded) SceneManager.SetActiveScene(original);
            }
        }

        public static float Height(Parameters p, float x, float z)
        {
            // Preserve the entire original 60m square, including collider-bearing landmarks.
            float squareDistance = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z));
            float blend = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(31f, 45f, squareDistance));
            float sx = 100f + (p.seed & 1023) * 0.41f, sz = 100f + ((p.seed >> 10) & 1023) * 0.37f;
            float rolling = (Mathf.PerlinNoise(x / p.wavelength + sx, z / p.wavelength + sz) - 0.35f) * p.rollingAmplitude;
            float broad = Mathf.Sin(x * 0.045f + sx) * Mathf.Cos(z * 0.036f + sz) * p.rollingAmplitude * 0.3f;
            float radius = new Vector2(x, z).magnitude;
            float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(46f, 75f, radius));
            float ridge = edge * p.boundaryHillHeight * (0.60f + 0.40f * Mathf.PerlinNoise(x * 0.025f + sx, z * 0.025f + sz));
            float dx = x + 41f, dz = z - 13f;
            float depression = p.depressionDepth * Mathf.Exp(-(dx * dx + dz * dz) / 110f);
            return Mathf.Clamp((rolling + broad + ridge - depression) * blend, -1.5f, 12f);
        }

        public static float[,] Heights(Parameters p)
        {
            Validate(p);
            var h = new float[257, 257];
            for (int z = 0; z < 257; z++) for (int x = 0; x < 257; x++)
                h[z, x] = (Height(p, (x / 256f - 0.5f) * p.size, (z / 256f - 0.5f) * p.size) + 2f) / 16f;
            return h;
        }

        private static void Backdrop(string folder, Parameters p, UnityEngine.Material material, TerrainData data)
        {
            const int side = 256, count = side * 4;
            float half = p.size * 0.5f;
            var rings = new[] { half, half + 20f, half + 45f, half + 85f };
            var vertices = new Vector3[count * rings.Length]; var uv = new Vector2[vertices.Length];
            var triangles = new List<int>();
            for (int r = 0; r < rings.Length; r++) for (int i = 0; i < count; i++)
            {
                float t = (i % side) / (float)side;
                Vector2 edge = i / side == 0 ? new Vector2(-1f + 2f * t, -1f) : i / side == 1 ? new Vector2(1f, -1f + 2f * t) : i / side == 2 ? new Vector2(1f - 2f * t, 1f) : new Vector2(-1f, 1f - 2f * t);
                float x = edge.x * rings[r], z = edge.y * rings[r];
                // Match the encoded Terrain height exactly, not the pre-quantized noise.
                float baseHeight = data.GetInterpolatedHeight((edge.x + 1f) * 0.5f, (edge.y + 1f) * 0.5f) - 2f;
                float y = r == 0 ? baseHeight : baseHeight + (r == 3 ? -14f : r == 1 ? 4f : 8f) + Mathf.PerlinNoise(x * 0.025f + p.seed % 97, z * 0.025f + 31f) * (r == 0 ? 0f : 4f);
                vertices[r * count + i] = new Vector3(x, y, z); uv[r * count + i] = new Vector2(x, z) * 0.02f;
                if (r == rings.Length - 1) continue;
                int a = r * count + i, b = r * count + (i + 1) % count, c = a + count, d = b + count;
                triangles.Add(a); triangles.Add(b); triangles.Add(c); triangles.Add(b); triangles.Add(d); triangles.Add(c);
            }
            var mesh = new Mesh { name = "DecorativeHills_NoCollision" };
            mesh.vertices = vertices; mesh.uv = uv; mesh.SetTriangles(triangles, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, folder + "/DecorativeHills.asset");
            var go = new GameObject("DecorativeBackground_NoGameplay_NoCollider");
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>(); renderer.sharedMaterial = material; renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static TerrainLayer Layer(string folder, string name, Color a, Color b, int seed)
        {
            var texture = new Texture2D(128, 128, TextureFormat.RGB24, false) { name = name, wrapMode = TextureWrapMode.Repeat };
            var colors = new Color[128 * 128]; var random = new System.Random(seed);
            for (int z = 0; z < 128; z++) for (int x = 0; x < 128; x++)
            {
                // Periodic waves plus small grain avoid a strong seam without imported textures.
                float wave = Mathf.Sin(x * Mathf.PI * 2f / 128f) * Mathf.Cos(z * Mathf.PI * 4f / 128f);
                colors[z * 128 + x] = Color.Lerp(a, b, Mathf.Clamp01(0.5f + wave * 0.05f + ((float)random.NextDouble() - 0.5f) * 0.28f));
            }
            texture.SetPixels(colors); texture.Apply();
            string path = folder + "/" + name + ".png"; File.WriteAllBytes(path, texture.EncodeToPNG()); DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.mipmapEnabled = true; importer.wrapMode = TextureWrapMode.Repeat; importer.maxTextureSize = 128; importer.textureCompression = TextureImporterCompression.Compressed; importer.SaveAndReimport();
            var layer = new TerrainLayer { name = name, diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(path), tileSize = new Vector2(7f, 7f), metallic = 0f, smoothness = 0.05f, smoothnessSource = TerrainLayerSmoothnessSource.Constant };
            AssetDatabase.CreateAsset(layer, folder + "/" + name + ".terrainlayer"); return layer;
        }

        private static UnityEngine.Material Material(string folder, string name, Shader shader, Color color)
        {
            var material = new UnityEngine.Material(shader) { name = name };
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.05f);
            AssetDatabase.CreateAsset(material, folder + "/" + name + ".mat"); return material;
        }

        private static void Shape(string name, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, UnityEngine.Material material, bool collision)
        {
            var go = GameObject.CreatePrimitive(type); go.name = name; go.transform.SetParent(parent, false);
            go.transform.localPosition = position; go.transform.localScale = scale; go.GetComponent<Renderer>().sharedMaterial = material;
            if (!collision) DestroyImmediate(go.GetComponent<Collider>());
        }

        private static Landmark[] ReadLandmarks(Scene scene)
        {
            var names = new HashSet<string> { "FoodLocation_01", "FoodLocation_02", "FoodLocation_03", "StartingRefuge", "FutureBirdStart", "LargeTreeLandmark", "StandingStoneLandmark" };
            var result = new List<Landmark>();
            var found = new HashSet<string>();
            foreach (var root in scene.GetRootGameObjects()) foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (names.Contains(t.name))
            {
                if (!found.Add(t.name)) throw new InvalidOperationException("Duplicate source landmark: " + t.name);
                result.Add(new Landmark { name = t.name, position = t.position, euler = t.eulerAngles, sourceId = GlobalObjectId.GetGlobalObjectIdSlow(t).ToString() });
            }
            if (found.Count != names.Count) throw new InvalidOperationException("Expected unique mission/landmark anchors not found.");
            return result.ToArray();
        }

        private static Terrain FindTerrain(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects()) { var t = root.GetComponent<Terrain>(); if (t) return t; }
            return null;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
        }

        private static void RequireEditMode()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || BuildPipeline.isBuildingPlayer)
                throw new InvalidOperationException("Stable Edit Mode required.");
        }

        private static void Validate(Parameters p)
        {
            if (p == null || !Finite(p.size) || p.size < 140f || p.size > 170f || !Finite(p.rollingAmplitude) || p.rollingAmplitude < 0.5f || p.rollingAmplitude > 4f || !Finite(p.wavelength) || p.wavelength < 35f || p.wavelength > 65f || !Finite(p.boundaryHillHeight) || p.boundaryHillHeight < 2f || p.boundaryHillHeight > 7f || !Finite(p.depressionDepth) || p.depressionDepth < 0f || p.depressionDepth > 1f)
                throw new ArgumentException("Use the preview window's bounded terrain parameters.");
        }

        private static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
