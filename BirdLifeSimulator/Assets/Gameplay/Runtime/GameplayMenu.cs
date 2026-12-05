using BirdLife.Flight;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;
using Unity.XR.CoreUtils;

namespace BirdLife.Gameplay
{
    // Constructs a small shared uGUI surface using the scene's existing event systems.
    public sealed class GameplayMenu : MonoBehaviour
    {
        [SerializeField] private GameplaySession session;
        [SerializeField] private QuestFlightInput quest;
        [Header("Menu appearance")]
        [SerializeField] private string displayTitle = "Blackbird: First Flight";
        [SerializeField] private string subtitle = "Life through the eyes of a blackbird";
        [SerializeField] private Color panelColor = new Color(0.045f, 0.10f, 0.09f, 0.96f);
        [SerializeField] private Color buttonColor = new Color(0.16f, 0.34f, 0.26f, 1f);
        [SerializeField] private Color secondaryTextColor = new Color(0.76f, 0.86f, 0.78f, 1f);
        [SerializeField] private Font menuFont;
        [Header("World-space menu")]
        [SerializeField, Min(0.5f)] private float menuDistance = 1.7f;
        [SerializeField, Min(0.0001f)] private float worldScale = 0.0015f;
        private Canvas canvas;
        private GraphicRaycaster screenRaycaster;
        private TrackedDeviceGraphicRaycaster xrRaycaster;
        private RectTransform panel;
        private InputAction pauseAction;
        private bool instructions, missions, xr, positioned;
        private Vector3 previousCameraPosition;
        private readonly Vector3[] pauseCorners = new Vector3[4];
        private bool pausePlacementReady;
        private Camera layoutCamera;
        private Font font;

