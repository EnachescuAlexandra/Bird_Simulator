using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace BirdLife.Gameplay.Editor
{
    public static class FoodPresentationInstaller
    {
        private const string ModelPath = "Assets/Gameplay/Food/Models/earthworm_animated.fbx";
        private const string MaterialPath = "Assets/Gameplay/Food/FoodIndicator.mat";

        [MenuItem("BirdLife/Feature 007/Install Earthworm Presentation")]
        public static void Install()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || scene.path != "Assets/Scenes/FlightPrototype.unity")
            { Debug.LogError("Open FlightPrototype in Edit Mode before installing food presentation."); return; }
            var food = UnityEngine.Object.FindObjectsByType<FoodCollectible>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(x => x.gameObject.scene == scene).ToArray();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var clips = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__")).ToArray();
            if (food.Length != 3 || !model || clips.Length != 1 || !model.GetComponentInChildren<SkinnedMeshRenderer>(true))
            { Debug.LogError("Earthworm installation needs three food portions and one animated FBX clip; no changes made."); return; }
            var visuals = food.Select(f => new SerializedObject(f).FindProperty("foodVisual")?.objectReferenceValue as GameObject).ToArray();
            if (visuals.Any(v => !v || v.GetComponent<FoodPresentation>()) || visuals.Distinct().Count() != 3
                || UnityEngine.Object.FindObjectsByType<FoodPresentation>(FindObjectsInactive.Include, FindObjectsSortMode.None).Any(x => x.gameObject.scene == scene))
            { Debug.LogError("Food visual roots are missing or presentation is already installed; no changes made."); return; }
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (!material && (!shader || AssetDatabase.LoadMainAssetAtPath(MaterialPath)))
            { Debug.LogError("URP indicator material is unavailable or its target path is occupied; no changes made."); return; }
            if (!material)
            {
                material = new Material(shader) { name = "FoodIndicator" };
                AssetDatabase.CreateAsset(material, MaterialPath); AssetDatabase.SaveAssets();
            }
            Undo.IncrementCurrentGroup(); var group = Undo.GetCurrentGroup(); Undo.SetCurrentGroupName("Install earthworm food presentation");
            for (int i = 0; i < food.Length; i++)
            {
                var visual = visuals[i];
                foreach (var old in visual.GetComponentsInChildren<Renderer>(true)) { Undo.RecordObject(old, "Hide placeholder"); old.enabled = false; }
                var worm = (GameObject)PrefabUtility.InstantiatePrefab(model, visual.transform);
                Undo.RegisterCreatedObjectUndo(worm, "Add earthworm"); worm.name = "Earthworm Model";
                var scale = visual.transform.lossyScale;
                worm.transform.localPosition = Vector3.zero; worm.transform.localRotation = Quaternion.identity;
                worm.transform.localScale = new Vector3(1f / Mathf.Max(0.00001f, Mathf.Abs(scale.x)), 1f / Mathf.Max(0.00001f, Mathf.Abs(scale.y)), 1f / Mathf.Max(0.00001f, Mathf.Abs(scale.z)));
                var animator = worm.GetComponent<Animator>(); if (!animator) animator = Undo.AddComponent<Animator>(worm);
                var ground = MakeIndicator("Ground Indicator", PrimitiveType.Cylinder, visual.transform, material);
                var marker = MakeIndicator("Floating Food Marker", PrimitiveType.Cube, visual.transform, material);
                marker.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                var presentation = Undo.AddComponent<FoodPresentation>(visual);
                var data = new SerializedObject(presentation);
                data.FindProperty("collectible").objectReferenceValue = food[i];
                data.FindProperty("wormAnimator").objectReferenceValue = animator;
                data.FindProperty("wormAnimation").objectReferenceValue = clips[0];
                var renderers = worm.GetComponentsInChildren<Renderer>(true); var array = data.FindProperty("wormRenderers"); array.arraySize = renderers.Length;
                for (int j = 0; j < renderers.Length; j++) array.GetArrayElementAtIndex(j).objectReferenceValue = renderers[j];
                data.FindProperty("groundIndicator").objectReferenceValue = ground.transform;
                data.FindProperty("groundRenderer").objectReferenceValue = ground.GetComponent<Renderer>();
                data.FindProperty("floatingMarker").objectReferenceValue = marker.transform;
                data.FindProperty("markerRenderer").objectReferenceValue = marker.GetComponent<Renderer>();
                data.ApplyModifiedProperties();
            }
            Undo.CollapseUndoOperations(group); EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("Earthworm presentation installed on three existing food roots. Inspect and save the scene; device validation remains required.");
        }
        private static GameObject MakeIndicator(string name, PrimitiveType shape, Transform parent, Material material)
        {
            var result = GameObject.CreatePrimitive(shape); result.name = name;
            Undo.RegisterCreatedObjectUndo(result, "Create food indicator"); result.transform.SetParent(parent, false);
            var collider = result.GetComponent<Collider>(); if (collider) Undo.DestroyObjectImmediate(collider);
            var r = result.GetComponent<Renderer>(); r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            return result;
        }
    }
}
