namespace BirdLife.Gameplay
{
    // Pure rules shared with offline verification; rates are percentage points per second.
    public static class SurvivalConditionMath
    {
        public static float Clamp(float value) => value < 0f ? 0f : value > 100f ? 100f : value;
        public static SurvivalCondition.Activity Classify(bool grounded, float speed, float threshold, bool recentWingbeat)
            => !grounded ? (recentWingbeat ? SurvivalCondition.Activity.Wingbeats : SurvivalCondition.Activity.Gliding)
                : speed > threshold ? SurvivalCondition.Activity.GroundMove : SurvivalCondition.Activity.GroundRest;
        public static float Advance(float value, float rate, float seconds)
            => seconds > 0f ? Clamp(value + rate * seconds) : Clamp(value);
    }
}
