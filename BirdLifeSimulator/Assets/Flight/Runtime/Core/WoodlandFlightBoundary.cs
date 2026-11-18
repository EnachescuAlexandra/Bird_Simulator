using UnityEngine;

namespace BirdLife.Flight
{
    // Shared movement constraint. Never changes heading, tracked pose, input or scene objects.
    public static class WoodlandFlightBoundary
    {
        public static bool IsValid(Bounds bounds, float radius, float width, float ceilingWidth, float capsuleRadius)
        {
            return FlightTuning.Finite(radius) && FlightTuning.Finite(width) && FlightTuning.Finite(ceilingWidth)
                && radius > capsuleRadius && radius <= Mathf.Min(bounds.extents.x, bounds.extents.z)
                && width > 0f && width < radius - capsuleRadius && ceilingWidth > 0f && ceilingWidth < bounds.size.y;
        }

        public static Vector3 Soften(Bounds capsule, Bounds bounds, Vector3 displacement,
            float radius, float width, float ceilingWidth)
        {
            Vector2 offset = new Vector2(capsule.center.x - bounds.center.x, capsule.center.z - bounds.center.z);
            float distance = offset.magnitude;
            float limit = radius - Mathf.Max(capsule.extents.x, capsule.extents.z);
            if (distance > 0f)
            {
                Vector2 normal = offset / distance;
                float outward = Vector2.Dot(new Vector2(displacement.x, displacement.z), normal);
                // Remove only outward motion progressively; steering, tangent and inward motion stay available.
                float weight = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(limit - width, limit, distance));
                if (outward > 0f)
                {
                    displacement.x -= normal.x * outward * weight;
                    displacement.z -= normal.y * outward * weight;
                }
            }
            if (displacement.y > 0f)
            {
                float top = bounds.max.y - capsule.extents.y;
                displacement.y *= 1f - Mathf.SmoothStep(0f, 1f,
                    Mathf.InverseLerp(top - ceilingWidth, top, capsule.center.y));
            }
            return displacement;
        }

        public static Vector3 Contain(Vector3 target, Bounds capsule, Bounds bounds, float radius)
        {
            float limit = radius - Mathf.Max(capsule.extents.x, capsule.extents.z);
            Vector2 offset = new Vector2(target.x - bounds.center.x, target.z - bounds.center.z);
            offset = Vector2.ClampMagnitude(offset, limit);
            target.x = bounds.center.x + offset.x;
            target.z = bounds.center.z + offset.y;
            return target;
        }
    }
}
