using UnityEngine;

namespace Insecticide.Rts
{
    [CreateAssetMenu(menuName = "INSECTICIDE/Unit Definition")]
    public sealed class UnitDefinition : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Name shown to players. Defaults to the asset name.")]
        [SerializeField] private string displayName;

        [Header("Unit Settings")]
        [Tooltip("Prefab containing the runtime components.")]
        [SerializeField] private GameObject prefab;

        [Tooltip("Optional weapon equipped by this unit.")]
        [SerializeField] private WeaponDefinition weapon;
        public WeaponDefinition Weapon => weapon;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public GameObject Prefab => prefab;
    }
}
