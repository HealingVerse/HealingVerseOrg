using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class TriggerVR : MonoBehaviour
{

    public TeleportationProvider teleportProvider;
    public Transform spawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        // 플레이어(XR Origin)만 감지
        if (other.CompareTag("Player"))
        {
            // 텔레포트 요청 생성
            TeleportRequest request = new TeleportRequest
            {
                destinationPosition = spawnPoint.position,
                destinationRotation = spawnPoint.rotation
            };

            // XR Toolkit API로 텔레포트 실행
            teleportProvider.QueueTeleportRequest(request);

            Debug.Log("Teleport Triggered: 이동 → " + spawnPoint.position);
        }
    }
}
