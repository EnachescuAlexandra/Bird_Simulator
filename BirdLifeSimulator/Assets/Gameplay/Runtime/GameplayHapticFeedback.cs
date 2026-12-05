using BirdLife.Flight;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

namespace BirdLife.Gameplay
{
    // Reusable gameplay-to-XR bridge; no dependency on Survival or flight calculations.
    public sealed class GameplayHapticFeedback : MonoBehaviour
    {
        public enum FeedbackEvent { Wingbeat, Takeoff, Landing, Food }
        [System.Serializable]
        public struct Pulse
        {
            [Range(0,1)] public float amplitude;
            [Range(0,.2f)] public float duration;
            public Pulse(float amplitude, float duration) { this.amplitude = amplitude; this.duration = duration; }
        }
        [SerializeField] private BirdMotor bird;
        [SerializeField] private FoodCollectible[] food;
        [SerializeField] private HapticImpulsePlayer[] controllers;
        [SerializeField] private bool hapticsEnabled = true;
        [SerializeField, Min(.01f)] private float cooldown = .12f;
        [SerializeField] private Pulse wingbeat = new Pulse(.1f,.035f), takeoff = new Pulse(.16f,.06f),
            landing = new Pulse(.12f,.05f), feeding = new Pulse(.18f,.07f);
        private bool gameplayActive = true;
        private float lastAttempt = float.NegativeInfinity, impulseUntil;
        private void OnEnable()
        {
            if (bird) { bird.WingbeatAccepted += Wingbeat; bird.TookOff += Takeoff; bird.Landed += Landing; }
            if (food != null) foreach (var item in food) if (item) item.Collected += Food;
        }
        private void Wingbeat() => TryPulse(FeedbackEvent.Wingbeat);
        private void Takeoff() => TryPulse(FeedbackEvent.Takeoff);
        private void Landing() => TryPulse(FeedbackEvent.Landing);
        private void Food(FoodCollectible item) => TryPulse(FeedbackEvent.Food);
        public void SetGameplayActive(bool value)
        {
            if (!value) StopPulse();
            if (value != gameplayActive) lastAttempt = float.NegativeInfinity;
            gameplayActive = value;
        }
        // Future environmental feedback may call this entry point without changing the motor.
        public bool TryPulse(FeedbackEvent kind)
        {
            if (!isActiveAndEnabled || !hapticsEnabled || !gameplayActive || Time.timeScale <= 0 ||
                !Application.isFocused || Time.unscaledTime - lastAttempt < Mathf.Max(.01f,cooldown)) return false;
            var pulse = kind == FeedbackEvent.Wingbeat ? wingbeat : kind == FeedbackEvent.Takeoff ? takeoff
                : kind == FeedbackEvent.Landing ? landing : feeding;
            lastAttempt = Time.unscaledTime;
            bool sent = false;
            if (controllers != null) foreach (var player in controllers)
                if (player && player.isActiveAndEnabled)
                    sent |= player.SendHapticImpulse(Mathf.Clamp01(pulse.amplitude), Mathf.Clamp(pulse.duration,0,.2f));
            if (sent) impulseUntil = Time.unscaledTime + Mathf.Clamp(pulse.duration,0,.2f);
            return sent; // XRI returns false when no compatible output channel/device exists.
        }
        private void StopPulse()
        {
            if (Time.unscaledTime < impulseUntil && controllers != null)
                foreach (var player in controllers) if (player && player.isActiveAndEnabled) player.SendHapticImpulse(0,.01f);
            impulseUntil = 0;
        }
        private void OnDisable()
        {
            if (bird) { bird.WingbeatAccepted -= Wingbeat; bird.TookOff -= Takeoff; bird.Landed -= Landing; }
            if (food != null) foreach (var item in food) if (item) item.Collected -= Food;
            StopPulse();
        }
    }
}
