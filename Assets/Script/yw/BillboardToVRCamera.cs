using UnityEngine;

public class BillboardYawPitch : MonoBehaviour
{
    [SerializeField] Transform vrCamera;    // XR Origin의 HMD 카메라
    [SerializeField] bool clampPitch = true;
    [SerializeField] float maxPitch = 35f;  // 위/아래 제한 각도

    void Awake()
    {
        if (!vrCamera) vrCamera = Camera.main ? Camera.main.transform : null;
    }

    void LateUpdate()
    {
        if (!vrCamera) return;

        Vector3 dir = vrCamera.position - transform.position;
        if (dir.sqrMagnitude < 0.0001f) return;

        // 카메라를 바라보는 회전
        Quaternion look = Quaternion.LookRotation(dir, Vector3.up);

        // 롤 제거(Z=0)
        Vector3 e = look.eulerAngles;
        float pitch = NormalizeAngle(e.x); // -180~180
        float yaw = NormalizeAngle(e.y);

        if (clampPitch) pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    static float NormalizeAngle(float a)
    {
        a %= 360f;
        if (a > 180f) a -= 360f;
        return a;
    }
}
