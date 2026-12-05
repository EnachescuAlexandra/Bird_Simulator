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
        [SerializeField] private SurvivalCondition survival;
        [SerializeField] private SurvivalFoodRespawn respawn;
        [Header("Survival day")]
        [SerializeField] private SessionClock clock;
        [SerializeField] private DayCycleController dayCycle;
        [SerializeField] private SurvivalStatistics statistics;
        [SerializeField] private SessionSummary summary;
        [SerializeField] private CriticalHunger criticalHunger;
        [SerializeField] private GameplayHapticFeedback haptics;
        [SerializeField] private MissionFeedback feedback;
        [SerializeField] private FoodCollectible[] food;
        [SerializeField] private KeyboardFlightInput keyboard;
        [SerializeField] private TouchFlightInput touch;
        [SerializeField] private QuestFlightInput quest;
        private bool keyboardWasEnabled, touchWasEnabled, questWasEnabled;
        private bool running, paused;
        private bool completed, suspendedMotor, motorWasEnabled;
        private ScenarioCatalog.Mode current;
        public ScenarioCatalog Catalog => catalog;
        public bool Running => running;
        public bool Paused => paused;
        public bool Completed => completed;
        public SessionSummary Summary => summary;
        public ScenarioCatalog.Mode CurrentMode => current;
        public event System.Action Changed;

        private void Start()
        {
            if (!catalog || !bird || !mission || !feedback || food == null || food.Length == 0 || !keyboard || !touch || !quest)
            { Debug.LogError("GameplaySession requires the catalog and existing scene components.", this); enabled = false; return; }
            keyboardWasEnabled = keyboard.enabled; touchWasEnabled = touch.enabled; questWasEnabled = quest.enabled;
            if (clock) clock.Completed += CompleteSurvival;
            if (criticalHunger) criticalHunger.Expired += EndFromCriticalHunger;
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
            if (!available || (mode == ScenarioCatalog.Mode.Survival && (!survival || !respawn || !clock || !statistics || !summary || !criticalHunger || !dayCycle || !dayCycle.Configured))) return;
            Time.timeScale = 1f;
            SetInputs(false);
            feedback.SetMenuObscured(false);
            // Existing reset requires an enabled mission and motor. It resets every portion.
            mission.enabled = true;
            bool wasSuspended = suspendedMotor;
            RestoreMotor();
            if (!mission.TryRestartMission(mode != ScenarioCatalog.Mode.FreeExploration))
            {
                if (wasSuspended) SuspendMotor();
                // Preserve the prior session when placement or refuge reset cannot complete.
                mission.enabled = running && current == ScenarioCatalog.Mode.FoodForSurvival;
                feedback.SetMenuObscured(paused);
                if (!running) SetMissionVisible(false);
                Time.timeScale = paused ? 0f : 1f;
                SetInputs(running && !paused);
                return;
            }
            if (survival) survival.StopSurvival();
            if (respawn) respawn.StopRespawn();
            StopDay();
            if (summary) summary.Clear();
            completed = false;
            current = mode;
            bool isSurvival = mode == ScenarioCatalog.Mode.Survival;
            if (isSurvival)
            {
                survival.BeginSurvival(); respawn.BeginRespawn();
                clock.Begin(); dayCycle.BeginCycle(); statistics.BeginRecording();
                criticalHunger.BeginWatching();
            }
            bool foodMode = mode == ScenarioCatalog.Mode.FoodForSurvival;
            SetFoodActive(foodMode || isSurvival);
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
            if (clock) clock.SetPaused(true);
            paused = true; Time.timeScale = 0f; Changed?.Invoke();
        }
        public void Resume()
        {
            if (!running || !paused) return;
            Time.timeScale = 1f; paused = false;
            if (clock) clock.SetPaused(false);
            feedback.SetMenuObscured(false);
            foreach (var item in food) if (item) item.enabled = current == ScenarioCatalog.Mode.FoodForSurvival || current == ScenarioCatalog.Mode.Survival;
            SetInputs(true); Changed?.Invoke();
        }
        public void Restart() { if (running || completed) StartMode(current); }
        public void ReturnToMenu()
        {
            if (!isActiveAndEnabled) return;
            Time.timeScale = 1f; SetInputs(false);
            if (survival) survival.StopSurvival();
            if (respawn) respawn.StopRespawn();
            StopDay(); RestoreMotor();
            if (summary) summary.Clear();
            mission.enabled = true; mission.TryRestartMission(false);
            SetFoodActive(false); SetMissionVisible(false); mission.enabled = false;
            feedback.SetMenuObscured(false);
            running = paused = completed = false; Changed?.Invoke();
        }
        private void CompleteSurvival() => EndSurvival(SurvivalEndReason.Nightfall);
        private void EndFromCriticalHunger() => EndSurvival(SurvivalEndReason.CriticalHunger);
        private void EndSurvival(SurvivalEndReason reason)
        {
            if (!running || current != ScenarioCatalog.Mode.Survival) return;
            var result = statistics.Finish(); result.endReason = reason; summary.Show(result);
            clock.Stop(); criticalHunger.StopWatching();
            SetInputs(false); SetFoodActive(false);
            survival.StopSurvival(); respawn.StopRespawn();
            SuspendMotor();
            running = paused = false; completed = true;
            // Keep the nightfall environment and physical HMD tracking while showing results.
            Changed?.Invoke();
        }
        private void SuspendMotor()
        {
            motorWasEnabled = bird.enabled; bird.enabled = false; suspendedMotor = true;
        }
        private void RestoreMotor()
        {
            if (!suspendedMotor) return;
            bird.enabled = motorWasEnabled; suspendedMotor = false;
        }
        private void StopDay()
        {
            if (criticalHunger) criticalHunger.StopWatching();
            if (clock) clock.Stop();
            if (statistics) statistics.StopRecording();
            if (dayCycle) dayCycle.RestoreEnvironment();
        }
        private void SetInputs(bool active)
        {
            if (haptics) haptics.SetGameplayActive(active);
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
        private void OnDestroy()
        {
            if (clock) clock.Completed -= CompleteSurvival;
            if (criticalHunger) criticalHunger.Expired -= EndFromCriticalHunger;
            StopDay(); Time.timeScale = 1f;
        }
    }
}
