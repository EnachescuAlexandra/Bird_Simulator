using UnityEngine;

namespace BirdLife.Gameplay
{
    // Presentation content only; GameplayMenu supplies the existing Android/XR interaction surface.
    public sealed class SessionSummary : MonoBehaviour
    {
        public SurvivalSessionResult Result { get; private set; }
        public void Show(SurvivalSessionResult result) => Result = result;
        public void Clear() => Result = null;
        public string Title => Result != null && Result.endReason == SurvivalEndReason.CriticalHunger
            ? "Session ended: critical hunger" : "A day in the woodland";
        public string StatisticsText
        {
            get
            {
                var r = Result;
                if (r == null) return "";
                return $"Session duration: {SessionClock.FormatDuration(r.duration)}    Food eaten: {r.foodConsumed}\n" +
                    $"Hunger: {r.finalHunger:0}% final / {r.averageHunger:0}% average\nEnergy remaining: {r.energy:0}%\n" +
                    $"Flying: {SessionClock.FormatDuration(r.flying)}    Gliding: {SessionClock.FormatDuration(r.gliding)}\n" +
                    $"Resting: {SessionClock.FormatDuration(r.resting)}    Severe condition: {SessionClock.FormatDuration(r.severeCondition)}\n" +
                    $"Finished near refuge: {(r.endedNearRefuge ? "Yes" : "No")}";
            }
        }
        public string Feedback
        {
            get
            {
                if (Result == null) return "";
                if (Result.endReason == SurvivalEndReason.CriticalHunger)
                    return "Your bird remained in a critical condition for too long. Try finding food earlier.";
                if (Result.averageHunger >= 70) return "Your bird spent much of the day hungry. Feeding more frequently could improve flight capability.";
                if (Result.energy < 30) return "Your bird ended with little energy. More time resting could help sustain activity.";
                if (Result.severeCondition > Result.duration * .4f) return "Poor condition affected much of this day. Feeding and resting can improve the next session.";
                return "You maintained a good balance between feeding, activity and recovery.";
            }
        }
    }
}
