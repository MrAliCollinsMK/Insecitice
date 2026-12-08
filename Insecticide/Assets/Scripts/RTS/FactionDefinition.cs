using UnityEngine;

namespace Insecticide.Rts
{
    [CreateAssetMenu(menuName = "INSECTICIDE/Faction Definition")]
    public sealed class FactionDefinition : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Name shown to players. Defaults to the asset name.")]
        [SerializeField] private string displayName;

        [Header("Faction Settings")]
        [Tooltip("Colour used for faction visuals.")]
        [SerializeField] private Color colour = Color.white;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public Color Colour => colour;
    }
}
