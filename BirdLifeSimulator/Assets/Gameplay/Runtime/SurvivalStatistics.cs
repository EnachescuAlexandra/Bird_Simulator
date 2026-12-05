using UnityEngine;

namespace BirdLife.Gameplay
{
    public enum SurvivalEndReason { Nightfall, CriticalHunger }
    // Detached end-of-day data is the integration point for future educational feedback.
    [System.Serializable]
    public sealed class SurvivalSessionResult
    {
        public float duration, finalHunger, averageHunger, energy;
        public int foodConsumed;
        public float flying, gliding, resting, groundMovement, severeCondition;
        public bool endedNearRefuge;
        public SurvivalEndReason endReason;
    }
    public sealed class SurvivalStatistics : MonoBehaviour
    {
        [SerializeField] private SessionClock clock;
        [SerializeField] private SurvivalCondition condition;
        [SerializeField, Range(0,100)] private float severeHunger = 75, lowEnergy = 20;
        private float hungerIntegral;
        private SurvivalSessionResult recording;
        public void BeginRecording()
        {
            StopRecording(); recording = new SurvivalSessionResult(); hungerIntegral = 0;
            clock.Advanced += Record;
        }
        private void Record(float dt)
        {
            recording.duration += dt;
            // Samples the already-updated condition and exclusive activity for this active step.
            hungerIntegral += condition.Hunger * dt;
            switch (condition.CurrentActivity)
            {
                case SurvivalCondition.Activity.Wingbeats: recording.flying += dt; break;
                case SurvivalCondition.Activity.Gliding: recording.gliding += dt; break;
                case SurvivalCondition.Activity.GroundRest: recording.resting += dt; break;
                case SurvivalCondition.Activity.GroundMove: recording.groundMovement += dt; break;
            }
            if (condition.Hunger >= severeHunger || condition.Energy <= lowEnergy) recording.severeCondition += dt;
        }
        public SurvivalSessionResult Finish()
        {
            StopRecording();
            recording.finalHunger = condition.Hunger; recording.energy = condition.Energy;
            recording.averageHunger = recording.duration > 0 ? hungerIntegral / recording.duration : condition.Hunger;
            recording.foodConsumed = condition.FoodConsumed; recording.endedNearRefuge = condition.NearRefuge;
            return recording;
        }
        public void StopRecording() { if (clock) clock.Advanced -= Record; }
        private void OnDisable() => StopRecording();
    }
}
