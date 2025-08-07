using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using System.Collections;

public class TriggerVR : MonoBehaviour
{
    public TeleportationProvider teleportProvider;
    public Transform spawnPoint;

    private bool isCooldown = false;   // 중복 방지 플래그
    private Collider triggerCollider;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCooldown) return; // 쿨다운 중이면 무시

        if (other.CompareTag("Player"))
        {
            if (teleportProvider == null || spawnPoint == null) return;

            isCooldown = true; // 쿨다운 시작

            TeleportRequest request = new TeleportRequest
            {
                destinationPosition = spawnPoint.position,
                destinationRotation = spawnPoint.rotation
            };

            teleportProvider.QueueTeleportRequest(request);
            Debug.Log("[TriggerVR] 텔레포트 실행 → " + spawnPoint.position);

            // Trigger 비활성화 후 3초 뒤 재활성화
            StartCoroutine(ReactivateTrigger(3f));
        }
    }

    private IEnumerator ReactivateTrigger(float delay)
    {
        triggerCollider.enabled = false;  // Trigger 비활성화
        Debug.Log("[TriggerVR] Trigger 비활성화 (쿨다운 시작)");
        yield return new WaitForSeconds(delay);
        triggerCollider.enabled = true;   // Trigger 다시 활성화
        isCooldown = false;               // 쿨다운 해제
        Debug.Log("[TriggerVR] Trigger 다시 활성화됨");
    }
}

