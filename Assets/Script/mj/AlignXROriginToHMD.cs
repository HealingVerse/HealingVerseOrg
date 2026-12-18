using UnityEngine;

public class AlignXROriginToHMD : MonoBehaviour
{
    public Transform xrOrigin;   // XR Origin (VR)
    public Transform hmd;        // Main Camera
    public bool alignYawOnly = true;

    void LateUpdate()
    {
        if (!xrOrigin || !hmd) return;

        // 현재 HMD의 yaw 방향 (월드 기준)
        Vector3 hmdFwd = Vector3.ProjectOnPlane(hmd.forward, Vector3.up).normalized;
        if (hmdFwd.sqrMagnitude < 0.01f) return;

        // 현재 XR Origin이 보는 yaw 방향
        Vector3 originFwd = Vector3.ProjectOnPlane(xrOrigin.forward, Vector3.up).normalized;

        // 두 방향 사이의 각도 차이 구함
        Quaternion fromTo = Quaternion.FromToRotation(originFwd, hmdFwd);

        // 그 차이만큼만 회전 추가
        xrOrigin.rotation = fromTo * xrOrigin.rotation;
    }
}
