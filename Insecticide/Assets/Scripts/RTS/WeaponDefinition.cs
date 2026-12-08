using UnityEngine;

namespace Insecticide.Rts
{
    [CreateAssetMenu(menuName = "INSECTICIDE/Weapon Definition")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Name shown to players. Defaults to the asset name.")]
        [SerializeField] private string displayName;

        [Header("Weapon Settings")]
        [Tooltip("Base damage per hit.")]
        [Min(0f), SerializeField] private float damage = 10f;

        [Tooltip("Controls which armour value reduces this weapon's damage.")]
        [SerializeField] private DamageType damageType = DamageType.Physical;

        [Tooltip("Maximum reach in world units.")]
        [Min(0f), SerializeField] private float range = 5f;

        [Tooltip("Seconds between attacks.")]
        [Min(0f), SerializeField] private float cooldown = 1f;

        public float Range => range;
        public float Cooldown => cooldown;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public float Damage => damage;
        public DamageType DamageType => damageType;
    }
}
