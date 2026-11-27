using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System.Collections.Generic;

namespace BirdLife.Gameplay
{
    // Presentation only; the existing world-space text works with XR and non-XR cameras.
    public sealed class MissionFeedback : MonoBehaviour
    {
        [SerializeField] private FoodMission mission;
        [SerializeField] private Text progressText;
        [SerializeField] private Canvas progressCanvas;
        [Header("Compact HUD")]
        [SerializeField] private Transform vrHudAnchor;
        [FormerlySerializedAs("cameraOffset")]
        [SerializeField] private Vector3 vrHudOffset = new Vector3(-0.55f, 0.38f, 1.6f);
        [SerializeField, Min(0f)] private float introductionSeconds = 6f;
        [SerializeField] private string compactCollectingObjective = "Find food";
        [SerializeField] private Material vrTextMaterial;
        [SerializeField] private Button vrObjectiveButton;
        [SerializeField] private Button vrRestartButton;
        [SerializeField] private BaseRaycaster vrRaycaster;
        [SerializeField, Min(0.2f)] private float restartHoverSeconds = 0.6f;
        [SerializeField] private UnityEvent vrRestartRequested = new UnityEvent();
        [SerializeField] private UnityEvent<bool> vrUIHoverChanged = new UnityEvent<bool>();
        [Header("Mission text")]
        [SerializeField] private string missionTitle = "Mission 1 — Find Food";
        [SerializeField, TextArea] private string collectingObjective = "Collect {count} food portions and return to the refuge.";
        [SerializeField] private string returnObjective = "Return to refuge";
        [SerializeField] private string recoveryObjective = "Leave the refuge area, then return on the ground.";
        [SerializeField] private string completedObjective = "Mission Complete!";
        private float introductionUntil;
        private bool showingIntroduction;
        private Camera layoutCamera;
        private bool vrLayout;
        private bool vrPlacementReady;
        private bool menuObscured;
        private Vector3 previousCameraPosition;
        private Material nonVRTextMaterial;
        private readonly Vector3[] panelCorners = new Vector3[4];
        private readonly HashSet<int> uiHoverPointers = new HashSet<int>();
        private readonly Dictionary<int, float> restartHoverPointers = new Dictionary<int, float>();
        private int restartPressedPointer = int.MinValue;

        // Session hides mission presentation without destroying or rewiring its scene objects.
        public void SetPresentationVisible(bool visible)
        {
            if (!visible) ClearUIHover();
            enabled = visible;
            if (progressCanvas) progressCanvas.enabled = visible && !menuObscured;
            if (vrRaycaster) vrRaycaster.enabled = visible && !menuObscured && vrLayout;
        }

        // Pause hides the HUD without restarting its introduction or mission subscription.
        public void SetMenuObscured(bool obscured)
        {
            menuObscured = obscured;
            if (obscured) ClearUIHover();
            if (progressCanvas) progressCanvas.enabled = isActiveAndEnabled && !obscured;
            if (vrRaycaster) vrRaycaster.enabled = isActiveAndEnabled && !obscured && vrLayout;
        }

