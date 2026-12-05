using UnityEngine;
using UnityEngine.Rendering;

namespace BirdLife.Gameplay
{
    // Reusable environmental presentation. No bird, mission or condition dependencies.
    public sealed class DayCycleController : MonoBehaviour
    {
        [SerializeField] private SessionClock clock;
        [SerializeField] private DayCycleProfile profile;
        [SerializeField] private Light sun;
        private Material originalSky, runtimeSky;
        private Light originalSun;
        private Quaternion originalRotation;
        private Color originalColor, originalAmbientSky, originalEquator, originalGround;
        private float originalIntensity, originalAmbientIntensity;
        private AmbientMode originalAmbientMode;
        public bool Active { get; private set; }
        public bool Configured => clock && profile && profile.skyTemplate && sun && sun.type == LightType.Directional;
        public string Phase => profile ? profile.Phase(clock ? clock.Progress : 0) : "";
        public DayCycleProfile Profile => profile;
        public void BeginCycle()
        {
            RestoreEnvironment();
            if (!Configured) { Debug.LogError("Day cycle requires a clock, profile, sky template and directional light.", this); return; }
            originalSky = RenderSettings.skybox; originalSun = RenderSettings.sun;
            originalRotation = sun.transform.rotation; originalColor = sun.color; originalIntensity = sun.intensity;
            originalAmbientMode = RenderSettings.ambientMode; originalAmbientIntensity = RenderSettings.ambientIntensity;
            originalAmbientSky = RenderSettings.ambientSkyColor; originalEquator = RenderSettings.ambientEquatorColor; originalGround = RenderSettings.ambientGroundColor;
            runtimeSky = new Material(profile.skyTemplate) { name = "Day Cycle Sky (runtime)" };
            runtimeSky.SetTexture("_CloudMask", profile.cloudMask ? profile.cloudMask : Texture2D.blackTexture);
            RenderSettings.skybox = runtimeSky; RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientIntensity = 1;
            Active = true; clock.Advanced += Advance; Apply();
        }
        private void Advance(float seconds) => Apply();
        private void Apply()
        {
            float t = clock.Progress;
            sun.transform.rotation = Quaternion.Euler(profile.sunElevation.Evaluate(t), profile.sunAzimuth.Evaluate(t), 0);
            sun.color = profile.lightColor.Evaluate(t); sun.intensity = Mathf.Max(0, profile.lightIntensity.Evaluate(t));
            RenderSettings.ambientSkyColor = profile.ambientSky.Evaluate(t);
            RenderSettings.ambientEquatorColor = profile.ambientEquator.Evaluate(t);
            RenderSettings.ambientGroundColor = profile.ambientGround.Evaluate(t);
            runtimeSky.SetColor("_Zenith", profile.skyZenith.Evaluate(t));
            runtimeSky.SetColor("_Horizon", profile.skyHorizon.Evaluate(t));
            runtimeSky.SetColor("_Ground", profile.groundColor.Evaluate(t));
            runtimeSky.SetFloat("_Stars", Mathf.Clamp01(profile.starVisibility.Evaluate(t)));
            runtimeSky.SetColor("_CloudColor", profile.cloudColor.Evaluate(t));
            runtimeSky.SetFloat("_CloudOpacity", profile.cloudMask ? profile.cloudOpacity : 0);
            runtimeSky.SetFloat("_CloudRotation", profile.cloudRotation / 360f);
        }
        public void RestoreEnvironment()
        {
            if (!Active) return;
            clock.Advanced -= Advance;
            RenderSettings.skybox = originalSky; RenderSettings.sun = originalSun;
            if (sun) { sun.transform.rotation = originalRotation; sun.color = originalColor; sun.intensity = originalIntensity; }
            RenderSettings.ambientMode = originalAmbientMode; RenderSettings.ambientIntensity = originalAmbientIntensity;
            RenderSettings.ambientSkyColor = originalAmbientSky; RenderSettings.ambientEquatorColor = originalEquator; RenderSettings.ambientGroundColor = originalGround;
            if (runtimeSky) Destroy(runtimeSky);
            runtimeSky = null; Active = false;
        }
        private void OnDisable() => RestoreEnvironment();
    }
}
