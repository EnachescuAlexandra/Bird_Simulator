using UnityEngine;

namespace BirdLife.Gameplay
{
    // Authoring marker only. Scene validation and mission integration are separate.
    public sealed class FoodSpawnPoint : MonoBehaviour
    {
        [SerializeField] private bool eligibleInNormalWoodland = true;
        public bool EligibleInNormalWoodland => eligibleInNormalWoodland && isActiveAndEnabled;
        private void OnDrawGizmos()
        {
            Gizmos.color = eligibleInNormalWoodland ? Color.yellow : Color.gray;
            Gizmos.DrawWireSphere(transform.position, 0.25f);
        }
    }
}
