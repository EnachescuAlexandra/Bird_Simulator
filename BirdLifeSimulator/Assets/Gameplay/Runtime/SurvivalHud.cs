using UnityEngine;
using UnityEngine.UI;
using Unity.XR.CoreUtils;

namespace BirdLife.Gameplay
{
    // Presentation owns only its canvas and label; tracked camera transforms are never assigned.
    public sealed class SurvivalHud : MonoBehaviour
    {
        [SerializeField] private SurvivalCondition condition;
        [SerializeField] private GameplaySession session;
        [SerializeField] private SessionClock clock;
        [SerializeField] private DayCycleController dayCycle;
        [SerializeField] private CriticalHunger criticalHunger;
        [SerializeField] private Vector3 vrOffset = new Vector3(-0.55f, 0.36f, 1.6f);
        [SerializeField] private Color backgroundColor = new Color(.035f, .09f, .07f, .88f);
        [SerializeField] private Color hungerColor = new Color(.86f, .65f, .32f);
        [SerializeField] private Color energyColor = new Color(.5f, .76f, .55f);
        private Canvas canvas;
        private RectTransform panel, hungerFill, energyFill, dayFill;
        private Text hungerText, energyText, warningText, timeText, remainingText;
        private Camera attached;
        private Font font;

        private void Start()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var go = new GameObject("Survival HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvas = go.GetComponent<Canvas>(); canvas.sortingOrder = 20;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720); scaler.matchWidthOrHeight = .5f;
            panel = Rect("Condition Panel", go.transform, Vector2.zero, new Vector2(300, 216));
            panel.gameObject.AddComponent<Image>().color = backgroundColor;
            panel.GetComponent<Image>().raycastTarget = false;
            timeText = Label("Day Time", "", 14, -7, 272, 28, 21);
            remainingText = Label("Time Remaining", "", 14, -35, 272, 26, 18);
            dayFill = Bar("Day Progress", -64, new Color(.8f, .74f, .48f));
            Label("Hunger", "Hunger", 14, -81, 185, 28, 22);
            hungerText = Label("Hunger Percentage", "", 220, -81, 65, 28, 22, TextAnchor.MiddleRight);
            hungerFill = Bar("Hunger Bar", -111, hungerColor);
            Label("Energy", "Energy", 14, -129, 185, 28, 22);
            energyText = Label("Energy Percentage", "", 220, -129, 65, 28, 22, TextAnchor.MiddleRight);
            energyFill = Bar("Energy Bar", -159, energyColor);
            warningText = Label("Condition Warning", "", 14, -176, 272, 38, 15);
            warningText.color = new Color(.92f, .8f, .53f);
        }
        private static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = position; rect.sizeDelta = size; return rect;
        }
        private Text Label(string name, string value, float x, float y, float width, float height, int size, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var rect = Rect(name, panel, new Vector2(x, y), new Vector2(width, height));
            var label = rect.gameObject.AddComponent<Text>(); label.font = font; label.fontSize = size;
            label.text = value; label.alignment = align; label.raycastTarget = false;
            label.color = new Color(.85f, .94f, .85f); return label;
        }
        private RectTransform Bar(string name, float y, Color color)
        {
            var track = Rect(name, panel, new Vector2(14, y), new Vector2(272, 9));
            var image = track.gameObject.AddComponent<Image>(); image.color = new Color(.15f, .22f, .18f); image.raycastTarget = false;
            var fill = Rect("Fill", track, Vector2.zero, Vector2.zero);
            fill.anchorMin = Vector2.zero; fill.anchorMax = Vector2.one; fill.offsetMin = fill.offsetMax = Vector2.zero;
            image = fill.gameObject.AddComponent<Image>(); image.color = color; image.raycastTarget = false; return fill;
        }
        private void LateUpdate()
        {
            if (!canvas || !condition || !session) return;
            bool show = condition.Active && session.Running && !session.Paused;
            canvas.enabled = show; if (!show) return;
            var cam = Camera.main; if (!cam) { canvas.enabled = false; return; }
            if (attached != cam)
            {
                attached = cam; bool xr = cam.GetComponentInParent<XROrigin>() != null;
                canvas.transform.SetParent(xr ? cam.transform : transform, false);
                canvas.renderMode = xr ? RenderMode.WorldSpace : RenderMode.ScreenSpaceOverlay;
                canvas.transform.localRotation = Quaternion.identity;
                panel.anchoredPosition = xr ? Vector2.zero : new Vector2(25, -25);
                panel.anchorMin = panel.anchorMax = panel.pivot = xr ? new Vector2(.5f, .5f) : new Vector2(0, 1);
                if (xr)
                {
                    ((RectTransform)canvas.transform).sizeDelta = new Vector2(300, 216);
                    canvas.transform.localPosition = vrOffset;
                    canvas.transform.localScale = Vector3.one * .0015f;
                }
                else canvas.transform.localScale = Vector3.one;
            }
            hungerFill.anchorMax = new Vector2(Mathf.Clamp01(condition.Hunger / 100f), 1);
            energyFill.anchorMax = new Vector2(Mathf.Clamp01(condition.Energy / 100f), 1);
            hungerText.text = $"{condition.Hunger:0}%"; energyText.text = $"{condition.Energy:0}%";
            warningText.text = condition.PerformanceReduced ? "Flight capability reduced" : "";
            if (criticalHunger && criticalHunger.WarningActive)
                warningText.text = $"Critical hunger — find food to recover.\nTime remaining: {SessionClock.FormatDuration(Mathf.CeilToInt(criticalHunger.RemainingSeconds))}";
            if (clock && dayCycle)
            {
                timeText.text = $"{dayCycle.Phase} — {clock.TimeLabel}";
                remainingText.text = $"Time until nightfall: {clock.RemainingLabel}";
                dayFill.anchorMax = new Vector2(clock.Progress, 1);
            }
        }
        private void OnDisable()
        {
            if (canvas) canvas.enabled = false;
        }
        private void OnDestroy() { if (canvas) Destroy(canvas.gameObject); }
    }
}
