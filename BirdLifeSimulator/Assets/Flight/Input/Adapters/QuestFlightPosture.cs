using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;

namespace BirdLife.Flight
{
    // Interprets tracking-local lean and stable arm posture, never movement or propulsion.
    [DefaultExecutionOrder(200)] // After motor and VRViewpoint placement, before rendering.
    public sealed class QuestFlightPosture : MonoBehaviour
    {
        [SerializeField] private VRViewpoint viewpoint;
        [SerializeField] private MotionWingbeatInput motionWingbeat;
        [SerializeField] private InputActionReference simulatorResetAction;
        [SerializeField, Min(0f)] private float leanDeadZone = 0.04f;
        [SerializeField, Min(0.01f)] private float fullLeanDistance = 0.18f;
        [SerializeField, Min(0.01f)] private float sensitivity = 1f;
        [SerializeField, Min(0.01f)] private float response = 8f;
        [SerializeField, Min(0.01f)] private float maximumSampleGap = 0.2f;
        [SerializeField, Min(0.01f)] private float maximumSampleDistance = 0.15f;
        [SerializeField, Min(0.01f)] private float maximumNeutralDistance = 0.35f;
        [Header("First-person visual alignment")]
        [SerializeField] private bool visualAlignmentEnabled = true;
        [SerializeField, Min(0f)] private float maximumVisualOffset = 0.18f;
        [SerializeField, Min(0.01f)] private float visualSmoothing = 12f;
        [Header("Extended-arm glide")]
        [SerializeField, Min(0.01f)] private float enterArmSpan = 0.9f;
        [SerializeField, Min(0.01f)] private float exitArmSpan = 0.75f;
        [SerializeField, Min(0.01f)] private float minimumHandReach = 0.3f;
        [SerializeField] private Vector2 handHeightFromHead = new Vector2(-0.65f, 0.1f);
        [SerializeField, Min(0.01f)] private float maximumHandHeightDifference = 0.2f;
        [SerializeField, Min(0.01f)] private float enterHandSpeed = 0.25f;
        [SerializeField, Min(0.01f)] private float exitHandSpeed = 0.5f;
        [SerializeField, Min(0.01f)] private float armSettleSeconds = 0.35f;

        private readonly List<XRInputSubsystem> subsystems = new List<XRInputSubsystem>();
        private XRHMD calibratedHead;
        private Vector3 neutralPosition, neutralRight, previousPosition;
        private float previousTime, steering;
        public bool IsCalibrated { get; private set; }
        public bool IsGliding { get; private set; }
        private XRController glideLeft, glideRight;
        private Vector3 previousLeft, previousRight;
        private float previousArmTime, stableArmTime, glideSuppressedUntil;
        private bool hasArmSample;
        private Transform birdVisual;
        private Vector3 originalVisualPosition;
        private float visualOffset;
        private int visualFrame = -1;
        private float frameStartOffset, frameBlend;

        private void Awake()
        {
            // The existing prefab has one Visual child; never move the motor or its collider.
            if (viewpoint && viewpoint.Bird) birdVisual = viewpoint.Bird.Find("Visual");
            if (birdVisual) originalVisualPosition = birdVisual.localPosition;
        }

        private void LateUpdate()
        {
            ApplyVisualAlignment();
        }

        // TrackedPoseDriver updates again before rendering. Re-evaluate the target, but
        // reuse this frame's smoothing step rather than integrating it a second time.
        [BeforeRenderOrder(100)]
        private void BeforeRender() => ApplyVisualAlignment();

        private void ApplyVisualAlignment()
        {
            if (!birdVisual || !viewpoint) return;
            if (!visualAlignmentEnabled || !viewpoint.IsFollowingFirstPerson)
            {
                RestoreVisual();
                return;
            }

            float target = 0f;
            if (viewpoint.Origin && viewpoint.Origin.Camera
                && ReadHead(out _, out _, out _)
                && Finite(maximumVisualOffset) && maximumVisualOffset >= 0f)
            {
                // Absolute head-to-anchor error; neither lean calibration nor head rotation
                // defines this frame. Never measure against the already-offset Visual.
                if (birdVisual.parent)
                {
                    Vector3 worldDelta = viewpoint.Origin.Camera.transform.position - viewpoint.ViewAnchorPosition;
                    float lateral = birdVisual.parent.InverseTransformVector(worldDelta).x;
                    if (Finite(lateral)) target = Mathf.Clamp(lateral, -maximumVisualOffset, maximumVisualOffset);
                }
            }
            if (visualFrame != Time.frameCount)
            {
                visualFrame = Time.frameCount;
                frameStartOffset = visualOffset;
                float rate = Finite(visualSmoothing) ? Mathf.Max(0.01f, visualSmoothing) : 12f;
                frameBlend = 1f - Mathf.Exp(-rate * Mathf.Min(Time.unscaledDeltaTime, 0.05f));
            }
            visualOffset = Mathf.Lerp(frameStartOffset, target, frameBlend);
            birdVisual.localPosition = originalVisualPosition + Vector3.right * visualOffset;
        }

