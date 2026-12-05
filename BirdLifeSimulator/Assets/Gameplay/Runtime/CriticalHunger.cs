using System;
using UnityEngine;

namespace BirdLife.Gameplay
{
    // Hysteresis preserves one continuous episode until feeding crosses the recovery threshold.
    // Values are configurable gameplay abstractions, not biological survival limits.
    public sealed class CriticalHunger : MonoBehaviour
    {
        [SerializeField] private SurvivalCondition condition;
        [SerializeField] private SessionClock clock;
        [SerializeField] private bool failureEnabled = true;
        [SerializeField, Range(0,100)] private float criticalThreshold = 100, recoveryThreshold = 90;
        [SerializeField, Min(.01f)] private float maximumDuration = 150;
        [SerializeField, Min(0)] private float warningAfter = 60;
        [SerializeField, Range(0,.1f)] private float thresholdTolerance = .001f;
        private bool watching, episode, expired;
        public float ContinuousSeconds { get; private set; }
        public float RemainingSeconds => Mathf.Max(0, maximumDuration - ContinuousSeconds);
        public bool WarningActive => watching && failureEnabled && episode && ContinuousSeconds >= warningAfter;
        public event Action Expired;
        public void BeginWatching()
        {
            StopWatching(); watching = true; clock.Advanced += Advance;
        }
        public void StopWatching()
        {
            if (clock) clock.Advanced -= Advance;
            watching = episode = expired = false; ContinuousSeconds = 0;
        }
        private void Advance(float dt)
        {
            if (!watching || expired || !condition.Active) return;
            if (!failureEnabled || condition.Hunger < Mathf.Min(recoveryThreshold, criticalThreshold))
            { episode = false; ContinuousSeconds = 0; return; }
            if (!episode && condition.Hunger >= criticalThreshold - thresholdTolerance) episode = true;
            if (!episode) return;
            ContinuousSeconds += dt;
            if (ContinuousSeconds >= Mathf.Max(.01f, maximumDuration))
            { expired = true; Expired?.Invoke(); }
        }
        private void OnDisable() => StopWatching();
    }
}
