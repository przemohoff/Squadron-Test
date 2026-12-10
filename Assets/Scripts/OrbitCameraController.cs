using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>Drag to orbit a target, scroll to zoom, and press R to restore the authored view.</summary>
[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
public sealed class OrbitCameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float lookAtHeight = 0.9f;
    [SerializeField, Min(0.01f)] private float orbitSensitivity = 0.2f;
    [SerializeField, Min(0.01f)] private float zoomSensitivity = 0.15f;
    [SerializeField, Min(0.1f)] private float minDistance = 0.6f;
    [SerializeField, Min(0.1f)] private float maxDistance = 15f;
    [SerializeField, Range(-89f, 89f)] private float minPitch = -20f;
    [SerializeField, Range(-89f, 89f)] private float maxPitch = 80f;

    private Camera controlledCamera;
    private Vector3 initialOffset;
    private Quaternion initialRotation;
    private Quaternion viewRotationOffset;
    private float yaw;
    private float pitch;
    private float distance;
    private bool dragging;
    private bool initialized;

    private Vector3 Pivot => target.position + Vector3.up * lookAtHeight;

    private void Awake()
    {
        controlledCamera = GetComponent<Camera>();
        if (target == null)
        {
            Debug.LogError("Assign a character target to OrbitCameraController.", this);
            enabled = false;
            return;
        }

        initialOffset = transform.position - Pivot;
        initialRotation = transform.rotation;
        initialized = true;
        ResetView();
    }

    public void ResetView()
    {
        if (!initialized || target == null) return;

        distance = Mathf.Max(0.001f, initialOffset.magnitude);
        yaw = Mathf.Atan2(-initialOffset.x, -initialOffset.z) * Mathf.Rad2Deg;
        pitch = Mathf.Asin(Mathf.Clamp(initialOffset.y / distance, -1f, 1f)) * Mathf.Rad2Deg;
        // Keep the exact authored framing, even when the camera does not point at the pivot.
        viewRotationOffset = Quaternion.Inverse(Quaternion.Euler(pitch, yaw, 0f)) * initialRotation;
        dragging = false;
        transform.SetPositionAndRotation(Pivot + initialOffset, initialRotation);
    }

    private void LateUpdate()
    {
        if (target == null || !controlledCamera.isActiveAndEnabled || !Application.isFocused)
        {
            dragging = false;
            return;
        }

        UpdateView();
    }

    private void UpdateView()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetView();
            return;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (mouse.leftButton.wasPressedThisFrame)
                dragging = !overUI;
            if (!mouse.leftButton.isPressed)
                dragging = false;

            if (dragging)
            {
                Vector2 delta = mouse.delta.ReadValue();
                yaw = Mathf.Repeat(yaw + delta.x * orbitSensitivity, 360f);
                pitch = Mathf.Clamp(pitch - delta.y * orbitSensitivity, minPitch, maxPitch);
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (!overUI && !Mathf.Approximately(scroll, 0f))
            {
                // Input System 1.17 normalizes wheel ticks by default; legacy Windows settings use 120.
                if (InputSystem.settings.scrollDeltaBehavior == InputSettings.ScrollDeltaBehavior.KeepPlatformSpecificInputRange
                    && (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor))
                    scroll /= 120f;
                float zoom = Mathf.Clamp(scroll, -4f, 4f);
                distance = Mathf.Clamp(distance * Mathf.Exp(-zoom * zoomSensitivity), minDistance, maxDistance);
            }
        }

        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
        transform.SetPositionAndRotation(Pivot + orbit * Vector3.back * distance, orbit * viewRotationOffset);
    }

    private void OnDisable() => dragging = false;

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) dragging = false;
    }

    private void OnValidate()
    {
        maxDistance = Mathf.Max(minDistance, maxDistance);
        maxPitch = Mathf.Max(minPitch, maxPitch);
    }
}
