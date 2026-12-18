using UnityEngine;

public class AutoAlignXROrigin : MonoBehaviour
{
    public Transform xrOrigin;   // XR Origin
    public Transform hmd;        // Main Camera
    public float alignSpeed = 2f;
    public float minAngleToAlign = 30f;
    public float maxMoveSpeedToAlign = 0.01f;
    public float alignCooldown = 10.0f; // 정렬 후 쿨타임 시간(초)

    private Vector3 lastHMDPosition;
    private float lastAlignTime = -Mathf.Infinity;

    void Start()
    {
        if (!hmd) hmd = Camera.main.transform;
        lastHMDPosition = hmd.position;
    }

    void LateUpdate()
    {
        if (!xrOrigin || !hmd) return;

        // 쿨다운 중이면 스킵
        if (Time.time - lastAlignTime < alignCooldown)
            return;

        // 플레이어 이동 속도 측정
        float moveSpeed = (hmd.position - lastHMDPosition).magnitude / Time.deltaTime;
        lastHMDPosition = hmd.position;

        if (moveSpeed > maxMoveSpeedToAlign)
            return; // 움직이고 있으면 정렬 안 함

        // HMD와 XR Origin의 yaw 방향 차이
        Vector3 hmdDir = Vector3.ProjectOnPlane(hmd.forward, Vector3.up).normalized;
        Vector3 originDir = Vector3.ProjectOnPlane(xrOrigin.forward, Vector3.up).normalized;
        float angleDiff = Vector3.Angle(originDir, hmdDir);

        if (angleDiff < minAngleToAlign)
            return;

        // 회전 보정 (딱 한 번 적용하고, 쿨타임 시작)
        Quaternion fromTo = Quaternion.FromToRotation(originDir, hmdDir);
        Quaternion targetRot = fromTo * xrOrigin.rotation;
        xrOrigin.rotation = Quaternion.Slerp(xrOrigin.rotation, targetRot, 1f - Mathf.Exp(-alignSpeed * Time.deltaTime));

        // 쿨다운 시작
        lastAlignTime = Time.time;
    }
}