        private void RestoreVisual()
        {
            if (birdVisual) birdVisual.localPosition = originalVisualPosition;
            visualOffset = 0f;
            visualFrame = -1;
        }

        private void OnEnable()
        {
            Application.onBeforeRender += BeforeRender;
            InvalidateCalibration();
            if (viewpoint) viewpoint.Recentered += CalibrateNeutral;
            SubsystemManager.GetSubsystems(subsystems);
            foreach (var subsystem in subsystems) subsystem.trackingOriginUpdated += OnOriginUpdated;
            InputSystem.onDeviceChange += OnDeviceChange;
        }

        private void OnDisable()
        {
            Application.onBeforeRender -= BeforeRender;
            RestoreVisual();
            if (viewpoint) viewpoint.Recentered -= CalibrateNeutral;
            foreach (var subsystem in subsystems) subsystem.trackingOriginUpdated -= OnOriginUpdated;
            subsystems.Clear();
            InputSystem.onDeviceChange -= OnDeviceChange;
            InvalidateCalibration();
        }

        // Existing held-X recenter invokes this while the user sits neutral and looks forward.
        public void CalibrateNeutral()
        {
            InvalidateCalibration();
            motionWingbeat?.ResetHistory();
            if (!isActiveAndEnabled || !Application.isFocused || !ValidSettings()
                || !ReadHead(out var head, out var position, out var rotation)) return;
            Vector3 right = Vector3.ProjectOnPlane(rotation * Vector3.right, Vector3.up);
            if (right.sqrMagnitude < 0.1f) return;
            calibratedHead = head;
            neutralPosition = previousPosition = position;
            neutralRight = right.normalized;
            previousTime = Time.unscaledTime;
            IsCalibrated = true;
        }

        public void InvalidateCalibration()
        {
            IsCalibrated = false;
            calibratedHead = null;
            steering = 0f;
            ResetGlide();
        }

        public float SampleSteering()
        {
            if (!isActiveAndEnabled || !Application.isFocused) { InvalidateCalibration(); return 0f; }
            if (!IsCalibrated) return 0f; // Arm posture remains available without lean calibration.
            if (!ValidSettings()
                || (simulatorResetAction && simulatorResetAction.action.IsPressed())
                || !ReadHead(out var head, out var position, out _) || head != calibratedHead)
            { InvalidateCalibration(); return 0f; }
            float now = Time.unscaledTime;
            float dt = now - previousTime;
            if (dt <= 0f) return steering;
            if (dt > maximumSampleGap || (position - previousPosition).magnitude > maximumSampleDistance
                || (position - neutralPosition).magnitude > maximumNeutralDistance)
            { InvalidateCalibration(); return 0f; }
            previousPosition = position;
            previousTime = now;
            return EvaluateLean(position, dt);
        }

        public float SampleGlide()
        {
            float now = Time.unscaledTime;
            if (!isActiveAndEnabled || !Application.isFocused || !ValidGlideSettings()
                || now < glideSuppressedUntil || (simulatorResetAction && simulatorResetAction.action.IsPressed())
                || !ReadHead(out _, out var head, out _)
                || !ReadHand(XRController.leftHand, out var left) || !ReadHand(XRController.rightHand, out var right))
            { ResetGlide(); return 0f; }
            if (!hasArmSample || glideLeft != XRController.leftHand || glideRight != XRController.rightHand)
            {
                ResetGlide(); hasArmSample = true;
                glideLeft = XRController.leftHand; glideRight = XRController.rightHand;
                previousLeft = left; previousRight = right; previousArmTime = now;
                return 0f;
            }
            float dt = now - previousArmTime;
            if (dt <= 0f) return IsGliding ? 1f : 0f;
            float distance = Mathf.Max((left - previousLeft).magnitude, (right - previousRight).magnitude);
            previousLeft = left; previousRight = right; previousArmTime = now;
            if (dt > maximumSampleGap || distance > maximumSampleDistance) { ResetGlide(); return 0f; }
            return EvaluateGlide(head, left, right, distance / dt, dt);
        }

        // Propulsion wins this frame and requires a fresh quiet posture afterwards.
        public void SuppressGlide()
        {
            ResetGlide();
            glideSuppressedUntil = Time.unscaledTime + armSettleSeconds;
        }

        private void ResetGlide()
        {
            IsGliding = hasArmSample = false;
            stableArmTime = 0f;
            glideLeft = glideRight = null;
        }

