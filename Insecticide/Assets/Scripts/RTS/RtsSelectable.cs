using UnityEngine;

namespace Insecticide.Rts
{
    [DisallowMultipleComponent, RequireComponent(typeof(RtsEntity))]
    public sealed class RtsSelectable : MonoBehaviour
    {
        [Header("Selection Indicator")]
        [Tooltip("Child object shown while selected. Use a ring or other visible marker without a collider.")]
        [SerializeField] private GameObject indicator;

        [Tooltip("Optional point tested against the drag box. Defaults to the unit origin.")]
        [SerializeField] private Transform selectionPoint;

        public Vector3 SelectionPosition => selectionPoint != null ? selectionPoint.position : transform.position;

        private void Awake() => SetSelected(false);
        private void OnDisable() => SetSelected(false);

        internal void SetSelected(bool selected)
        {
            // The indicator must be a child so hiding it cannot disable the unit.
            if (indicator != null && indicator != gameObject && indicator.transform.IsChildOf(transform))
                indicator.SetActive(selected);
        }
    }
}
