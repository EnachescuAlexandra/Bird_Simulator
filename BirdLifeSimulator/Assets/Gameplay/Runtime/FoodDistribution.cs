using System;
using System.Collections.Generic;
using UnityEngine;

namespace BirdLife.Gameplay
{
    // Placement has no input, UI or flight-rule ownership. Boundary values are checked by the installer.
    public sealed class FoodDistribution : MonoBehaviour
    {
        [SerializeField] private FoodSpawnPoint[] points;
        [SerializeField] private FoodCollectible[] portions;
        [SerializeField] private CharacterController birdCapsule;
        [SerializeField] private TerrainCollider ground;
        [SerializeField] private Bounds flightBounds;
        [SerializeField] private bool circularBoundary;
        [SerializeField] private float boundaryRadius;
        [SerializeField, Min(0f), Tooltip("Inset from the hard boundary for feeding access. Include the motor's soft boundary width and an approach margin.")]
        private float boundaryApproachInset;
        [SerializeField, Min(0f)] private float minimumSeparation = 3f;
        [SerializeField, Min(1)] private int minimumAvailable = 5;
        [SerializeField, Min(1)] private int maximumAvailable = 7;
        [SerializeField] private bool useFixedSeed;
        [SerializeField] private int seed = 12345;
        [SerializeField, Min(0f)] private float groundTolerance = 0.4f;
        [SerializeField, Range(0f, 60f)] private float maxGroundSlope = 30f;
        private int[] previous;
        private Vector3[] fallback;
        private System.Random random;
        private readonly Collider[] overlaps = new Collider[64];

        private void Awake()
        {
            random = new System.Random(useFixedSeed ? seed : Environment.TickCount);
            if (portions != null && portions.Length >= 3)
            {
                fallback = new Vector3[3];
                for (int i = 0; i < 3; i++) if (portions[i]) fallback[i] = portions[i].transform.position;
            }
        }

