using UnityEngine;
using UnityEngine.InputSystem;
using Unity.XR.CoreUtils;
using UnityEngine.Events;

namespace BirdLife.Flight
{
    [DefaultExecutionOrder(-100)] // Sample before BirdMotor.Update (+100).
    public sealed class QuestFlightInput : MonoBehaviour
    {
        [SerializeField] private BirdMotor motor;
        [SerializeField] private XROrigin origin;
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private UnityEvent restartMissionRequested = new UnityEvent();
        [SerializeField] private MotionWingbeatInput motionWingbeat;
        [SerializeField] private QuestFlightPosture posture;
        [SerializeField, Range(0f, 0.9f)] private float joystickDeadZone = 0.15f;
        [SerializeField, Min(0.01f)] private float joystickSensitivity = 1f;

        private InputActionMap quest;
        private InputAction move, wingbeat, reset, restart;
        private bool wingbeatArmed, resetArmed, restartArmed;
        private bool uiHover;

        private void Awake()
        {
            if (!motor || !origin || !actions)
            {
                Debug.LogError("QuestFlightInput requires the shared motor, existing XR Origin and Flight actions.", this);
                enabled = false;
                return;
            }
            quest = actions.FindActionMap("Quest", true);
            move = quest.FindAction("Move", true);
            wingbeat = quest.FindAction("Wingbeat", true);
            reset = quest.FindAction("Reset", true);
            restart = quest.FindAction("RestartMission", true);
            wingbeat.wantsInitialStateCheck = reset.wantsInitialStateCheck = restart.wantsInitialStateCheck = true;
        }

        private void Update()
        {
            if (quest == null) return;
            if (!origin.gameObject.activeInHierarchy || !Application.isFocused || !motor.isActiveAndEnabled)
            {
                StopInput();
                return;
            }
            if (!quest.enabled)
            {
                quest.Enable();
                motionWingbeat?.ResetHistory();
                posture?.InvalidateCalibration();
                wingbeatArmed = resetArmed = restartArmed = false;
                return; // Initial held input must release before requesting a new action.
            }

            if (!wingbeat.IsPressed()) wingbeatArmed = true;
            if (!reset.IsPressed()) resetArmed = true;
            if (!restart.IsPressed()) restartArmed = true;
            if (restartArmed && restart.WasPressedThisFrame())
            {
                RequestMissionRestart();
                return;
            }
            bool doReset = resetArmed && reset.WasPressedThisFrame();
            bool doWingbeat = !uiHover && wingbeatArmed && wingbeat.WasPressedThisFrame();
            if (doReset)
            {
                wingbeatArmed = resetArmed = restartArmed = false;
                motor.ClearInput();
                motionWingbeat?.ResetHistory();
                posture?.InvalidateCalibration();
                motor.Submit(new FlightCommand(0f, 0f, reset: true));
                return;
            }
            if (doWingbeat)
            {
                wingbeatArmed = false;
                motionWingbeat?.ResetHistory();
            }
            else if (motionWingbeat)
                doWingbeat = motionWingbeat.SampleWingbeat();
            Vector2 axes = move.ReadValue<Vector2>();
            float lean = posture ? posture.SampleSteering() : 0f;
            float glide = posture ? posture.SampleGlide() : 0f;
            if (doWingbeat) { posture?.SuppressGlide(); glide = 0f; }
            motor.Submit(new FlightCommand(SelectSteering(axes.x, lean), axes.y, doWingbeat, glide: glide));
        }

        private float SelectSteering(float joystick, float lean)
        {
            // Both inputs coexist. An active stick overrides lean instead of adding to it.
            return Mathf.Abs(joystick) > joystickDeadZone
                ? Mathf.Sign(joystick) * Mathf.Clamp01((Mathf.Abs(joystick) - joystickDeadZone)
                    / (1f - joystickDeadZone) * joystickSensitivity)
                : lean;
        }

        // UI emits requests through serialized events; input reset hygiene stays at this boundary.
        public void RequestMissionRestart()
        {
            if (!isActiveAndEnabled || !origin || !origin.gameObject.activeInHierarchy || !motor || !motor.isActiveAndEnabled) return;
            wingbeatArmed = resetArmed = restartArmed = false;
            motor.ClearInput();
            motionWingbeat?.ResetHistory();
            posture?.InvalidateCalibration();
            restartMissionRequested.Invoke();
        }

        public void SetUIHover(bool hovering)
        {
            if (uiHover == hovering) return;
            uiHover = hovering;
            wingbeatArmed = false; // UI trigger press cannot also request propulsion or replay on exit.
        }

        private void StopInput()
        {
            if (quest != null && quest.enabled)
            {
                quest.Disable();
                if (motor) motor.ClearInput();
            }
            wingbeatArmed = resetArmed = restartArmed = false;
            uiHover = false;
            motionWingbeat?.ResetHistory();
            posture?.InvalidateCalibration();
        }

        private void OnDisable()
        {
            StopInput();
        }

        private void OnApplicationFocus(bool focused) { if (!focused) StopInput(); }
        private void OnApplicationPause(bool paused) { if (paused) StopInput(); }
    }
}
