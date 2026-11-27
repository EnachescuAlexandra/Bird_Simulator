using BirdLife.Flight;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace BirdLife.Gameplay
{
    // Presentation follows the existing visual root; it never changes collection or placement rules.
    public sealed class FoodPresentation : MonoBehaviour
    {
        [SerializeField] private FoodCollectible collectible;
        [SerializeField] private Animator wormAnimator;
        [SerializeField] private AnimationClip wormAnimation;
        [SerializeField] private Renderer[] wormRenderers;
        [SerializeField] private Transform groundIndicator;
        [SerializeField] private Renderer groundRenderer;
        [Header("Ground indicator")]
        [SerializeField, Min(0.01f)] private float groundIndicatorSize = 0.42f;
        [SerializeField] private Color groundColor = new Color(0.82f, 0.76f, 0.60f, 1f);
        [SerializeField, Min(0.001f)] private float groundOffset = 0.008f;
        private TerrainCollider terrain;
        private MaterialPropertyBlock block;
        private PlayableGraph graph;
        private AnimationClipPlayable clipPlayable;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private void OnEnable()
        {
            if (block == null) block = new MaterialPropertyBlock();
            if (!terrain) terrain = FindFirstObjectByType<TerrainCollider>();
            if (wormAnimator && wormAnimation)
            {
                graph = PlayableGraph.Create("EarthwormAnimation");
                graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
                clipPlayable = AnimationClipPlayable.Create(graph, wormAnimation);
                var output = AnimationPlayableOutput.Create(graph, "Earthworm", wormAnimator);
                output.SetSourcePlayable(clipPlayable); graph.Play();
            }
        }
        private void LateUpdate()
        {
            if (graph.IsValid() && wormAnimation && wormAnimation.length > 0f && clipPlayable.GetTime() >= wormAnimation.length)
                clipPlayable.SetTime(clipPlayable.GetTime() % wormAnimation.length);
            if (!collectible) return;
            bool active = collectible.isActiveAndEnabled && collectible.Available && !collectible.IsCollected;
            if (wormRenderers != null) foreach (var r in wormRenderers) if (r) r.enabled = active;
            if (groundRenderer) { groundRenderer.enabled = active; Tint(groundRenderer, groundColor); }
            if (groundIndicator)
            {
                var point = collectible.InteractionPosition;
                var normal = Vector3.up;
                if (terrain && terrain.Raycast(new Ray(point + Vector3.up, Vector3.down), out var hit, 2f))
                { point = hit.point; normal = hit.normal; }
                groundIndicator.rotation = Quaternion.FromToRotation(Vector3.up, normal);
                Place(groundIndicator, point + normal * groundOffset, new Vector3(groundIndicatorSize, 0.0015f, groundIndicatorSize));
            }
        }
        private void Place(Transform item, Vector3 worldPosition, Vector3 worldSize)
        {
            item.position = worldPosition;
            var p = item.parent.lossyScale;
            item.localScale = new Vector3(worldSize.x / Mathf.Max(0.00001f, Mathf.Abs(p.x)),
                worldSize.y / Mathf.Max(0.00001f, Mathf.Abs(p.y)), worldSize.z / Mathf.Max(0.00001f, Mathf.Abs(p.z)));
        }
        private void Tint(Renderer target, Color color)
        {
            target.GetPropertyBlock(block); block.SetColor(BaseColor, color); block.SetColor(ColorId, color); target.SetPropertyBlock(block);
        }
        private void OnDisable() { if (graph.IsValid()) graph.Destroy(); }
    }
}
