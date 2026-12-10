using UnityEngine;

/// <summary>Follows a closed circular spline made from four cubic Bezier segments.</summary>
public sealed class CircularSplineCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Min(0.1f)] private float radius = 3f;
    [SerializeField] private float height = 1.4f;
    [SerializeField] private float lookAtHeight = 0.9f;
    [SerializeField, Min(0.1f)] private float secondsPerRevolution = 16f;
    [SerializeField] private float startAngle = 180f;
    [SerializeField] private bool clockwise = true;

    private float progress;

    private void Start() => UpdatePose();

    private void LateUpdate()
    {
        progress = Mathf.Repeat(progress + Time.deltaTime / Mathf.Max(0.1f, secondsPerRevolution), 1f);
        UpdatePose();
    }

    private void UpdatePose()
    {
        if (target == null) return;

        float segmentProgress = progress * 4f;
        int segment = Mathf.FloorToInt(segmentProgress);
        float t = segmentProgress - segment;
        float direction = clockwise ? 1f : -1f;
        float angle = (startAngle + direction * segment * 90f) * Mathf.Deg2Rad;
        float nextAngle = angle + direction * Mathf.PI * 0.5f;
        const float tangentLength = 0.55228475f;

        Vector3 p0 = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * radius;
        Vector3 p3 = new Vector3(Mathf.Sin(nextAngle), 0f, Mathf.Cos(nextAngle)) * radius;
        Vector3 p1 = p0 + new Vector3(Mathf.Cos(angle), 0f, -Mathf.Sin(angle)) * (direction * radius * tangentLength);
        Vector3 p2 = p3 - new Vector3(Mathf.Cos(nextAngle), 0f, -Mathf.Sin(nextAngle)) * (direction * radius * tangentLength);
        float u = 1f - t;
        Vector3 offset = u * u * u * p0 + 3f * u * u * t * p1 + 3f * u * t * t * p2 + t * t * t * p3;

        transform.position = target.position + Vector3.up * height + offset;
        Vector3 lookDirection = target.position + Vector3.up * lookAtHeight - transform.position;
        if (lookDirection.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(lookDirection, Vector3.up);
    }

    private void OnDrawGizmosSelected()
    {
        if (target == null) return;
        Gizmos.color = Color.cyan;
        Vector3 center = target.position + Vector3.up * height;
        Vector3 previous = center + Vector3.forward * radius;
        for (int i = 1; i <= 64; i++)
        {
            float angle = i * Mathf.PI * 2f / 64f;
            Vector3 next = center + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * radius;
            Gizmos.DrawLine(previous, next);
            previous = next;
        }
        Gizmos.DrawLine(transform.position, target.position + Vector3.up * lookAtHeight);
    }
}
