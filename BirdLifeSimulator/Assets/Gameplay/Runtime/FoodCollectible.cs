using System;
using UnityEngine;
using UnityEngine.UI;
using BirdLife.Flight;

namespace BirdLife.Gameplay
{
    // Per-portion proximity collection. No input, mission state or movement ownership.
    public sealed class FoodCollectible : MonoBehaviour
    {
        [SerializeField] private BirdMotor bird;
        [SerializeField, Min(0.01f)] private float interactionRadius = 0.3f;
        [SerializeField] private GameObject foodVisual;
        [SerializeField] private Text feedback;
        [SerializeField, Tooltip("The shared MissionFeedback owns presentation instead of the standalone 1/1 message.")]
        private bool missionOwnsFeedback;
        private CharacterController controller;
        private Vector3 interactionPosition;
        private Vector3 visualOffset;
        private bool available = true;
        public bool Available => available;
        public Vector3 InteractionPosition => interactionPosition;
        public float InteractionRadius => interactionRadius;
        public BirdMotor Bird => bird;
        public bool IsCollected { get; private set; }
        public event Action<FoodCollectible> Collected;

        private void Awake()
        {
            controller = bird ? bird.GetComponent<CharacterController>() : null;
            if (!bird || !controller || !foodVisual || (!missionOwnsFeedback && !feedback)
                || foodVisual == gameObject || transform.IsChildOf(foodVisual.transform)
                || (feedback && feedback.transform.IsChildOf(foodVisual.transform))
                || float.IsNaN(interactionRadius) || float.IsInfinity(interactionRadius)
                || interactionRadius <= 0f)
            {
                Debug.LogError("FoodCollectible requires a bird/controller, positive radius, separate food visual and standalone feedback or mission-owned presentation.", this);
                enabled = false;
                return;
            }
            interactionPosition = transform.position;
            visualOffset = foodVisual.transform.position - interactionPosition;
            UpdateStandaloneFeedback();
        }

        // Only presentation and the proximity target move; the scene anchor and HUD stay put.
        public void SetInteractionPosition(Vector3 position)
        {
            interactionPosition = position;
            if (foodVisual) foodVisual.transform.position = position + visualOffset;
        }

        public void SetAvailable(bool value)
        {
            available = value;
            if (foodVisual) foodVisual.SetActive(value && !IsCollected);
        }

        private void LateUpdate()
        {
            // BirdMotor has already resolved this frame's movement and contacts in Update.
            if (available && !IsCollected && bird.isActiveAndEnabled && controller.enabled
                && controller.isGrounded && !bird.IsFlying
                && (bird.transform.position - interactionPosition).sqrMagnitude <= interactionRadius * interactionRadius)
            {
                IsCollected = true; // Set before side effects: re-entry cannot collect this portion again.
                foodVisual.SetActive(false);
                UpdateStandaloneFeedback();
                Collected?.Invoke(this);
            }

            // World-space uGUI uses the active tagged camera in both XR and non-XR modes.
            if (!missionOwnsFeedback && IsCollected && feedback && Camera.main)
                feedback.transform.rotation = Camera.main.transform.rotation;
        }

        // Portion-level reset only. FoodMission coordinates all portions and refreshes progress.
        // Does not emit Collected.
        public void ResetCollection()
        {
            IsCollected = false;
            if (foodVisual) foodVisual.SetActive(available);
            UpdateStandaloneFeedback();
        }

        private void UpdateStandaloneFeedback()
        {
            if (!missionOwnsFeedback && feedback)
                feedback.text = IsCollected ? "Food collected! (1/1)" : string.Empty;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
        }
    }
}
