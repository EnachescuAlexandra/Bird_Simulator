using BirdLife.Flight;
using UnityEngine;

namespace BirdLife.Gameplay
{
    // Owns session transitions, not mission rules or platform movement.
    [DefaultExecutionOrder(-300)]
    public sealed class GameplaySession : MonoBehaviour
    {
        [SerializeField] private ScenarioCatalog catalog;
        [SerializeField] private BirdMotor bird;
        [SerializeField] private FoodMission mission;
        [SerializeField] private MissionFeedback feedback;
        [SerializeField] private FoodCollectible[] food;
        [SerializeField] private KeyboardFlightInput keyboard;
        [SerializeField] private TouchFlightInput touch;
        [SerializeField] private QuestFlightInput quest;
        private bool keyboardWasEnabled, touchWasEnabled, questWasEnabled;
        private bool running, paused;
        private ScenarioCatalog.Mode current;
        public ScenarioCatalog Catalog => catalog;
        public bool Running => running;
        public bool Paused => paused;
        public ScenarioCatalog.Mode CurrentMode => current;
        public event System.Action Changed;

        private void Start()
        {
            if (!catalog || !bird || !mission || !feedback || food == null || food.Length == 0 || !keyboard || !touch || !quest)
            { Debug.LogError("GameplaySession requires the catalog and existing scene components.", this); enabled = false; return; }
            keyboardWasEnabled = keyboard.enabled; touchWasEnabled = touch.enabled; questWasEnabled = quest.enabled;
            SetInputs(false);
            SetMissionVisible(false);
            SetFoodActive(false);
            mission.enabled = false;
            Changed?.Invoke();
        }

        private void Update()
        {
            // FoundationMode can reactivate the non-VR canvas after a platform switch.
            // Enforce menu suppression even if the touch adapter was disabled initially.
            if (touch && (!running || paused)) touch.SetGameplayInputAllowed(false);
        }

        public void StartMode(ScenarioCatalog.Mode mode)
        {
            if (!isActiveAndEnabled || catalog == null || catalog.modes == null) return;
            bool available = false;
            foreach (var option in catalog.modes) if (option != null && option.implemented && option.mode == mode) available = true;
            if (!available) return;
            Time.timeScale = 1f;
            SetInputs(false);
            feedback.SetMenuObscured(false);
            // Existing reset requires an enabled mission and motor. It resets every portion.
            mission.enabled = true;
            if (!mission.TryRestartMission(mode == ScenarioCatalog.Mode.FoodForSurvival))
            {
                // Preserve the prior session when placement or refuge reset cannot complete.
                mission.enabled = running && current == ScenarioCatalog.Mode.FoodForSurvival;
                feedback.SetMenuObscured(paused);
                if (!running) SetMissionVisible(false);
                Time.timeScale = paused ? 0f : 1f;
                SetInputs(running && !paused);
                return;
            }
            current = mode;
            bool foodMode = mode == ScenarioCatalog.Mode.FoodForSurvival;
            SetFoodActive(foodMode);
            SetMissionVisible(foodMode);
            mission.enabled = foodMode;
            running = true; paused = false;
            SetInputs(true);
            Changed?.Invoke();
        }

        public void Pause()
        {
            if (!running || paused) return;
            SetInputs(false);
            foreach (var item in food) if (item) item.enabled = false;
            feedback.SetMenuObscured(true);
            paused = true; Time.timeScale = 0f; Changed?.Invoke();
        }
        public void Resume()
        {
            if (!running || !paused) return;
            Time.timeScale = 1f; paused = false;
            feedback.SetMenuObscured(false);
            foreach (var item in food) if (item) item.enabled = current == ScenarioCatalog.Mode.FoodForSurvival;
            SetInputs(true); Changed?.Invoke();
        }
        public void Restart() { if (running) StartMode(current); }
        public void ReturnToMenu()
        {
            if (!isActiveAndEnabled) return;
            Time.timeScale = 1f; SetInputs(false);
            mission.enabled = true; mission.TryRestartMission(false);
            SetFoodActive(false); SetMissionVisible(false); mission.enabled = false;
            feedback.SetMenuObscured(false);
            running = paused = false; Changed?.Invoke();
        }
        private void SetInputs(bool active)
        {
            bird.ClearInput();
            keyboard.enabled = active && keyboardWasEnabled;
            touch.enabled = touchWasEnabled;
            touch.SetGameplayInputAllowed(active && touchWasEnabled);
            quest.enabled = active && questWasEnabled;
        }
        private void SetFoodActive(bool active)
        {
            // Food locations may also contain mission UI; gate only their interaction component.
            foreach (var item in food) if (item) item.enabled = active;
        }
        private void SetMissionVisible(bool active)
        {
            feedback.SetPresentationVisible(active);
        }
        private void OnDestroy() { Time.timeScale = 1f; }
    }
}