        private void Awake()
        {
            nonVRTextMaterial = progressText ? progressText.material : null;
            if (!mission || !progressText || !progressCanvas || !vrHudAnchor)
            {
                Debug.LogError("MissionFeedback requires a mission, progress text, canvas and existing VR observation anchor.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (!mission || !progressText) return;
            mission.ProgressChanged += Refresh;
            introductionUntil = Time.unscaledTime + introductionSeconds;
            layoutCamera = null;
            vrPlacementReady = false;
            Refresh();
        }

        private void OnDisable()
        {
            if (mission) mission.ProgressChanged -= Refresh;
            ClearUIHover();
        }

        private void Refresh()
        {
            // The existing state notification also signals restart at 0 portions.
            if (mission.State == FoodMission.MissionState.Collecting && mission.CollectedCount == 0)
                introductionUntil = Time.unscaledTime + introductionSeconds;
            else introductionUntil = 0f;
            UpdateText();
        }

        private void UpdateText()
        {
            string progress = $"{mission.CollectedCount}/{mission.RequiredFoodCount}";
            showingIntroduction = mission.State != FoodMission.MissionState.Completed
                && Time.unscaledTime < introductionUntil;
            if (showingIntroduction)
                progressText.text = $"{missionTitle}\n{collectingObjective.Replace("{count}", mission.RequiredFoodCount.ToString())}\n"
                    + (mission.State == FoodMission.MissionState.ReturnToRefuge ? returnObjective + "\n" : string.Empty) + progress;
            else if (mission.State == FoodMission.MissionState.Completed)
                progressText.text = $"{completedObjective}\n{progress}";
            else if (mission.State == FoodMission.MissionState.ReturnToRefuge)
                progressText.text = $"{returnObjective}  {progress}" + (mission.ReturnRequiresReentry ? "\n" + recoveryObjective : string.Empty);
            else progressText.text = $"{compactCollectingObjective}  {progress}";
            UpdateVRControls();
        }

        public void ShowObjective()
        {
            if (!vrLayout || mission.State == FoodMission.MissionState.Completed) return;
            introductionUntil = Time.unscaledTime + introductionSeconds;
            UpdateText();
        }

        public void OnVRUIEnter(BaseEventData data)
        {
            if (!vrLayout || !(data is PointerEventData pointer)) return;
            if (uiHoverPointers.Add(pointer.pointerId)) vrUIHoverChanged.Invoke(true);
        }

        public void OnVRUIExit(BaseEventData data)
        {
            if (!(data is PointerEventData pointer)) return;
            uiHoverPointers.Remove(pointer.pointerId);
            if (uiHoverPointers.Count == 0) vrUIHoverChanged.Invoke(false);
        }

        public void BeginRestartHover(BaseEventData data)
        {
            OnVRUIEnter(data);
            if (!vrLayout || !(data is PointerEventData pointer)) return;
            if (!restartHoverPointers.ContainsKey(pointer.pointerId))
                restartHoverPointers.Add(pointer.pointerId, Time.unscaledTime + restartHoverSeconds);
        }

        public void EndRestartHover(BaseEventData data)
        {
            OnVRUIExit(data);
            if (!(data is PointerEventData pointer)) return;
            restartHoverPointers.Remove(pointer.pointerId);
            if (restartPressedPointer == pointer.pointerId) restartPressedPointer = int.MinValue;
        }

        public void BeginRestartPress(BaseEventData data)
        {
            restartPressedPointer = int.MinValue;
            if (data is PointerEventData pointer && pointer.button == PointerEventData.InputButton.Left
                && vrLayout && mission.State == FoodMission.MissionState.Completed
                && restartHoverPointers.TryGetValue(pointer.pointerId, out float readyAt) && Time.unscaledTime >= readyAt
                && vrRestartButton && vrRestartButton.interactable)
                restartPressedPointer = pointer.pointerId;
        }

        public void RestartFromVRButton()
        {
            if (!vrLayout || mission.State != FoodMission.MissionState.Completed
                || !restartHoverPointers.ContainsKey(restartPressedPointer)) return;
            restartPressedPointer = int.MinValue;
            vrRestartRequested.Invoke();
        }

        private void ClearUIHover()
        {
            bool hadHover = uiHoverPointers.Count != 0;
            uiHoverPointers.Clear(); restartHoverPointers.Clear(); restartPressedPointer = int.MinValue;
            if (hadHover) vrUIHoverChanged.Invoke(false);
        }

        private bool HasReadyRestartPointer()
        {
            foreach (float readyAt in restartHoverPointers.Values)
                if (Time.unscaledTime >= readyAt) return true;
            return false;
        }

        private void UpdateVRControls()
        {
            bool completed = mission.State == FoodMission.MissionState.Completed;
            bool showRestart = vrLayout && completed;
            bool showObjective = vrLayout && !completed;
            if ((vrRestartButton && vrRestartButton.gameObject.activeSelf != showRestart)
                || (vrObjectiveButton && vrObjectiveButton.gameObject.activeSelf != showObjective)) ClearUIHover();
            if (vrRestartButton) vrRestartButton.gameObject.SetActive(showRestart);
            if (vrObjectiveButton) vrObjectiveButton.gameObject.SetActive(showObjective);
            if (!vrLayout) return;
            // Fit all lines at the larger VR font. Non-XR dimensions remain untouched.
            var panel = (RectTransform)progressCanvas.transform;
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 560f);
            var textRect = progressText.rectTransform;
            textRect.anchorMin = new Vector2(0f, 1f); textRect.anchorMax = Vector2.one;
            textRect.pivot = new Vector2(0f, 1f); textRect.anchoredPosition = Vector2.zero;
            float height = Mathf.Max(48f, Mathf.Ceil(progressText.preferredHeight) + 12f);
            textRect.sizeDelta = new Vector2(0f, height);
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height + 74f);
        }

