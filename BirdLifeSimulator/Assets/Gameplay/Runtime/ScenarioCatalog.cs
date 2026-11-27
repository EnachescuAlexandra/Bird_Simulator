using UnityEngine;

namespace BirdLife.Gameplay
{
    // Independent dimensions; only entries explicitly marked implemented are offered.
    [CreateAssetMenu(menuName = "BirdLife/Scenario Catalog")]
    public sealed class ScenarioCatalog : ScriptableObject
    {
        public enum Mode { FreeExploration, FoodForSurvival }
        [System.Serializable] public sealed class ModeOption
        {
            public string label;
            public Mode mode;
            public bool implemented = true;
        }
        [System.Serializable] public sealed class EnvironmentOption
        {
            public string label;
            public bool implemented;
        }
        public ModeOption[] modes;
        public EnvironmentOption[] habitats;
        public EnvironmentOption[] weather;
    }
}
