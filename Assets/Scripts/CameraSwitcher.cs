using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[DefaultExecutionOrder(200)]
public sealed class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private Camera primaryCamera;
    [SerializeField] private Camera orbitCamera;
    [SerializeField] private bool startWithOrbitCamera;
    [Header("Depth of Field")]
    [SerializeField] private Volume focusVolume;
    [SerializeField] private Transform focusTarget;
    [SerializeField] private float focusHeight = 0.9f;

    private bool orbitActive;
    private DepthOfField depthOfField;

    private void Awake()
    {
        if (primaryCamera == null || orbitCamera == null || primaryCamera == orbitCamera)
        {
            Debug.LogError("Assign two different cameras to CameraSwitcher.", this);
            enabled = false;
            return;
        }

        orbitActive = startWithOrbitCamera;
        ApplySelection();
        if (focusVolume != null)
            focusVolume.profile.TryGet(out depthOfField);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            orbitActive = !orbitActive;
            ApplySelection();
        }
    }

    private void ApplySelection()
    {
        SetCamera(primaryCamera, !orbitActive);
        SetCamera(orbitCamera, orbitActive);
    }

    private void LateUpdate()
    {
        if (depthOfField == null || focusTarget == null) return;

        Camera activeCamera = orbitActive ? orbitCamera : primaryCamera;
        Vector3 focusPoint = focusTarget.position + Vector3.up * focusHeight;
        // DOF uses distance along the viewing direction, rather than radial distance.
        float distance = Vector3.Dot(focusPoint - activeCamera.transform.position, activeCamera.transform.forward);
        depthOfField.focusDistance.Override(Mathf.Max(activeCamera.nearClipPlane, distance));
    }

    private static void SetCamera(Camera camera, bool active)
    {
        camera.enabled = active;
        camera.tag = active ? "MainCamera" : "Untagged";
        if (camera.TryGetComponent<AudioListener>(out var listener))
            listener.enabled = active;
    }
}
