using System;
using UnityEngine;

namespace BirdLife.Gameplay
{
    // Independent active-play clock. Consumers receive the final, bounded step before completion.
    [DefaultExecutionOrder(250)]
    public sealed class SessionClock : MonoBehaviour
    {
        [SerializeField, Min(1)] private float durationSeconds = 300f;
        [SerializeField, Range(0, 24)] private float startHour = 6f, endHour = 20f;
        public float DurationSeconds => Mathf.Max(1f, durationSeconds);
        public float ElapsedSeconds { get; private set; }
        public float RemainingSeconds => Mathf.Max(0, DurationSeconds - ElapsedSeconds);
        public float Progress => Mathf.Clamp01(ElapsedSeconds / DurationSeconds);
        public float VirtualHour => Mathf.Lerp(startHour, endHour, Progress);
        public bool IsRunning { get; private set; }
        public bool IsPaused { get; private set; }
        public event Action<float> Advanced;
        public event Action Completed;
        public string TimeLabel
        {
            get { int minutes = Mathf.FloorToInt(VirtualHour * 60) % 1440; return $"{minutes / 60:00}:{minutes % 60:00}"; }
        }
        public string RemainingLabel => FormatDuration(Mathf.CeilToInt(RemainingSeconds));
        public static string FormatDuration(float seconds)
        { int whole = Mathf.Max(0, Mathf.RoundToInt(seconds)); return $"{whole / 60:00}:{whole % 60:00}"; }
        public void Begin() { ElapsedSeconds = 0; IsPaused = false; IsRunning = true; }
        public void SetPaused(bool value) => IsPaused = value;
        public void Stop() { IsRunning = false; IsPaused = false; }
        private void Update()
        {
            if (!IsRunning || IsPaused || Time.timeScale <= 0) return;
            float step = Mathf.Min(Time.unscaledDeltaTime, RemainingSeconds);
            ElapsedSeconds += step;
            Advanced?.Invoke(step);
            if (ElapsedSeconds >= DurationSeconds)
            { IsRunning = false; Completed?.Invoke(); }
        }
        private void OnDisable() => Stop();
    }
}
