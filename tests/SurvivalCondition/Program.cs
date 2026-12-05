using System;
using BirdLife.Gameplay;
namespace BirdLife.Gameplay { public sealed class SurvivalCondition { public enum Activity { GroundRest, GroundMove, Gliding, Wingbeats } } }
class Program
{
    static void Check(bool value, string name) { if (!value) throw new Exception(name); Console.WriteLine("PASS " + name); }
    static void Main()
    {
        Check(SurvivalConditionMath.Classify(false, 0, .08f, false) == SurvivalCondition.Activity.Gliding, "airborne without input is gliding");
        Check(SurvivalConditionMath.Classify(false, 1, .08f, true) == SurvivalCondition.Activity.Wingbeats, "recent accepted wingbeat");
        Check(SurvivalConditionMath.Classify(true, .2f, .08f, false) == SurvivalCondition.Activity.GroundMove, "actual ground movement");
        Check(SurvivalConditionMath.Classify(true, 0, .08f, false) == SurvivalCondition.Activity.GroundRest, "stationary grounded rest");
        Check(SurvivalConditionMath.Advance(99, 2, 1) == 100, "upper bound");
        Check(SurvivalConditionMath.Advance(1, -2, 1) == 0, "lower bound");
        Check(SurvivalConditionMath.Advance(42, 3, 0) == 42, "pause freezes value");
        Check(SurvivalConditionMath.Advance(50, -0.32f, 10) < SurvivalConditionMath.Advance(50, -0.08f, 10), "wingbeats consume more than glide");
        Check(SurvivalConditionMath.Advance(50, 0.45f, 10) > SurvivalConditionMath.Advance(50, 0.2f, 10), "refuge rests faster");
        Check(SurvivalConditionMath.Advance(50, .035f, 10) > 50, "hunger rises while resting");
    }
}
