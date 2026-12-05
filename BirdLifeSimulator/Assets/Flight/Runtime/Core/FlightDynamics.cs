using System;
using UnityEngine;

namespace BirdLife.Flight
{
    [Serializable]
    public sealed class FlightTuning
    {
        public float minimumForwardSpeed = 1f;
        public float maximumForwardSpeed = 2.5f;
        public float maximumSpeed = 3f;
        public float gravity = 2f;
        public float upwardImpulse = 2f;
        public float forwardImpulse = 0.5f;
        public float takeoffSpeed = 2.5f;
        public float minimumVerticalSpeed = -3f;
        public float maximumVerticalSpeed = 3f;
        public float wingbeatCooldown = 0.15f;
        public float yawSpeed = 45f;
        public float throttleAcceleration = 1f;
        [Min(0f), Tooltip("Forward walking speed at full directional input, in metres per second.")]
        public float groundSpeed = 0.6f;
        [Range(0.01f, 1f)] public float glideGravityMultiplier = 0.5f;
        [Min(0.01f)] public float glideDescentSpeed = 1.2f;

        public bool IsValid()
        {
            return Finite(minimumForwardSpeed) && Finite(maximumForwardSpeed) && Finite(maximumSpeed)
                && Finite(gravity) && Finite(upwardImpulse) && Finite(forwardImpulse) && Finite(takeoffSpeed)
                && Finite(minimumVerticalSpeed) && Finite(maximumVerticalSpeed) && Finite(wingbeatCooldown)
                && Finite(yawSpeed) && Finite(throttleAcceleration) && Finite(groundSpeed)
                && Finite(glideGravityMultiplier) && glideGravityMultiplier > 0f && glideGravityMultiplier <= 1f
                && Finite(glideDescentSpeed) && glideDescentSpeed > 0f && glideDescentSpeed <= -minimumVerticalSpeed
                && minimumForwardSpeed >= 0f && maximumForwardSpeed >= minimumForwardSpeed
                && maximumSpeed > 0f && maximumForwardSpeed <= maximumSpeed && gravity > 0f
                && upwardImpulse > 0f && forwardImpulse > 0f && takeoffSpeed > 0f
                && minimumVerticalSpeed < 0f && maximumVerticalSpeed > 0f
                && takeoffSpeed <= maximumVerticalSpeed && wingbeatCooldown > 0f
                && yawSpeed > 0f && throttleAcceleration > 0f && groundSpeed >= 0f;
        }

        internal static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }

    // Deterministic motion state; no scene, device, input-map or camera references.
    public sealed class FlightDynamics
    {
        private readonly FlightTuning tuning;
        private float forwardSpeed;
        public Vector3 Velocity { get; private set; }
        public float Heading { get; private set; }
        public bool IsFlying { get; private set; }
        public float Cooldown { get; private set; }
        public int AcceptedWingbeats { get; private set; }

        public FlightDynamics(FlightTuning tuning)
        {
            if (tuning == null || !tuning.IsValid()) throw new ArgumentException("Invalid flight tuning.");
            this.tuning = tuning;
        }

        public void Reset(float heading)
        {
            Heading = Mathf.Repeat(heading, 360f);
            Velocity = Vector3.zero;
            forwardSpeed = Cooldown = 0f;
            AcceptedWingbeats = 0;
            IsFlying = false;
        }

        public void Step(FlightCommand command, float deltaTime, float speedModifier = 1f, float wingModifier = 1f, float climbModifier = 1f)
        {
            if (command.Reset) { Reset(Heading); return; }
            if (deltaTime <= 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime)) return;
            Cooldown = Mathf.Max(0f, Cooldown - deltaTime);
            float vertical = Velocity.y;

