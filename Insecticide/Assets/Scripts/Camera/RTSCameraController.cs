using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class RTSCameraController : MonoBehaviour
{
    [Header("Speeds")]
    [SerializeField, Min(0f)] private float movementSpeed = 24f;
    [SerializeField, Min(0f)] private float rotationSpeed = 90f;
    [SerializeField, Min(0f)] private float zoomSpeed = 4f;
    [SerializeField, Min(0.01f)] private float smoothingTime = 0.15f;

    [Header("Orthographic Zoom")]
    [SerializeField, Min(0.01f)] private float minimumZoom = 10f;
    [SerializeField, Min(0.01f)] private float maximumZoom = 45f;

    [Header("Ground Focus Bounds (X, Z)")]
    [SerializeField] private Vector2 mapMinimum = new Vector2(-50f, -50f);
    [SerializeField] private Vector2 mapMaximum = new Vector2(50f, 50f);

    private Camera controlledCamera;
    private Vector3 focus;
    private Vector3 targetFocus;
    private Vector3 initialOffset;
    private Quaternion initialRotation;
    private float yaw;
    private float targetYaw;
    private float targetZoom;

    private void OnEnable()
    {
        controlledCamera = GetComponent<Camera>();
        initialRotation = transform.rotation;

        var ground = new Plane(Vector3.up, Vector3.zero);
        var viewRay = new Ray(transform.position, transform.forward);
        focus = ground.Raycast(viewRay, out float distance)
            ? viewRay.GetPoint(distance)
            : new Vector3(transform.position.x, 0f, transform.position.z);

        initialOffset = transform.position - focus;
        targetFocus = ClampFocus(focus);
        yaw = 0f;
        targetYaw = 0f;
        targetZoom = Mathf.Clamp(controlledCamera.orthographicSize, minimumZoom, maximumZoom);
    }

    private void Update()
    {
        float deltaTime = Time.unscaledDeltaTime;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            ReadKeyboard(keyboard, deltaTime);
        }

        var mouse = Mouse.current;
        if (mouse != null)
        {
            float scroll = mouse.scroll.y.ReadValue();
            if (scroll != 0f)
            {
                targetZoom = Mathf.Clamp(
                    targetZoom - Mathf.Sign(scroll) * zoomSpeed, minimumZoom, maximumZoom);
            }
        }

        float blend = 1f - Mathf.Exp(-deltaTime / smoothingTime);
        focus = ClampFocus(Vector3.Lerp(focus, targetFocus, blend));
        yaw = Mathf.LerpAngle(yaw, targetYaw, blend);

        Quaternion orbit = Quaternion.Euler(0f, yaw, 0f);
        transform.SetPositionAndRotation(focus + orbit * initialOffset, orbit * initialRotation);
        controlledCamera.orthographicSize = Mathf.Lerp(controlledCamera.orthographicSize, targetZoom, blend);
    }

    private void ReadKeyboard(Keyboard keyboard, float deltaTime)
    {
        int horizontal = Axis(keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed,
            keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed);
        int vertical = Axis(keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed,
            keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed);

        Vector3 direction = Vector3.ClampMagnitude(new Vector3(horizontal, 0f, vertical), 1f);
        Quaternion heading = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        targetFocus = ClampFocus(targetFocus + heading * direction * (movementSpeed * deltaTime));

        int turn = Axis(keyboard.eKey.isPressed, keyboard.qKey.isPressed);
        targetYaw = Mathf.Repeat(targetYaw + turn * rotationSpeed * deltaTime, 360f);
    }

    private static int Axis(bool positive, bool negative)
    {
        return (positive ? 1 : 0) - (negative ? 1 : 0);
    }

    private Vector3 ClampFocus(Vector3 point)
    {
        point.x = Mathf.Clamp(point.x, Mathf.Min(mapMinimum.x, mapMaximum.x), Mathf.Max(mapMinimum.x, mapMaximum.x));
        point.z = Mathf.Clamp(point.z, Mathf.Min(mapMinimum.y, mapMaximum.y), Mathf.Max(mapMinimum.y, mapMaximum.y));
        return point;
    }

    private void OnValidate()
    {
        maximumZoom = Mathf.Max(minimumZoom, maximumZoom);
    }
}