        // Verify a prospective position, using existing terrain/colliders and the bird capsule.
        public bool TryValidate(Vector3 position, out Vector3 grounded)
        {
            grounded = position;
            if (!ground || !birdCapsule || !Finite(position) || !Finite(flightBounds.center) || !Finite(flightBounds.size)
                || groundTolerance < 0f || float.IsNaN(groundTolerance) || float.IsInfinity(groundTolerance)
                || flightBounds.size.x <= 0f || flightBounds.size.y <= 0f || flightBounds.size.z <= 0f
                || (circularBoundary && (boundaryRadius <= 0f || float.IsNaN(boundaryRadius) || float.IsInfinity(boundaryRadius)))) return false;
            var ray = new Ray(position + Vector3.up * (groundTolerance + 0.2f), Vector3.down);
            if (!ground.Raycast(ray, out var hit, 2f * groundTolerance + 0.4f)
                || Vector3.Angle(hit.normal, Vector3.up) > maxGroundSlope) return false;
            grounded = hit.point;
            float radius = birdCapsule.radius;
            var center = grounded + birdCapsule.center + Vector3.up * (birdCapsule.skinWidth + 0.02f);
            var extents = new Vector3(radius, birdCapsule.height * 0.5f, radius);
            if (!flightBounds.Contains(center - extents) || !flightBounds.Contains(center + extents)) return false;
            if (circularBoundary && new Vector2(center.x - flightBounds.center.x, center.z - flightBounds.center.z).magnitude + radius > boundaryRadius - boundaryApproachInset) return false;
            float half = Mathf.Max(0f, birdCapsule.height * 0.5f - radius);
            int count = Physics.OverlapCapsuleNonAlloc(center - Vector3.up * half, center + Vector3.up * half,
                radius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            if (count >= overlaps.Length) return false; // Never accept a truncated collision result.
            for (int i = 0; i < count; i++)
            {
                var c = overlaps[i];
                if (!c || c == ground || c == birdCapsule || c.transform.IsChildOf(birdCapsule.transform)) continue;
                bool food = false;
                if (portions != null) foreach (var portion in portions)
                    if (portion && c.transform.IsChildOf(portion.transform)) { food = true; break; }
                if (!food) return false;
            }
            return true;
        }

        public bool TryPrepare(int requiredCount, out Vector3[] positions, out int[] ids)
        {
            positions = null; ids = null;
            if (!birdCapsule || !ground || portions == null || requiredCount < 1 || portions.Length < requiredCount
                || minimumAvailable < requiredCount || maximumAvailable < minimumAvailable || maximumAvailable > portions.Length) return false;
            var distinctPortions = new HashSet<FoodCollectible>();
            foreach (var portion in portions) if (!portion || !distinctPortions.Add(portion)) return false;
            Physics.SyncTransforms();
            var candidates = new List<FoodSpawnSelection.Candidate>();
            var validPositions = new Dictionary<int, Vector3>();
            for (int i = 0; points != null && i < points.Length; i++)
            {
                if (!points[i] || !points[i].EligibleInNormalWoodland || !TryValidate(points[i].transform.position, out var p)) continue;
                candidates.Add(new FoodSpawnSelection.Candidate(i, p.x, p.z)); validPositions.Add(i, p);
            }
            if (random == null) random = new System.Random(useFixedSeed ? seed : Environment.TickCount);
            int desired = random.Next(minimumAvailable, maximumAvailable + 1);
            // If fewer points are usable, reduce availability only as a safe fallback, never below the mission target.
            for (int count = Mathf.Min(desired, candidates.Count); count >= requiredCount; count--)
            {
                if (!FoodSpawnSelection.TrySelectCount(candidates, count, minimumSeparation, random.Next(), previous, out ids)) continue;
                positions = new Vector3[count];
                for (int i = 0; i < count; i++) positions[i] = validPositions[ids[i]];
                return true;
            }
            // Only use historical anchors if all three still pass exactly the same safety checks.
            if (fallback == null || requiredCount > fallback.Length) return false;
            var original = new List<FoodSpawnSelection.Candidate>(); var validated = new Vector3[3];
            for (int i = 0; i < 3; i++)
            {
                if (!TryValidate(fallback[i], out validated[i])) return false;
                original.Add(new FoodSpawnSelection.Candidate(i, validated[i].x, validated[i].z));
            }
            if (!FoodSpawnSelection.TrySelect(original, minimumSeparation, 0, null, out _)) return false;
            positions = validated; ids = null; return true;
        }
        public void Apply(Vector3[] positions, int[] ids)
        {
            if (positions == null || positions.Length > portions.Length) throw new ArgumentException("Invalid validated positions.");
            for (int i = 0; i < portions.Length; i++)
            {
                portions[i].SetAvailable(i < positions.Length);
                if (i < positions.Length) portions[i].SetInteractionPosition(positions[i]);
            }
            previous = ids == null ? null : (int[])ids.Clone();
        }
        // Respawn only one consumed portion; retain every other portion's position.
        public bool TryRespawnPosition(FoodCollectible consumed, float playerExclusionDistance, out Vector3 position)
        {
            position = default;
            if (!consumed || !birdCapsule || points == null || portions == null) return false;
            Physics.SyncTransforms();
            var alternatives = new List<Vector3>(); var previousLocation = new List<Vector3>();
            foreach (var point in points)
            {
                if (!point || !point.EligibleInNormalWoodland || !TryValidate(point.transform.position, out var candidate)) continue;
                Vector3 toPoint = candidate - birdCapsule.transform.position; toPoint.y = 0f;
                Vector3 forward = birdCapsule.transform.forward; forward.y = 0f;
                if (toPoint.magnitude < playerExclusionDistance && Vector3.Dot(toPoint.normalized, forward.normalized) > 0.3f) continue;
                bool occupied = false;
                foreach (var other in portions)
                    if (other && other != consumed && other.Available && !other.IsCollected)
                    {
                        Vector3 delta = candidate - other.InteractionPosition; delta.y = 0f;
                        if (delta.sqrMagnitude < minimumSeparation * minimumSeparation) { occupied = true; break; }
                    }
                if (occupied) continue;
                Vector3 old = candidate - consumed.InteractionPosition; old.y = 0f;
                (old.sqrMagnitude < 0.01f ? previousLocation : alternatives).Add(candidate);
            }
            var choices = alternatives.Count > 0 ? alternatives : previousLocation;
            if (choices.Count == 0) return false;
            if (random == null) random = new System.Random(useFixedSeed ? seed : Environment.TickCount);
            position = choices[random.Next(choices.Count)]; return true;
        }
        private static bool Finite(Vector3 v) => !float.IsNaN(v.x) && !float.IsInfinity(v.x)
            && !float.IsNaN(v.y) && !float.IsInfinity(v.y) && !float.IsNaN(v.z) && !float.IsInfinity(v.z);
    }
}
