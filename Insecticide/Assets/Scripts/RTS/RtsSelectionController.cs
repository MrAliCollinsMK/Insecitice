using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Insecticide.Rts
{
    [DisallowMultipleComponent]
    public sealed class RtsSelectionController : MonoBehaviour
    {
        [Header("Match References")]
        [Tooltip("Camera used to pick units and project them onto the drag box.")]
        [SerializeField] private Camera selectionCamera;

        [Tooltip("Only units owned by this player can be selected.")]
        [SerializeField] private RtsPlayer localPlayer;

        [Tooltip("Registry that contains the selectable units in this match.")]
        [SerializeField] private RtsEntityRegistry registry;

        [Header("Mouse Selection")]
        [Tooltip("Layers hit by a click, including geometry that should block clicks.")]
        [SerializeField] private LayerMask clickLayers = ~0;

        [Tooltip("Minimum drag distance in screen pixels.")]
        [Min(1f), SerializeField] private float dragThreshold = 8f;

        [Tooltip("Fill colour of the drag rectangle.")]
        [SerializeField] private Color dragColour = new Color(0.25f, 0.8f, 1f, 0.28f);

        private readonly List<RtsSelectable> selection = new List<RtsSelectable>();
        private bool trackingPress;
        private Vector2 pressPosition;
        private Vector2 pointerPosition;

        public IReadOnlyList<RtsSelectable> Selection => selection;

        private void Update()
        {
            RemoveUnavailableUnits();

            Mouse mouse = Mouse.current;
            if (mouse == null || selectionCamera == null || localPlayer == null || registry == null)
            {
                trackingPress = false;
                return;
            }

            pointerPosition = mouse.position.ReadValue();
            if (mouse.leftButton.wasPressedThisFrame)
            {
                trackingPress = selectionCamera.pixelRect.Contains(pointerPosition);
                pressPosition = pointerPosition;
            }

            if (!trackingPress || mouse.leftButton.isPressed)
                return;

            trackingPress = false;
            if (!mouse.leftButton.wasReleasedThisFrame)
                return;

            Keyboard keyboard = Keyboard.current;
            bool additive = keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);

            if (!additive)
                ClearSelection();

            if (IsDrag())
                SelectBox(DragRectangle());
            else
                SelectClick(additive);
        }

        private void OnDisable()
        {
            trackingPress = false;
            ClearSelection();
        }

        private void SelectClick(bool toggle)
        {
            Ray ray = selectionCamera.ScreenPointToRay(pointerPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, selectionCamera.farClipPlane, clickLayers, QueryTriggerInteraction.Collide))
                return;

            RtsSelectable unit = hit.collider.GetComponentInParent<RtsSelectable>();
            if (!CanSelect(unit))
                return;

            if (toggle && selection.Remove(unit))
                unit.SetSelected(false);
            else
                AddToSelection(unit);
        }

        private void SelectBox(Rect rectangle)
        {
            foreach (RtsEntity entity in registry.Entities)
            {
                if (entity == null || entity.Owner != localPlayer || !entity.TryGetComponent(out RtsSelectable unit))
                    continue;

                Vector3 screen = selectionCamera.WorldToScreenPoint(unit.SelectionPosition);
                if (screen.z >= selectionCamera.nearClipPlane && screen.z <= selectionCamera.farClipPlane &&
                    selectionCamera.pixelRect.Contains(screen) && rectangle.Contains(screen) && CanSelect(unit))
                    AddToSelection(unit);
            }
        }

        internal bool CanSelect(RtsSelectable unit)
        {
            if (unit == null || !unit.isActiveAndEnabled || localPlayer == null || registry == null)
                return false;

            RtsEntity entity = unit.GetComponent<RtsEntity>();
            if (!entity.isActiveAndEnabled || entity.Owner != localPlayer || entity.Registry != registry)
                return false;

            return !unit.TryGetComponent(out RtsHealth health) || !health.IsDead;
        }

        private void AddToSelection(RtsSelectable unit)
        {
            if (selection.Contains(unit))
                return;

            selection.Add(unit);
            unit.SetSelected(true);
        }

        public void ClearSelection()
        {
            foreach (RtsSelectable unit in selection)
            {
                if (unit != null)
                    unit.SetSelected(false);
            }
            selection.Clear();
        }

        private void RemoveUnavailableUnits()
        {
            for (int index = selection.Count - 1; index >= 0; index--)
            {
                RtsSelectable unit = selection[index];
                if (CanSelect(unit))
                    continue;

                if (unit != null)
                    unit.SetSelected(false);
                selection.RemoveAt(index);
            }
        }

        private bool IsDrag() => (pointerPosition - pressPosition).sqrMagnitude >= dragThreshold * dragThreshold;

        private Rect DragRectangle()
        {
            return Rect.MinMaxRect(
                Mathf.Min(pressPosition.x, pointerPosition.x), Mathf.Min(pressPosition.y, pointerPosition.y),
                Mathf.Max(pressPosition.x, pointerPosition.x), Mathf.Max(pressPosition.y, pointerPosition.y));
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !trackingPress || !IsDrag())
                return;

            Rect rectangle = DragRectangle();
            // Mouse coordinates start at the bottom. IMGUI starts at the top.
            rectangle.y = Screen.height - rectangle.yMax;
            Color previousColour = GUI.color;
            GUI.color = dragColour;
            GUI.DrawTexture(rectangle, Texture2D.whiteTexture);
            GUI.color = previousColour;
        }
    }
}