            if (command.Activate && Cooldown <= 0f)
            {
                if (!IsFlying)
                {
                    IsFlying = true;
                    forwardSpeed = tuning.minimumForwardSpeed;
                    vertical = tuning.takeoffSpeed;
                }
                else
                {
                    // Wing effectiveness controls the impulse; climb has its own ascent cap.
                    // Avoid multiplying both penalties into a beat and making recovery impossible.
                    vertical += tuning.upwardImpulse * wingModifier;
                    forwardSpeed += tuning.forwardImpulse * wingModifier;
                    AcceptedWingbeats++;
                }
                Cooldown = tuning.wingbeatCooldown;
            }
            Heading = Mathf.Repeat(Heading + command.Steer * tuning.yawSpeed * deltaTime, 360f);
            if (!IsFlying)
            {
                // Reuse throttle as forward walking input; releasing it stops horizontal motion.
                // Gravity still passes through BirdMotor's single CharacterController.Move, including off ledges.
                vertical = Mathf.Clamp(vertical - tuning.gravity * deltaTime,
                    tuning.minimumVerticalSpeed, 0f);
                Velocity = Quaternion.Euler(0f, Heading, 0f) * Vector3.forward
                    * (Mathf.Clamp01(command.Throttle) * tuning.groundSpeed) + Vector3.up * vertical;
                return;
            }

            // Zero speed after an obstacle stays zero until throttle or another impulse requests motion.
            float speedLimit = Mathf.Max(tuning.minimumForwardSpeed, tuning.maximumForwardSpeed * Mathf.Clamp(speedModifier, 0.5f, 1f));
            // Approach a reduced limit over time instead of clipping existing velocity.
            // Neutral modes retain the original immediate impulse cap. In Survival only,
            // reduce an existing overspeed gradually, but never let a new beat raise it further.
            if (speedModifier < 1f && forwardSpeed > speedLimit)
                forwardSpeed = Mathf.MoveTowards(Mathf.Min(forwardSpeed,
                    Mathf.Max(speedLimit, new Vector2(Velocity.x, Velocity.z).magnitude)),
                    speedLimit, tuning.throttleAcceleration * deltaTime);
            else forwardSpeed = Mathf.Clamp(forwardSpeed + command.Throttle * tuning.throttleAcceleration * deltaTime,
                forwardSpeed > 0f ? tuning.minimumForwardSpeed : 0f, speedLimit);
            // Optional device-independent descent support. Never take off, climb or amplify a beat.
            float support = vertical <= 0f && !command.Activate ? command.Glide : 0f;
            float gravity = tuning.gravity * Mathf.Lerp(1f, tuning.glideGravityMultiplier, support);
            float descentLimit = Mathf.Lerp(tuning.minimumVerticalSpeed, -tuning.glideDescentSpeed, support);
            vertical -= gravity * deltaTime;
            float climbLimit = tuning.maximumVerticalSpeed * Mathf.Clamp(climbModifier, 0.5f, 1f);
            // A lower condition cap cannot cut existing ascent in one frame. Gravity
            // brings it down naturally; subsequent beats cannot exceed that envelope.
            float ascentLimit = climbModifier < 1f
                ? Mathf.Min(tuning.maximumVerticalSpeed, Mathf.Max(climbLimit, Velocity.y - gravity * deltaTime))
                : tuning.maximumVerticalSpeed;
            vertical = Mathf.Clamp(vertical, descentLimit, ascentLimit);
            // Apply the speed condition to the total flight limit too: otherwise the
            // vector cap masks wingbeat differences and all conditions still reach 3 m/s.
            float totalLimit = tuning.maximumSpeed * Mathf.Clamp(speedModifier, .5f, 1f);
            float smoothLimit = speedModifier < 1f
                ? Mathf.Max(totalLimit, Velocity.magnitude - tuning.throttleAcceleration * deltaTime)
                : tuning.maximumSpeed;
            Velocity = Vector3.ClampMagnitude(Quaternion.Euler(0f, Heading, 0f) * Vector3.forward * forwardSpeed
                + Vector3.up * vertical, smoothLimit);
            forwardSpeed = new Vector2(Velocity.x, Velocity.z).magnitude;
        }

        public void ClipVelocity(Vector3 normal)
        {
            float inward = Vector3.Dot(Velocity, normal);
            if (inward < 0f) Velocity -= normal * inward;
            forwardSpeed = new Vector2(Velocity.x, Velocity.z).magnitude;
        }

        public void ResolveContacts(CollisionFlags flags, bool wasDescending)
        {
            if ((flags & CollisionFlags.Above) != 0) ClipVelocity(Vector3.down);
            if ((flags & CollisionFlags.Below) != 0 && wasDescending)
            {
                IsFlying = false;
                Velocity = Vector3.zero;
                forwardSpeed = Cooldown = 0f;
            }
        }
    }
}
