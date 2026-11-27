using System.Collections.Generic;
using BirdLife.Flight;
using UnityEngine;

namespace BirdLife.Presentation
{
    // Adjusts the model instance only; the tracked camera and compensation parent are untouched.
    [DefaultExecutionOrder(250)]
    public sealed class BirdHeadVisibility : MonoBehaviour
    {
        [SerializeField] private VRViewpoint viewpoint;
        [SerializeField] private Renderer[] firstPersonHidden;
        [SerializeField] private Vector3 firstPersonModelOffset = new Vector3(0f, -0.04f, 0.18f);
        [SerializeField] private Vector3 firstPersonBeakCenter = new Vector3(0f, 0.055f, 0.22f);
        [SerializeField, Range(0.05f, 1f)] private float firstPersonBeakScale = 0.3f;
        private Renderer beak;
        private Renderer[] hidden;
        private bool[] initialVisibility;
        private Vector3 modelPosition, beakPosition, beakScale;
        private bool applied;

        private void Awake()
        {
            modelPosition = transform.localPosition;
            var candidates = new List<Renderer>();
            foreach (var item in GetComponentsInChildren<Renderer>(true))
            {
                if (item.name.StartsWith("04 |")) beak = item;
                if (item.name.StartsWith("01 |") || item.name.StartsWith("02 |") || item.name.StartsWith("03 |") ||
                    item.name.StartsWith("05 |") || item.name.StartsWith("06 |") || item.name.StartsWith("07 |") || item.name.StartsWith("11 |")) candidates.Add(item);
            }
            // Preserve any explicitly configured extra exclusions, except the beak.
            if (firstPersonHidden != null)
                foreach (var item in firstPersonHidden)
                    if (item && item != beak && !candidates.Contains(item)) candidates.Add(item);
            hidden = candidates.ToArray();
            initialVisibility = new bool[hidden.Length];
            for (int i = 0; i < hidden.Length; i++) initialVisibility[i] = hidden[i].enabled;
            if (beak) { beakPosition = beak.transform.localPosition; beakScale = beak.transform.localScale; }
        }
        private void LateUpdate()
        {
            bool desired = viewpoint && viewpoint.isActiveAndEnabled && viewpoint.IsFollowingFirstPerson;
            if (desired == applied) return;
            applied = desired;
            ApplyPresentation();
        }
        private void ApplyPresentation()
        {
            transform.localPosition = modelPosition + (applied ? firstPersonModelOffset : Vector3.zero);
            if (hidden != null)
                for (int i = 0; i < hidden.Length; i++)
                    if (hidden[i]) hidden[i].enabled = !applied && initialVisibility[i];
            if (!beak) return;
            var t = beak.transform;
            t.localPosition = beakPosition;
            t.localScale = applied ? beakScale * firstPersonBeakScale : beakScale;
            if (applied && transform.parent)
                t.position += transform.parent.TransformPoint(firstPersonBeakCenter) - beak.bounds.center;
        }
        private void OnDisable() { applied = false; ApplyPresentation(); }
    }
}