        private void LateUpdate()
        {
            var camera = Camera.main;
            if (showingIntroduction && Time.unscaledTime >= introductionUntil) UpdateText();
            if (!camera || !progressCanvas) return;
            bool useVR = camera.GetComponentInParent<Unity.XR.CoreUtils.XROrigin>() != null;
            if (layoutCamera != camera || useVR != vrLayout)
            {
                layoutCamera = camera;
                vrLayout = useVR;
                ConfigureLayout();
            }
            if (vrLayout) PlaceVRPanel(camera);
            if (vrRestartButton) vrRestartButton.interactable = vrLayout
                && mission.State == FoodMission.MissionState.Completed && HasReadyRestartPointer();
        }

        private void PlaceVRPanel(Camera camera)
        {
            var panel = progressCanvas.transform;
            if (vrPlacementReady) panel.position += camera.transform.position - previousCameraPosition;
            // Keep a world orientation within a viewing region, rather than locking rotation to HMD.
            // Reposition only when panel corners leave that region (also handles view/recovery changes).
            bool visible = vrPlacementReady;
            ((RectTransform)panel).GetWorldCorners(panelCorners);
            foreach (var corner in panelCorners)
            {
                Vector3 viewport = camera.WorldToViewportPoint(corner);
                if (viewport.z <= camera.nearClipPlane || viewport.z >= camera.farClipPlane
                    || viewport.x < 0.05f || viewport.x > 0.95f || viewport.y < 0.08f || viewport.y > 0.92f)
                    visible = false;
            }
            if (!visible)
                panel.SetPositionAndRotation(camera.transform.TransformPoint(vrHudOffset), camera.transform.rotation);
            previousCameraPosition = camera.transform.position;
            vrPlacementReady = true;
        }

        private void ConfigureLayout()
        {
            var panel = (RectTransform)progressCanvas.transform;
            var textRect = progressText.rectTransform;
            textRect.localRotation = Quaternion.identity;
            progressCanvas.renderMode = vrLayout ? RenderMode.WorldSpace : RenderMode.ScreenSpaceOverlay;
            progressCanvas.worldCamera = vrLayout ? layoutCamera : null;
            if (vrRaycaster) vrRaycaster.enabled = vrLayout && !menuObscured;
            progressText.material = vrLayout && vrTextMaterial ? vrTextMaterial : nonVRTextMaterial;
            vrPlacementReady = false;
            progressText.alignment = TextAnchor.UpperLeft;
            progressText.fontSize = vrLayout ? 32 : 20;
            if (vrLayout)
            {
                panel.sizeDelta = new Vector2(560f, 180f);
                panel.localScale = Vector3.one * 0.0012f;
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.pivot = new Vector2(0f, 1f);
                textRect.offsetMin = textRect.offsetMax = Vector2.zero;
            }
            else
            {
                panel.rotation = Quaternion.identity;
                panel.localScale = Vector3.one;
                textRect.anchorMin = textRect.anchorMax = new Vector2(0f, 1f);
                textRect.pivot = new Vector2(0f, 1f);
                textRect.anchoredPosition = new Vector2(24f, -24f);
                textRect.sizeDelta = new Vector2(460f, 180f);
            }
            UpdateVRControls();
        }
    }
}
