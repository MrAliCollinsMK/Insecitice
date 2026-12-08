using UnityEngine;
using UnityEngine.InputSystem;

namespace Insecticide.Rts
{
    [DisallowMultipleComponent]
    public sealed class RtsGroundOrderController : MonoBehaviour
    {
        [Header("Order Input")]
        [Tooltip("Selection whose units receive right-click move and X stop orders.")]
        [SerializeField] private RtsSelectionController selectionController;

        [Tooltip("Camera used to project the pointer onto the terrain.")]
        [SerializeField] private Camera orderCamera;

        [Tooltip("Only colliders on these layers can receive ground move orders.")]
        [SerializeField] private LayerMask groundLayers;

        private void Update()
        {
            if (selectionController == null || !selectionController.isActiveAndEnabled)
                return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.xKey.wasPressedThisFrame)
            {
                foreach (RtsSelectable unit in selectionController.Selection)
                {
                    if (selectionController.CanSelect(unit) && unit.TryGetComponent(out RtsGroundMovement movement))
                        movement.Stop();
                }
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null || orderCamera == null || !mouse.rightButton.wasPressedThisFrame)
                return;

            Vector2 pointer = mouse.position.ReadValue();
            if (!orderCamera.pixelRect.Contains(pointer))
                return;

            Ray ray = orderCamera.ScreenPointToRay(pointer);
            if (!Physics.Raycast(ray, out RaycastHit hit, orderCamera.farClipPlane, groundLayers, QueryTriggerInteraction.Ignore))
                return;

            foreach (RtsSelectable unit in selectionController.Selection)
            {
                if (selectionController.CanSelect(unit) && unit.TryGetComponent(out RtsGroundMovement movement))
                    movement.TryMoveTo(hit.point);
            }
        }
    }
}
