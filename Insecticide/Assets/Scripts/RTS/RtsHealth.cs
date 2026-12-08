using UnityEngine;
using UnityEngine.Events;

namespace Insecticide.Rts
{
    [DisallowMultipleComponent]
    public sealed class RtsHealth : MonoBehaviour
    {
        [Header("Health")]
        [Tooltip("Health when the object first spawns and the maximum it can heal to.")]
        [Min(1f), SerializeField] private float maximumHealth = 100f;

        [Header("Flat Armour")]
        [Tooltip("Amount subtracted from each physical hit.")]
        [Min(0f), SerializeField] private float physicalArmour;

        [Tooltip("Amount subtracted from each chemical hit.")]
        [Min(0f), SerializeField] private float chemicalArmour;

        [Header("Events")]
        [Tooltip("Receives the new current health after damage or healing.")]
        [SerializeField] private UnityEvent<float> healthChanged = new UnityEvent<float>();

        [Tooltip("Fires once when health reaches zero. Connect death effects here.")]
        [SerializeField] private UnityEvent died = new UnityEvent();

        public float MaximumHealth => maximumHealth;
        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }
        public UnityEvent<float> HealthChanged => healthChanged;
        public UnityEvent Died => died;

        private void Awake()
        {
            CurrentHealth = maximumHealth;
        }

        // Returns the health actually lost so callers can display the result.
        public float ApplyDamage(float amount, DamageType type)
        {
            if (IsDead || amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount))
                return 0f;

            float armour = 0f;
            switch (type)
            {
                case DamageType.Physical:
                    armour = physicalArmour;
                    break;
                case DamageType.Chemical:
                    armour = chemicalArmour;
                    break;
                case DamageType.True:
                    break;
                default:
                    return 0f;
            }

            float lostHealth = Mathf.Min(CurrentHealth, Mathf.Max(0f, amount - armour));
            if (lostHealth <= 0f)
                return 0f;

            CurrentHealth -= lostHealth;
            bool lethalHit = CurrentHealth <= 0f;
            IsDead = lethalHit;
            healthChanged.Invoke(CurrentHealth);
            if (lethalHit)
                died.Invoke();

            return lostHealth;
        }

        public float Heal(float amount)
        {
            if (IsDead || amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount))
                return 0f;

            float previousHealth = CurrentHealth;
            CurrentHealth = Mathf.Min(CurrentHealth + amount, maximumHealth);
            float restoredHealth = CurrentHealth - previousHealth;
            if (restoredHealth > 0f)
                healthChanged.Invoke(CurrentHealth);
            return restoredHealth;
        }
    }
}
