using UnityEngine;

namespace Insecticide.Rts
{
    [CreateAssetMenu(menuName = "INSECTICIDE/Building Definition")]
    public sealed class BuildingDefinition : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Name shown to players. Defaults to the asset name.")]
        [SerializeField] private string displayName;

        [Header("Building Settings")]
        [Tooltip("Prefab containing the runtime components.")]
        [SerializeField] private GameObject prefab;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public GameObject Prefab => prefab;
    }
}
