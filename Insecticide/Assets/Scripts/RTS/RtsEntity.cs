using System;
using UnityEngine;

namespace Insecticide.Rts
{
    [DisallowMultipleComponent]
    public sealed class RtsEntity : MonoBehaviour
    {
        [Header("Ownership")]
        [Tooltip("Player who owns this entity. Leave empty for a neutral entity.")]
        [SerializeField] private RtsPlayer owner;

        [Tooltip("Match registry that tracks this entity while enabled.")]
        [SerializeField] private RtsEntityRegistry registry;

        public RtsPlayer Owner => owner;
        public RtsEntityRegistry Registry => registry;
        public event Action<RtsPlayer> OwnerChanged;

        private void OnEnable()
        {
            if (registry != null)
                registry.Register(this);
        }

        private void OnDisable()
        {
            if (registry != null)
                registry.Unregister(this);
        }

        // Use this on spawn when the owner and registry come from the current match.
        public void Configure(RtsPlayer newOwner, RtsEntityRegistry newRegistry)
        {
            if (registry != newRegistry)
            {
                if (registry != null)
                    registry.Unregister(this);

                registry = newRegistry;
                if (isActiveAndEnabled && registry != null)
                    registry.Register(this);
            }

            SetOwner(newOwner);
        }

        public void SetOwner(RtsPlayer newOwner)
        {
            if (owner == newOwner)
                return;

            owner = newOwner;
            OwnerChanged?.Invoke(owner);
        }
    }
}
