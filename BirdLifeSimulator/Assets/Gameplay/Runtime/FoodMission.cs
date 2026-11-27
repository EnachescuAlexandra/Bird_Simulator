using System;
using System.Collections.Generic;
using BirdLife.Flight;
using UnityEngine;

namespace BirdLife.Gameplay
{
    // Scene-local mission rules. Food owns detection; UI/input do not own state.
    [DefaultExecutionOrder(200)] // Arrival follows motor movement and food LateUpdates.
    public sealed class FoodMission : MonoBehaviour
    {
        public enum MissionState { Collecting, ReturnToRefuge, Completed }
        [SerializeField] private FoodCollectible[] portions = new FoodCollectible[3];
        [SerializeField, Min(1)] private int requiredFoodCount = 3;
        [SerializeField] private BirdMotor bird;
        [SerializeField] private FoodDistribution distribution; // Optional until Feature 007 is installed.
        [SerializeField] private Transform refuge;
        [SerializeField, Min(0.01f)] private float arrivalRadius = 0.55f;
        private CharacterController controller;
        private Vector3 previousBirdPosition;
        private bool returnApproachArmed;

        public int RequiredFoodCount => requiredFoodCount;
        public int CollectedCount { get; private set; }
        public MissionState State { get; private set; } = MissionState.Collecting;
        public bool ReturnRequiresReentry { get; private set; }
        // Includes state/recovery changes even when numeric progress stays unchanged.
        public event Action ProgressChanged;

        private void OnEnable()
        {
            controller = bird ? bird.GetComponent<CharacterController>() : null;
            var unique = new HashSet<FoodCollectible>();
            if (!bird || !controller || !refuge || portions == null
                || requiredFoodCount < 1 || requiredFoodCount > portions.Length
                || float.IsNaN(arrivalRadius) || float.IsInfinity(arrivalRadius) || arrivalRadius <= 0f)
            { Fail(); return; }
            foreach (var portion in portions)
                if (!portion || !unique.Add(portion)) { Fail(); return; }
            foreach (var portion in portions) portion.Collected += OnCollected;
            previousBirdPosition = bird.transform.position;
            returnApproachArmed = false; // Never accept missed movement on re-enable.
            RefreshProgress();
        }

        private void OnDisable()
        {
            if (portions == null) return;
            foreach (var portion in portions)
                if (portion) portion.Collected -= OnCollected;
        }

        private void OnCollected(FoodCollectible portion) => RefreshProgress();

        private void RefreshProgress()
        {
            if (State == MissionState.Completed) return;
            int count = 0;
            foreach (var portion in portions) if (portion.IsCollected) count++;
            CollectedCount = Mathf.Min(count, requiredFoodCount);
            State = CollectedCount >= requiredFoodCount ? MissionState.ReturnToRefuge : MissionState.Collecting;
            ProgressChanged?.Invoke();
        }

        private void LateUpdate()
        {
            Vector3 position = bird.transform.position;
            // ResetToRefuge teleports are excluded from ActualDisplacement by the motor.
            // Observe only: no input/device knowledge or mission rules enter the motor.
            bool discontinuity = (position - previousBirdPosition - bird.ActualDisplacement).sqrMagnitude > 0.0001f;
            previousBirdPosition = position;
            if (State != MissionState.ReturnToRefuge) return;
            if (!bird.isActiveAndEnabled || !controller.enabled) { returnApproachArmed = false; return; }
            bool inside = (position - refuge.position).sqrMagnitude <= arrivalRadius * arrivalRadius;
            bool previousReentry = ReturnRequiresReentry;
            if (discontinuity)
            {
                returnApproachArmed = false;
                ReturnRequiresReentry = inside;
            }
            else if (!inside)
            {
                returnApproachArmed = true;
                ReturnRequiresReentry = false;
            }
            else if (returnApproachArmed && controller.isGrounded && !bird.IsFlying)
            {
                State = MissionState.Completed;
                ReturnRequiresReentry = false;
                ProgressChanged?.Invoke();
                return;
            }
            if (ReturnRequiresReentry != previousReentry) ProgressChanged?.Invoke();
        }

        // Platform adapter UnityEvents call this operation. No scene/app reload.
        public void RestartMission() => TryRestartMission(true);

        // Feature 006 also resets on entering Free Exploration and returning to menu;
        // those transitions must not choose or consume a food distribution.
        public bool TryRestartMission(bool distributeFood)
        {
            if (!isActiveAndEnabled || !bird || !bird.isActiveAndEnabled || !controller || !controller.enabled) return false;
            Vector3[] positions = null; int[] ids = null;
            if (distributeFood && distribution && !distribution.TryPrepare(requiredFoodCount, out positions, out ids))
            {
                Debug.LogError("Food mission cannot start: fewer than three safe feeding locations and no valid fallback.", this);
                return false;
            }
            bird.ResetToRefuge();
            if (!bird.isActiveAndEnabled) return false;
            if (positions != null) distribution.Apply(positions, ids);
            foreach (var portion in portions) portion.ResetCollection();
            CollectedCount = 0;
            State = MissionState.Collecting;
            returnApproachArmed = ReturnRequiresReentry = false;
            previousBirdPosition = bird.transform.position;
            ProgressChanged?.Invoke();
            return true;
        }

        private void Fail()
        {
            Debug.LogError("FoodMission requires a bird/controller, refuge, positive finite radius, distinct portions and a target between one and available portions.", this);
            enabled = false;
        }
    }
}
