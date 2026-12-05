using UnityEngine;

namespace BirdLife.Gameplay
{
    [CreateAssetMenu(menuName = "BirdLife/Day Cycle Profile")]
    public sealed class DayCycleProfile : ScriptableObject
    {
        public Material skyTemplate;
        [Header("Normalized phase starts (keep ascending)")]
        [Range(0, 1)] public float morning = .08f, midday = .35f, afternoon = .52f, sunset = .78f, nightfall = .94f;
        [Header("Sun angles in degrees; progress on horizontal axis")]
        public AnimationCurve sunElevation = new AnimationCurve(new Keyframe(0, 7), new Keyframe(.45f, 65), new Keyframe(.85f, 5), new Keyframe(1, -8));
        public AnimationCurve sunAzimuth = AnimationCurve.Linear(0, 275, 1, 85);
        public AnimationCurve lightIntensity = new AnimationCurve(new Keyframe(0, .65f), new Keyframe(.35f, 1.25f), new Keyframe(.6f, 1.15f), new Keyframe(.85f, .5f), new Keyframe(1, .03f));
        public Gradient lightColor = Colors(new Color(1,.63f,.38f), new Color(1,.97f,.9f), new Color(1,.42f,.22f), new Color(.46f,.58f,.9f));
        [Header("Sky and navigation-safe ambient light")]
        public Gradient skyZenith = Colors(new Color(.3f,.23f,.47f), new Color(.13f,.4f,.78f), new Color(.31f,.16f,.38f), new Color(.025f,.045f,.12f));
        public Gradient skyHorizon = Colors(new Color(1,.6f,.37f), new Color(.64f,.8f,.96f), new Color(1,.29f,.12f), new Color(.12f,.18f,.3f));
        public Gradient groundColor = Colors(new Color(.2f,.17f,.17f), new Color(.34f,.38f,.34f), new Color(.25f,.15f,.14f), new Color(.09f,.12f,.17f));
        public Gradient ambientSky = Colors(new Color(.5f,.4f,.4f), new Color(.63f,.72f,.83f), new Color(.5f,.33f,.34f), new Color(.27f,.34f,.49f));
        public Gradient ambientEquator = Colors(new Color(.42f,.34f,.28f), new Color(.49f,.55f,.5f), new Color(.4f,.28f,.24f), new Color(.23f,.28f,.36f));
        public Gradient ambientGround = Colors(new Color(.25f,.25f,.22f), new Color(.3f,.33f,.28f), new Color(.25f,.21f,.19f), new Color(.16f,.19f,.24f));
        public AnimationCurve starVisibility = new AnimationCurve(new Keyframe(0, 0), new Keyframe(.83f, 0), new Keyframe(1, 1));
        [Header("Original woodland clouds (single panoramic mask)")]
        public Texture2D cloudMask;
        [Range(0, 3)] public float cloudOpacity = 1.5f;
        [Range(0, 360)] public float cloudRotation;
        public Gradient cloudColor = Colors(new Color(.96f,.72f,.57f), new Color(.93f,.96f,1), new Color(.95f,.48f,.3f), new Color(.16f,.2f,.3f));
        private static Gradient Colors(Color dawn, Color noon, Color dusk, Color night)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(dawn,0), new GradientColorKey(noon,.4f), new GradientColorKey(noon,.6f), new GradientColorKey(dusk,.85f), new GradientColorKey(night,1) },
                new[] { new GradientAlphaKey(1,0), new GradientAlphaKey(1,1) });
            return g;
        }
        public string Phase(float progress)
        {
            if (progress >= nightfall) return "Nightfall";
            if (progress >= sunset) return "Sunset";
            if (progress >= afternoon) return "Afternoon";
            if (progress >= midday) return "Midday";
            return progress >= morning ? "Morning" : "Sunrise";
        }
    }
}
