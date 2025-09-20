using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class TeleportManager : MonoBehaviour
{
    [Header("Teleportation settings")]
    [SerializeField] private TeleportationProvider teleportationProvider;
    [SerializeField] private Transform Spawn;
    [SerializeField] private Collider triggerCol;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[TeleportManager] OnTriggerEnter 감지: {other.name}, Tag={other.tag}");

        if (other.CompareTag("Player"))
        {
            Debug.Log("[TeleportManager] Player 감지됨. 텔레포트 시도 시작");

            if (teleportationProvider == null)
            {
                Debug.LogError("[TeleportManager] teleportationProvider가 할당되지 않았습니다!");
                return;
            }

            if (Spawn == null)
            {
                Debug.LogError("[TeleportManager] Spawn 위치가 할당되지 않았습니다!");
                return;
            }

            TeleportRequest teleportRequest = new TeleportRequest()
            {
                destinationPosition = Spawn.position,
                destinationRotation = Spawn.rotation
            };

            Debug.Log($"[TeleportManager] TeleportRequest 생성: Pos={Spawn.position}, Rot={Spawn.rotation.eulerAngles}");

            bool success = teleportationProvider.QueueTeleportRequest(teleportRequest);

            Debug.Log($"[TeleportManager] 텔레포트 요청 결과: {success}");
        }
    }
}
