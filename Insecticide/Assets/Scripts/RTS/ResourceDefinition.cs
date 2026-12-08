using UnityEngine;

namespace Insecticide.Rts
{
    [CreateAssetMenu(menuName = "INSECTICIDE/Resource Definition")]
    public sealed class ResourceDefinition : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Name shown to players. Defaults to the asset name.")]
        [SerializeField] private string displayName;

        [Header("Resource Settings")]
        [Tooltip("Optional icon used in resource displays.")]
        [SerializeField] private Sprite icon;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public Sprite Icon => icon;
    }
}
