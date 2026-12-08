using System.Collections.Generic;
using UnityEngine;

namespace Insecticide.Rts
{
    [DisallowMultipleComponent]
    public sealed class RtsEntityRegistry : MonoBehaviour
    {
        // An explicit match registry keeps test scenes and separate matches independent.
        private readonly List<RtsEntity> entities = new List<RtsEntity>();

        public IReadOnlyList<RtsEntity> Entities => entities;

        internal void Register(RtsEntity entity)
        {
            if (!entities.Contains(entity))
                entities.Add(entity);
        }

        internal void Unregister(RtsEntity entity)
        {
            entities.Remove(entity);
        }
    }
}
