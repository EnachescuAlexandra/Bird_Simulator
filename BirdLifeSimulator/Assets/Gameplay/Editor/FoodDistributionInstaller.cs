using System;
using System.Linq;
using BirdLife.Flight;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BirdLife.Gameplay.Editor
{
    // Explicit scene edit; never saves, reloads, changes habitat or overwrites existing work.
    public static class FoodDistributionInstaller
    {
        [MenuItem("BirdLife/Feature 007/Install Feeding Points")]
        public static void Install()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || scene.path != "Assets/Scenes/FlightPrototype.unity")
            { Debug.LogError("Feature 007 requires FlightPrototype in Edit Mode."); return; }
            var missions = UnityEngine.Object.FindObjectsByType<FoodMission>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(x => x.gameObject.scene == scene).ToArray();
            var birds = UnityEngine.Object.FindObjectsByType<BirdMotor>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(x => x.gameObject.scene == scene).ToArray();
            var terrain = UnityEngine.Object.FindObjectsByType<TerrainCollider>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Where(x => x.gameObject.scene == scene).ToArray();
            if (missions.Length != 1 || birds.Length != 1 || terrain.Length != 1 || !birds[0].GetComponent<CharacterController>()
                || UnityEngine.Object.FindObjectsByType<FoodDistribution>(FindObjectsInactive.Include, FindObjectsSortMode.None).Any(x => x.gameObject.scene == scene)
                || scene.GetRootGameObjects().Any(x => x.name == "Feeding Spawn Points"))
            { Debug.LogError("Feature 007 needs one mission, bird and terrain and no existing distribution or spawn root; no changes made."); return; }
            var missionData = new SerializedObject(missions[0]); var foodArray = missionData.FindProperty("portions");
            if (foodArray == null || foodArray.arraySize != 3 || missionData.FindProperty("distribution").objectReferenceValue)
            { Debug.LogError("Feature 007 requires three existing portions and an unassigned distribution; no changes made."); return; }
            var food = new FoodCollectible[3];
            for (int i = 0; i < 3; i++) food[i] = foodArray.GetArrayElementAtIndex(i).objectReferenceValue as FoodCollectible;
            if (food.Any(x => !x) || food.Distinct().Count() != 3) { Debug.LogError("Feature 007 food references invalid; no changes made."); return; }
            var birdData = new SerializedObject(birds[0]);
            var bounds = birdData.FindProperty("flightBounds").boundsValue;
            bool circular = birdData.FindProperty("circularBoundary").boolValue;
            float radius = birdData.FindProperty("boundaryRadius").floatValue;
            var temporary = new GameObject("Feature007 preflight") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var validator = temporary.AddComponent<FoodDistribution>();
                var data = new SerializedObject(validator);
                data.FindProperty("birdCapsule").objectReferenceValue = birds[0].GetComponent<CharacterController>();
                data.FindProperty("ground").objectReferenceValue = terrain[0];
                data.FindProperty("flightBounds").boundsValue = bounds;
                data.FindProperty("circularBoundary").boolValue = circular;
                data.FindProperty("boundaryRadius").floatValue = radius;
                var portions = data.FindProperty("portions"); portions.arraySize = 3;
                for (int i = 0; i < 3; i++) portions.GetArrayElementAtIndex(i).objectReferenceValue = food[i];
                data.ApplyModifiedPropertiesWithoutUndo(); Physics.SyncTransforms();
                var locations = new System.Collections.Generic.List<Vector3>();
                var tb = terrain[0].bounds;
                // Grid probes cover the woodland; candidates are scene-validated before creation.
                for (float z = bounds.min.z + 4f; z <= bounds.max.z - 4f; z += 6f)
                for (float x = bounds.min.x + 4f; x <= bounds.max.x - 4f; x += 6f)
                {
                    var ray = new Ray(new Vector3(x, tb.max.y + 2f, z), Vector3.down);
                    if (!terrain[0].Raycast(ray, out var hit, tb.size.y + 4f)) continue;
                    if (!validator.TryValidate(hit.point, out var position)) continue;
                    if (locations.Any(v => new Vector2(v.x-position.x, v.z-position.z).sqrMagnitude < 16f)) continue;
                    locations.Add(position);
                }
                if (locations.Count < 20) { Debug.LogError("Feature 007 found only " + locations.Count + " safe terrain candidates; no changes made. Inspect terrain and collisions."); return; }
                for (int i = 0; i < 3; i++) if (!validator.TryValidate(food[i].transform.position, out _))
                { Debug.LogError("Feature 007: original food location is not a validated fallback: " + food[i].name); return; }
                Undo.IncrementCurrentGroup(); int group = Undo.GetCurrentGroup();
                Undo.SetCurrentGroupName("Install feeding spawn points");
                var root = new GameObject("Feeding Spawn Points"); Undo.RegisterCreatedObjectUndo(root, "Create feeding spawn points");
                var markers = new FoodSpawnPoint[20];
                for (int i = 0; i < markers.Length; i++)
                {
                    var marker = new GameObject("Feeding Point " + (i + 1).ToString("00"));
                    Undo.RegisterCreatedObjectUndo(marker, "Create feeding point"); marker.transform.SetParent(root.transform, false);
                    marker.transform.position = locations[i * (locations.Count - 1) / 19]; markers[i] = Undo.AddComponent<FoodSpawnPoint>(marker);
                }
                var distribution = Undo.AddComponent<FoodDistribution>(missions[0].gameObject);
                var target = new SerializedObject(distribution);
                target.FindProperty("birdCapsule").objectReferenceValue = birds[0].GetComponent<CharacterController>();
                target.FindProperty("ground").objectReferenceValue = terrain[0]; target.FindProperty("flightBounds").boundsValue = bounds;
                target.FindProperty("circularBoundary").boolValue = circular; target.FindProperty("boundaryRadius").floatValue = radius;
                var p = target.FindProperty("portions"); p.arraySize = 3;
                for (int i = 0; i < 3; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = food[i];
                var a = target.FindProperty("points"); a.arraySize = 20;
                for (int i = 0; i < 20; i++) a.GetArrayElementAtIndex(i).objectReferenceValue = markers[i];
                target.ApplyModifiedProperties();
                missionData.FindProperty("distribution").objectReferenceValue = distribution; missionData.ApplyModifiedProperties();
                Undo.CollapseUndoOperations(group); EditorSceneManager.MarkSceneDirty(scene);
                Debug.Log("Feature 007: 20 candidate feeding points installed. Review each for reachability, then save the scene when ready.");
            }
            finally { UnityEngine.Object.DestroyImmediate(temporary); }
        }
    }
}
