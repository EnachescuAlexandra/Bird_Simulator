using BirdLife.Flight;
using UnityEngine;

namespace BirdLife.Gameplay
{
    // Runtime-only simplified activity capacity, not physiological measurements.
    [DefaultExecutionOrder(150)]
    public sealed class SurvivalCondition : MonoBehaviour
    {
        public enum Activity { GroundRest, GroundMove, Gliding, Wingbeats }
        [SerializeField] private BirdMotor bird;
        [SerializeField] private Transform refuge;
        [SerializeField] private FoodCollectible[] food;
        [SerializeField, Range(0,100)] private float initialHunger = 100f, initialEnergy = 100f;
        [SerializeField, Min(0)] private float hungerPerSecond = 0.035f, flightHungerExtra = 0.025f;
        [SerializeField, Min(0)] private float wingbeatEnergyPerSecond = 0.65f, glideEnergyPerSecond = 0.1f, groundEnergyPerSecond = 0.05f;
        [SerializeField, Min(0)] private float restEnergyPerSecond = 0.8f, refugeEnergyPerSecond = 1.4f;
        [SerializeField, Min(0)] private float foodHungerReduction = 28f, foodEnergyRecovery = 5f;
        [SerializeField, Min(0.1f)] private float refugeRadius = 2f, wingbeatWindow = 1f;
        [SerializeField, Min(0)] private float stationarySpeed = 0.08f;
        [Header("Gameplay balancing, not biological measurements")]
        [SerializeField] private AnimationCurve hungerSpeed = new AnimationCurve(new Keyframe(0, 1), new Keyframe(30, 1), new Keyframe(50, .95f), new Keyframe(75, .8f), new Keyframe(100, .65f));
        [SerializeField] private AnimationCurve hungerWing = new AnimationCurve(new Keyframe(0, 1), new Keyframe(30, 1), new Keyframe(50, .95f), new Keyframe(75, .8f), new Keyframe(100, .65f));
        [SerializeField] private AnimationCurve hungerClimb = new AnimationCurve(new Keyframe(0, 1), new Keyframe(30, 1), new Keyframe(50, .9f), new Keyframe(75, .7f), new Keyframe(100, .5f));
        [Tooltip("Energy percentage on X; fractional performance penalty on Y. Gameplay balancing only.")]
        [SerializeField] private AnimationCurve energyPenalty = new AnimationCurve(
            new Keyframe(0,.35f), new Keyframe(10,.3f), new Keyframe(20,.25f), new Keyframe(40,.2f),
            new Keyframe(60,.12f), new Keyframe(80,.05f), new Keyframe(90,0), new Keyframe(100,0));
        [SerializeField, Range(0, .5f)] private float maximumEnergyPenalty = .35f;
        [SerializeField, Range(0.5f, 1f)] private float minimumSpeed = .5f, minimumWing = .55f, minimumClimb = .5f;
        [SerializeField, Min(0.01f)] private float modifierChangePerSecond = 0.1f;
        [SerializeField, Range(.01f, .3f)] private float warningPenaltyThreshold = .05f;
        private CharacterController controller;
        private int lastWingbeats;
        private float wingRemaining, speedFactor = 1f, wingFactor = 1f, climbFactor = 1f;
        public float Hunger { get; private set; }
        public float Energy { get; private set; }
        public Activity CurrentActivity { get; private set; }
        public bool Active { get; private set; }
        public Vector3 TargetFlightModifiers { get; private set; } = Vector3.one;
        public Vector3 AppliedFlightModifiers => bird ? bird.ConditionModifiers : Vector3.one;
        public bool PerformanceReduced => Active && Mathf.Min(AppliedFlightModifiers.x,
            AppliedFlightModifiers.y, AppliedFlightModifiers.z) < 1f - warningPenaltyThreshold - .0001f;
        public int FoodConsumed { get; private set; }
        public bool NearRefuge => refuge && bird && (bird.transform.position - refuge.position).sqrMagnitude <= refugeRadius * refugeRadius;

        private void Awake() { if (bird) controller = bird.GetComponent<CharacterController>(); }
        public void BeginSurvival()
        {
            StopSurvival(); Hunger = Mathf.Clamp(initialHunger, 0, 100); Energy = Mathf.Clamp(initialEnergy, 0, 100);
            FoodConsumed = 0; lastWingbeats = bird.AcceptedWingbeats; wingRemaining = 0; Active = true;
            if (food != null) foreach (var item in food) if (item) item.Collected += Eat;
        }
        public void StopSurvival()
        {
            if (food != null) foreach (var item in food) if (item) item.Collected -= Eat;
            Active = false; speedFactor = wingFactor = climbFactor = 1f;
            TargetFlightModifiers = Vector3.one;
            if (bird) bird.SetConditionModifiers(1, 1, 1);
        }
        private void Eat(FoodCollectible item)
        {
            if (!Active) return;
            Hunger = Mathf.Clamp(Hunger - foodHungerReduction, 0, 100);
            Energy = Mathf.Clamp(Energy + foodEnergyRecovery, 0, 100); FoodConsumed++;
        }
        private void Update()
        {
            float dt = Time.deltaTime;
            // timeScale changes immediately, while deltaTime belongs to the current frame.
            if (!Active || !bird || !controller || Time.timeScale <= 0f || dt <= 0) return;
            int beats = bird.AcceptedWingbeats;
            if (beats > lastWingbeats) wingRemaining = wingbeatWindow;
            lastWingbeats = beats;
            bool grounded = controller.isGrounded && !bird.IsFlying;
            CurrentActivity = SurvivalConditionMath.Classify(grounded, bird.ActualSpeed, stationarySpeed, wingRemaining > 0);
            wingRemaining = Mathf.Max(0, wingRemaining - dt);
            Hunger = SurvivalConditionMath.Advance(Hunger, hungerPerSecond + (!grounded ? flightHungerExtra : 0), dt);
            float energyRate = CurrentActivity == Activity.Wingbeats ? -wingbeatEnergyPerSecond
                : CurrentActivity == Activity.Gliding ? -glideEnergyPerSecond
                : CurrentActivity == Activity.GroundMove ? -groundEnergyPerSecond
                : NearRefuge ? refugeEnergyPerSecond : restEnergyPerSecond;
            Energy = SurvivalConditionMath.Advance(Energy, energyRate, dt);
            float energyFactor = 1f - Mathf.Clamp(energyPenalty.Evaluate(Energy), 0, maximumEnergyPenalty);
            TargetFlightModifiers = new Vector3(
                Mathf.Clamp(hungerSpeed.Evaluate(Hunger) * energyFactor, minimumSpeed, 1f),
                Mathf.Clamp(hungerWing.Evaluate(Hunger) * energyFactor, minimumWing, 1f),
                Mathf.Clamp(hungerClimb.Evaluate(Hunger) * energyFactor, minimumClimb, 1f));
            speedFactor = Mathf.MoveTowards(speedFactor, TargetFlightModifiers.x, modifierChangePerSecond * dt);
            wingFactor = Mathf.MoveTowards(wingFactor, TargetFlightModifiers.y, modifierChangePerSecond * dt);
            climbFactor = Mathf.MoveTowards(climbFactor, TargetFlightModifiers.z, modifierChangePerSecond * dt);
            bird.SetConditionModifiers(speedFactor, wingFactor, climbFactor);
        }
        private void OnDisable() => StopSurvival();
    }
}