        private void Start()
        {
            if (!session || !quest) { Debug.LogError("GameplayMenu requires session and Quest adapter.", this); enabled = false; return; }
            font = menuFont ? menuFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var go = new GameObject("Session Menu", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(TrackedDeviceGraphicRaycaster));
            go.transform.SetParent(transform, false);
            canvas = go.GetComponent<Canvas>(); canvas.sortingOrder = 100;
            screenRaycaster = go.GetComponent<GraphicRaycaster>();
            xrRaycaster = go.GetComponent<TrackedDeviceGraphicRaycaster>();
            var scaler = go.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720); scaler.matchWidthOrHeight = 0f;
            var panelObject = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panelObject.transform.SetParent(go.transform, false); panel = panelObject.GetComponent<RectTransform>();
            panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.5f); panel.sizeDelta = new Vector2(840, 640);
            panelObject.GetComponent<Image>().color = panelColor;
            session.Changed += Rebuild;
            pauseAction = new InputAction("Pause", InputActionType.Button);
            pauseAction.AddBinding("<Keyboard>/escape");
            pauseAction.AddBinding("<XRController>{LeftHand}/menuButton");
            pauseAction.Enable();
            Rebuild();
        }

        private void Update()
        {
            if (!canvas) return;
            if (pauseAction.WasPressedThisFrame() && session.Running)
            { if (session.Paused) session.Resume(); else session.Pause(); }
            var cam = Camera.main;
            if (!cam) return;
            bool useXR = cam.GetComponentInParent<XROrigin>() != null;
            if (layoutCamera != cam || useXR != xr || !positioned)
            { layoutCamera = cam; xr = useXR; ConfigureCanvas(cam); }
            if (xr)
            {
                // Restore the original full-menu observer translation and Update placement.
                // Gameplay Pause uses the objective HUD's viewing-region placement in LateUpdate.
                if (!session.Running || session.Paused)
                {
                    canvas.transform.position += cam.transform.position - previousCameraPosition;
                    previousCameraPosition = cam.transform.position;
                }
            }
            else
            {
                LayoutScreenPanel();
            }
        }
        private void LateUpdate()
        {
            if (!canvas || !xr || !layoutCamera || !session.Running || session.Paused) return;
            // Same mechanism as MissionFeedback: retain orientation while visible, reanchor
            // when the panel leaves the viewing region. Only this gameplay button is affected.
            var cam = layoutCamera;
            canvas.transform.position += cam.transform.position - previousCameraPosition;
            bool visible = pausePlacementReady;
            panel.GetWorldCorners(pauseCorners);
            foreach (var corner in pauseCorners)
            {
                var viewport = cam.WorldToViewportPoint(corner);
                if (viewport.z <= cam.nearClipPlane || viewport.z >= cam.farClipPlane
                    || viewport.x < .05f || viewport.x > .95f || viewport.y < .08f || viewport.y > .92f)
                    visible = false;
            }
            if (!visible)
                canvas.transform.SetPositionAndRotation(cam.transform.TransformPoint(Vector3.forward * menuDistance), cam.transform.rotation);
            previousCameraPosition = cam.transform.position;
            pausePlacementReady = true;
        }
        private void LayoutScreenPanel()
        {
            var canvasSize = ((RectTransform)canvas.transform).rect.size;
            if (!session.Running || session.Paused)
            {
                // Preserve the existing full-menu layout and visual scale.
                float fit = Mathf.Min(1f, canvasSize.x / 900f, canvasSize.y / 700f);
                panel.localScale = Vector3.one * Mathf.Max(0.1f, fit);
                return;
            }
            if (Screen.width <= 0 || Screen.height <= 0) return;
            var safe = Screen.safeArea;
            var unitsPerPixel = new Vector2(canvasSize.x / Screen.width, canvasSize.y / Screen.height);
            float scale = Mathf.Min(1f, safe.width * unitsPerPixel.x / (panel.sizeDelta.x + 32f),
                safe.height * unitsPerPixel.y / (panel.sizeDelta.y + 32f));
            float padding = 16f * scale; // Canvas units, independent of physical phone pixels.
            panel.anchorMin = panel.anchorMax = panel.pivot = Vector2.one;
            panel.localScale = Vector3.one * scale;
            panel.anchoredPosition = new Vector2((safe.xMax - Screen.width) * unitsPerPixel.x - padding,
                (safe.yMax - Screen.height) * unitsPerPixel.y - padding);
        }
        private void ConfigureCanvas(Camera cam)
        {
            positioned = true;
            pausePlacementReady = false;
            canvas.renderMode = xr ? RenderMode.WorldSpace : RenderMode.ScreenSpaceOverlay;
            canvas.worldCamera = xr ? cam : null;
            screenRaycaster.enabled = !xr; xrRaycaster.enabled = xr;
            if (xr)
            {
                var rect = (RectTransform)canvas.transform;
                rect.sizeDelta = new Vector2(1000, 800); rect.localScale = Vector3.one * worldScale;
                rect.pivot = new Vector2(.5f, .5f);
                panel.localScale = Vector3.one;
                panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(.5f, .5f);
                panel.anchoredPosition = session.Running && !session.Paused ? new Vector2(350, 310) : Vector2.zero;
                canvas.transform.SetPositionAndRotation(cam.transform.position + cam.transform.forward * menuDistance,
                    cam.transform.rotation);
                previousCameraPosition = cam.transform.position;
            }
            else { canvas.transform.localScale = Vector3.one; canvas.transform.rotation = Quaternion.identity; }
        }
        private void Rebuild()
        {
            if (!panel) return;
            foreach (Transform child in panel) Destroy(child.gameObject);
            bool inGame = session.Running && !session.Paused;
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(.5f, .5f);
            panel.sizeDelta = inGame ? new Vector2(220, 76) : new Vector2(840, 640);
            panel.anchoredPosition = inGame ? new Vector2(350, 310) : Vector2.zero;
            if (inGame)
            {
                instructions = missions = false; Button("Pause", 0, session.Pause, 200, 60);
                if (!xr) LayoutScreenPanel();
                positioned = false; return;
            }
            positioned = false;
            if (session.Completed)
            {
                instructions = missions = false;
                Title(session.Summary.Title, 250);
                Label(session.Summary.StatisticsText, 85, 760, 235, 26, secondaryTextColor);
                Label(session.Summary.Feedback, -85, 730, 95, 24);
                Button("Restart Session", -185, session.Restart);
                Button("Main Menu", -265, session.ReturnToMenu);
                return;
            }
            if (instructions)
            {
                Title("How to Play", 250);
                Label(MenuInstructions.ForPlatform(xr, Application.isEditor), 30, 730, 340, 27);
                Button("Back", -245, () => { instructions = false; Rebuild(); });
                return;
            }
            if (missions && !session.Paused)
            {
                Title("Predefined Missions", 250);
                Label("Practise flight, find three food portions and return to the refuge.", 135, 720, 100, 26, secondaryTextColor);
                foreach (var option in session.Catalog.modes)
                    if (option != null && option.implemented && option.mode == ScenarioCatalog.Mode.FoodForSurvival)
                        Button("Foraging Mission", 0, () => session.StartMode(ScenarioCatalog.Mode.FoodForSurvival));
                Button("Back", -180, () => { missions = false; Rebuild(); });
                return;
            }
            Title(session.Paused ? "Paused" : displayTitle, session.Paused ? 250 : 255);
            if (session.Paused)
            {
                Button("Resume", 130, session.Resume);
                Button("Restart", 45, session.Restart);
                Button("How to Play", -40, () => { instructions = true; Rebuild(); });
                Button("Return to Menu", -125, session.ReturnToMenu);
            }
            else
            {
                Label(subtitle, 200, 740, 44, 23, secondaryTextColor);
                Label("Normal woodland  |  Clear weather", 152, 720, 44, 23, secondaryTextColor);
                var catalog = session.Catalog;
                int index = 0;
                if (catalog && catalog.modes != null)
                    foreach (var option in catalog.modes)
                    {
                        if (option == null || !option.implemented) continue;
                        var selected = option.mode;
                        if (selected == ScenarioCatalog.Mode.FoodForSurvival)
                            Button("Predefined Missions", 75 - index * 75, () => { missions = true; Rebuild(); });
                        else Button(option.label, 75 - index * 75, () => session.StartMode(selected));
                        index++;
                    }
                Button("How to Play", -180, () => { instructions = true; Rebuild(); });
            }
        }
        private void Title(string text, float y) => Label(text, y, 760, 75, 42);
        private void Label(string value, float y, float width, float height, int size, Color? color = null)
        {
            var obj = new GameObject("Text", typeof(RectTransform), typeof(Text)); obj.transform.SetParent(panel, false);
            var rect = obj.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0, y); rect.sizeDelta = new Vector2(width, height);
            var text = obj.GetComponent<Text>(); text.font = font; text.text = value; text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter; text.color = color ?? Color.white; text.raycastTarget = false;
        }
        private void Button(string label, float y, UnityEngine.Events.UnityAction action, float width = 520, float height = 68)
        {
            var obj = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(EventTrigger));
            obj.transform.SetParent(panel, false); var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f); rect.anchoredPosition = new Vector2(0, y); rect.sizeDelta = new Vector2(width, height);
            obj.GetComponent<Image>().color = buttonColor;
            var button = obj.GetComponent<Button>(); button.onClick.AddListener(action);
            var trigger = obj.GetComponent<EventTrigger>();
            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter }; enter.callback.AddListener(_ => quest.SetUIHover(true)); trigger.triggers.Add(enter);
            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit }; exit.callback.AddListener(_ => quest.SetUIHover(false)); trigger.triggers.Add(exit);
            var textObject = new GameObject("Label", typeof(RectTransform), typeof(Text)); textObject.transform.SetParent(obj.transform, false);
            var textRect = textObject.GetComponent<RectTransform>(); textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one; textRect.offsetMin = textRect.offsetMax = Vector2.zero;
            var text = textObject.GetComponent<Text>(); text.font = font; text.text = label; text.fontSize = 28; text.alignment = TextAnchor.MiddleCenter; text.color = Color.white; text.raycastTarget = false;
        }
        private void OnDestroy()
        {
            if (session) session.Changed -= Rebuild;
            pauseAction?.Dispose();
        }
    }
}
