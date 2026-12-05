using System.Collections.Generic;
using UnityEngine;

namespace BirdLife.Gameplay
{
    public sealed class SurvivalFoodRespawn : MonoBehaviour
    {
        [SerializeField] private FoodDistribution distribution;
        [SerializeField] private FoodCollectible[] portions;
        [SerializeField, Min(0.1f)] private float delaySeconds = 35f, retrySeconds = 3f;
        [SerializeField, Min(0)] private float playerExclusionDistance = 4f;
        private readonly Dictionary<FoodCollectible, float> pending = new Dictionary<FoodCollectible, float>();
        private readonly List<FoodCollectible> work = new List<FoodCollectible>();
        private bool active;
        public void BeginRespawn()
        {
            StopRespawn(); active = true;
            if (portions != null) foreach (var item in portions) if (item) item.Collected += OnCollected;
        }
        public void StopRespawn()
        {
            if (portions != null) foreach (var item in portions) if (item) item.Collected -= OnCollected;
            active = false; pending.Clear();
        }
        private void OnCollected(FoodCollectible item) { if (active) pending[item] = delaySeconds; }
        private void Update()
        {
            if (!active || Time.timeScale <= 0f || Time.deltaTime <= 0 || !distribution) return;
            work.Clear(); work.AddRange(pending.Keys);
            foreach (var item in work)
            {
                float remaining = pending[item] - Time.deltaTime;
                if (remaining > 0) { pending[item] = remaining; continue; }
                if (distribution.TryRespawnPosition(item, playerExclusionDistance, out var position))
                { item.SetInteractionPosition(position); item.ResetCollection(); pending.Remove(item); }
                else pending[item] = Mathf.Max(0.1f, retrySeconds);
            }
        }
        private void OnDisable() => StopRespawn();
    }
}
