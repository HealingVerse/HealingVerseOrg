using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class TriggerVR : MonoBehaviour
{
    [Header("XR")]
    [Tooltip("TeleportationProvider (Mediator 연결 필수)")]
    public TeleportationProvider teleportProvider;

    [Tooltip("이 트리거가 보내는 목적지 스폰 포인트")]
    public Transform spawnPoint;

    void OnTriggerEnter(Collider other)
    {
        // 목적지 맵 먼저 ON
        MapManager.instance.ActiveMap(spawnPoint.name);

        // 텔레포트 요청
        var req = new TeleportRequest
        {
            destinationPosition = spawnPoint.position,
            destinationRotation = spawnPoint.rotation
        };

        bool queued = teleportProvider.QueueTeleportRequest(req);
        Debug.Log($"[TriggerVR] QueueTeleportRequest queued={queued}, dst={spawnPoint.position}", this);
    }

    // ----- 목적지별 후처리 -----
    public void GoAIMap()
    {
        BGMManager.Instance.ChangeBGM(1);
        AIManager.Instance.ShowAi();
        NPCManager.Instance.HideNpc();
    }

    public void GoGameMap()
    {
        BGMManager.Instance.ChangeBGM(3);
        NPCManager.Instance.HideNpc();
    }

    public void GoMeditationMap()
    {
        BGMManager.Instance.ChangeBGM(3);
        NPCManager.Instance.HideNpc();
        MeditationUIManager.Instance.MeditationUIEnabled();
    }

    public void GoLobby()
    {
        BGMManager.Instance.ChangeBGM(0);
        NPCManager.Instance.ShowNpc();
        AIManager.Instance.HideAi();
        MeditationUIManager.Instance.MeditationUIDisabled();
    }
}
