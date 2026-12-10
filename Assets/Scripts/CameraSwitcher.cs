using UnityEngine;
using UnityEngine.InputSystem;

public sealed class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private Camera primaryCamera;
    [SerializeField] private Camera orbitCamera;
    [SerializeField] private bool startWithOrbitCamera;

    private bool orbitActive;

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

    private static void SetCamera(Camera camera, bool active)
    {
        camera.enabled = active;
        camera.tag = active ? "MainCamera" : "Untagged";
        if (camera.TryGetComponent<AudioListener>(out var listener))
            listener.enabled = active;
    }
}
