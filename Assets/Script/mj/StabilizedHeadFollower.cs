using UnityEngine;

[DisallowMultipleComponent]
public class StabilizedHeadFollower : MonoBehaviour
{
    [SerializeField] Transform hmd;
    [SerializeField] float distance = 3.2f;
    [SerializeField] float heightOffset = -0.05f;
    [SerializeField] float posSmooth = 10f;
    [SerializeField] float rotSmooth = 10f;
    [SerializeField] float deadZoneDeg = 8f;
    [SerializeField] float recenterDeg = 45f;

    void Reset() { if (Camera.main) hmd = Camera.main.transform; }

    void LateUpdate()
    {
        if (!hmd) return;
        var camFwdXZ = Vector3.ProjectOnPlane(hmd.forward, Vector3.up).normalized;
        if (camFwdXZ.sqrMagnitude < 1e-4f) camFwdXZ = hmd.forward;

        var targetPos = hmd.position + camFwdXZ * distance + Vector3.up * heightOffset;

        var uiDirXZ = Vector3.ProjectOnPlane(transform.position - hmd.position, Vector3.up).normalized;
        var yawDelta = Vector3.Angle(camFwdXZ, uiDirXZ);

        if (yawDelta > recenterDeg) transform.position = targetPos;
        else if (yawDelta > deadZoneDeg)
            transform.position = Vector3.Lerp(transform.position, targetPos, 1f - Mathf.Exp(-posSmooth * Time.deltaTime));

        var lookDir = Vector3.ProjectOnPlane(transform.position - hmd.position, Vector3.up);
        if (lookDir.sqrMagnitude > 1e-4f)
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(lookDir.normalized, Vector3.up),
                1f - Mathf.Exp(-rotSmooth * Time.deltaTime));
    }
}
