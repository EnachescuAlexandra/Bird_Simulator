using UnityEngine;

namespace BirdLife.Audio
{
    // Scene-local ambience; a single chosen source plays at a time, independently of mission state.
    public sealed class IntermittentWildlifeAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip clip;
        [SerializeField] private AudioSource[] sources;
        [SerializeField, Range(0f, 1f)] private float volume = 0.22f;
        [SerializeField, Min(0f)] private float minimumInterval = 25f;
        [SerializeField, Min(0f)] private float maximumInterval = 55f;
        [SerializeField, Min(0.01f)] private float minimumDistance = 3f;
        [SerializeField, Min(0.02f)] private float maximumDistance = 24f;
        private AudioSource playing;
        private int previous = -1;
        private float remaining;
        private bool suspended;
        private bool appPaused;

        private void Start()
        {
            if (!clip || sources == null || sources.Length == 0)
            { Debug.LogError("IntermittentWildlifeAudio requires a clip and at least one source.", this); enabled = false; return; }
            foreach (var source in sources)
            {
                if (!source) { Debug.LogError("IntermittentWildlifeAudio has a missing source.", this); enabled = false; return; }
                source.playOnAwake = false; source.loop = false; source.clip = clip; source.spatialBlend = 1f;
                source.rolloffMode = AudioRolloffMode.Linear;
                source.minDistance = Mathf.Max(0.01f, minimumDistance);
                source.maxDistance = Mathf.Max(source.minDistance + 0.01f, maximumDistance);
                source.volume = Mathf.Clamp01(volume);
            }
            Schedule();
        }
        private void Update()
        {
            bool pause = appPaused || Time.timeScale <= 0f;
            if (pause != suspended)
            {
                suspended = pause;
                if (playing) { if (pause) playing.Pause(); else playing.UnPause(); }
            }
            if (suspended) return;
            if (playing)
            {
                if (playing.isPlaying) return;
                playing = null; Schedule();
            }
            remaining -= Time.deltaTime;
            if (remaining > 0f) return;
            int index = Random.Range(0, sources.Length);
            if (sources.Length > 1 && index == previous) index = (index + 1 + Random.Range(0, sources.Length - 1)) % sources.Length;
            previous = index; playing = sources[index]; playing.Play();
        }
        private void Schedule()
        {
            float low = Mathf.Max(0f, minimumInterval), high = Mathf.Max(low, maximumInterval);
            remaining = Random.Range(low, high);
        }
        private void OnApplicationPause(bool paused)
        {
            appPaused = paused;
            if (paused && !suspended)
            {
                suspended = true;
                if (playing) playing.Pause();
            }
        }
        private void OnDisable() { if (playing) playing.Stop(); playing = null; suspended = false; }
    }
}