        private float EvaluateGlide(Vector3 head, Vector3 left, Vector3 right, float speed, float dt)
        {
            Vector3 l = Vector3.ProjectOnPlane(left - head, Vector3.up);
            Vector3 r = Vector3.ProjectOnPlane(right - head, Vector3.up);
            float span = Vector3.ProjectOnPlane(right - left, Vector3.up).magnitude;
            bool extended = span >= (IsGliding ? exitArmSpan : enterArmSpan)
                && l.magnitude >= minimumHandReach && r.magnitude >= minimumHandReach
                && Vector3.Dot(l.normalized, r.normalized) < -0.3f
                && left.y - head.y >= handHeightFromHead.x && left.y - head.y <= handHeightFromHead.y
                && right.y - head.y >= handHeightFromHead.x && right.y - head.y <= handHeightFromHead.y
                && Mathf.Abs(left.y - right.y) <= maximumHandHeightDifference
                && speed <= (IsGliding ? exitHandSpeed : enterHandSpeed);
            if (!extended) { IsGliding = false; stableArmTime = 0f; return 0f; }
            stableArmTime += dt;
            if (stableArmTime >= armSettleSeconds) IsGliding = true;
            return IsGliding ? 1f : 0f;
        }

        private bool ValidGlideSettings() => Finite(enterArmSpan) && Finite(exitArmSpan)
            && exitArmSpan > 0f && enterArmSpan > exitArmSpan
            && Finite(minimumHandReach) && minimumHandReach > 0f
            && Finite(handHeightFromHead.x) && Finite(handHeightFromHead.y) && handHeightFromHead.x < handHeightFromHead.y
            && Finite(maximumHandHeightDifference) && maximumHandHeightDifference > 0f
            && Finite(enterHandSpeed) && Finite(exitHandSpeed) && enterHandSpeed > 0f && exitHandSpeed >= enterHandSpeed
            && Finite(armSettleSeconds) && armSettleSeconds > 0f
            && Finite(maximumSampleGap) && maximumSampleGap > 0f
            && Finite(maximumSampleDistance) && maximumSampleDistance > 0f;

        private static bool ReadHand(XRController hand, out Vector3 position)
        {
            position = default;
            if (hand == null || !hand.added || !hand.enabled || !hand.isTracked.isPressed
                || (hand.trackingState.ReadValue() & (int)InputTrackingState.Position) == 0) return false;
            position = hand.devicePosition.ReadValue();
            return Finite(position.x) && Finite(position.y) && Finite(position.z);
        }

        private float EvaluateLean(Vector3 position, float deltaTime)
        {
            // Rotation is used once at calibration, never in the steering sample.
            // Raw tracking-local position excludes bird movement and XR Origin yaw/translation.
            float lateral = Vector3.Dot(position - neutralPosition, neutralRight);
            if (Mathf.Abs(lateral) <= leanDeadZone) return steering = 0f;
            float target = Mathf.Sign(lateral) * Mathf.Clamp01(
                (Mathf.Abs(lateral) - leanDeadZone) / (fullLeanDistance - leanDeadZone) * sensitivity);
            steering = Mathf.Lerp(steering, target, 1f - Mathf.Exp(-response * Mathf.Min(deltaTime, 0.05f)));
            return steering;
        }

        private bool ValidSettings() => Finite(leanDeadZone) && leanDeadZone >= 0f
            && Finite(fullLeanDistance) && fullLeanDistance > leanDeadZone
            && Finite(sensitivity) && sensitivity > 0f && Finite(response) && response > 0f
            && Finite(maximumSampleGap) && maximumSampleGap > 0f
            && Finite(maximumSampleDistance) && maximumSampleDistance > 0f
            && Finite(maximumNeutralDistance) && maximumNeutralDistance > fullLeanDistance;

        private static bool ReadHead(out XRHMD head, out Vector3 position, out Quaternion rotation)
        {
            head = InputSystem.GetDevice<XRHMD>(); position = default; rotation = Quaternion.identity;
            const InputTrackingState required = InputTrackingState.Position | InputTrackingState.Rotation;
            if (head == null || !head.added || !head.enabled || !head.isTracked.isPressed
                || ((InputTrackingState)head.trackingState.ReadValue() & required) != required) return false;
            position = head.devicePosition.ReadValue(); rotation = head.deviceRotation.ReadValue();
            return Finite(position.x) && Finite(position.y) && Finite(position.z)
                && Finite(rotation.x) && Finite(rotation.y) && Finite(rotation.z) && Finite(rotation.w)
                && Quaternion.Dot(rotation, rotation) > 0.5f;
        }

        private static bool Finite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);
        private void OnOriginUpdated(XRInputSubsystem _) => InvalidateCalibration();
        private void OnDeviceChange(UnityEngine.InputSystem.InputDevice device, InputDeviceChange change)
        {
            if (device == calibratedHead || device is XRHMD) InvalidateCalibration();
            else if (device is XRController) ResetGlide();
        }
        private void OnApplicationFocus(bool focused) { if (!focused) InvalidateCalibration(); }
        private void OnApplicationPause(bool paused) { if (paused) InvalidateCalibration(); }
    }
}
