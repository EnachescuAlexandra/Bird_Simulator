using System;
using System.Linq;
using BirdLife.Flight;
using BirdLife.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BirdLife.Gameplay.Editor
{
    // Explicit, undoable scene integration; never saves a scene or changes build profiles.
    public static class GameplayMenuInstaller
    {
        private const string ScenePath = "Assets/Scenes/FlightPrototype.unity";
        private const string CatalogPath = "Assets/Gameplay/ScenarioCatalog.asset";
        [MenuItem("BirdLife/Feature 006/Install Gameplay Menu")]
        public static void Install()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || scene.path != ScenePath || scene.isDirty)
            { Debug.LogError("Feature 006 installation requires FlightPrototype in stable Edit Mode with no unsaved changes."); return; }
            if (UnityEngine.Object.FindObjectsByType<GameplaySession>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length != 0
                || UnityEngine.Object.FindObjectsByType<GameplayMenu>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length != 0)
            { Debug.LogError("A GameplaySession or GameplayMenu already exists; no changes made."); return; }
            var bird = One<BirdMotor>(); var mission = One<FoodMission>(); var feedback = One<MissionFeedback>();
            var keyboard = One<KeyboardFlightInput>(); var touch = One<TouchFlightInput>(); var quest = One<QuestFlightInput>();
            var foods = UnityEngine.Object.FindObjectsByType<FoodCollectible>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(x => x.gameObject.scene == scene).ToArray();
            if (!bird || !mission || !feedback || !keyboard || !touch || !quest || foods.Length != 3)
            { Debug.LogError("Feature 006: scene references are missing or ambiguous; no changes made."); return; }
            // The session disables FoodCollectible components, not their shared GameObjects.
            // Collection/reset still toggle foodVisual, so validate that narrower boundary.
            var protectedObjects = foods.Select(x => x.transform)
                .Concat(new[] { bird.transform, mission.transform, feedback.transform,
                    keyboard.transform, touch.transform, quest.transform }).ToArray();
            var visuals = foods.Select(item => new SerializedObject(item).FindProperty("foodVisual")?.objectReferenceValue as GameObject).ToArray();
            for (int i = 0; i < foods.Length; i++)
            {
                var visual = visuals[i];
                if (!visual || visual.scene != scene || protectedObjects.Any(t => t.IsChildOf(visual.transform))
                    || visuals.Where((other, index) => index != i && other).Any(other => other.transform.IsChildOf(visual.transform)))
                { Debug.LogError("Feature 006: food visual for " + foods[i].name + " is missing or contains another required object; no changes made.", foods[i]); return; }
            }
            var catalog = AssetDatabase.LoadAssetAtPath<ScenarioCatalog>(CatalogPath);
            if (!catalog)
            {
                catalog = ScriptableObject.CreateInstance<ScenarioCatalog>();
                catalog.modes = new[] {
                    new ScenarioCatalog.ModeOption { label = "Free Exploration", mode = ScenarioCatalog.Mode.FreeExploration, implemented = true },
                    new ScenarioCatalog.ModeOption { label = "Food for Survival", mode = ScenarioCatalog.Mode.FoodForSurvival, implemented = true }
                };
                catalog.habitats = new[] { new ScenarioCatalog.EnvironmentOption { label = "Normal woodland", implemented = true } };
                catalog.weather = new[] { new ScenarioCatalog.EnvironmentOption { label = "Clear", implemented = true } };
                AssetDatabase.CreateAsset(catalog, CatalogPath);
                AssetDatabase.SaveAssets();
            }
            var host = new GameObject("Gameplay Session");
            Undo.RegisterCreatedObjectUndo(host, "Install Feature 006");
            var session = Undo.AddComponent<GameplaySession>(host);
            var menu = Undo.AddComponent<GameplayMenu>(host);
            var sessionFields = new SerializedObject(session);
            Set(sessionFields, "catalog", catalog); Set(sessionFields, "bird", bird); Set(sessionFields, "mission", mission);
            Set(sessionFields, "feedback", feedback); Set(sessionFields, "keyboard", keyboard); Set(sessionFields, "touch", touch); Set(sessionFields, "quest", quest);
            var array = sessionFields.FindProperty("food"); array.arraySize = foods.Length;
            for (int i = 0; i < foods.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = foods[i];
            sessionFields.ApplyModifiedProperties();
            var menuFields = new SerializedObject(menu); Set(menuFields, "session", session); Set(menuFields, "quest", quest); menuFields.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("Feature 006 installed. Inspect the scene, then save it explicitly before testing.");
        }
        private static T One<T>() where T : Component
        {
            var scene = SceneManager.GetActiveScene();
            var found = UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(x => x.gameObject.scene == scene).ToArray();
            return found.Length == 1 ? found[0] : null;
        }
        private static void Set(SerializedObject serialized, string name, UnityEngine.Object value)
        {
            var property = serialized.FindProperty(name);
            if (property == null) throw new InvalidOperationException("Missing serialized field: " + name);
            property.objectReferenceValue = value;
        }
    }
}
