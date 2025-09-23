using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class TriggerVR : MonoBehaviour
{

    [Header("TriggerVR Setting")]
    public PlayerDataTest playerdata;
    public TeleportationProvider teleportProvider;
    public Transform spawnPoint;
    private Collider triggerCollider;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider>();
        if (!triggerCollider || !triggerCollider.isTrigger)
            Debug.LogWarning("[TriggerVR] Trigger Collider가 없거나 isTrigger=false 입니다.");
    }

    private void OnEnable()
    {
        teleportProvider.locomotionEnded += OnLocomotionEnded;
    }

    private void OnDisable()
    {
        teleportProvider.locomotionEnded -= OnLocomotionEnded;
    }

    // ✅ 이벤트 시그니처에 맞게 작성
    private void OnLocomotionEnded(LocomotionProvider provider)
    {
        SummonNpcAfterTeleport();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (teleportProvider == null || spawnPoint == null) return;

        // 목적지 맵 먼저 ON
        MapManager.instance.ActiveMap(spawnPoint.name);

        // 텔레포트 요청
        var request = new TeleportRequest
        {
            destinationPosition = spawnPoint.position,
            destinationRotation = spawnPoint.rotation
        };
        teleportProvider.QueueTeleportRequest(request);
        Debug.Log("[TriggerVR] 텔레포트 실행 → " + spawnPoint.position);

        // 텔레포트 완료 후 맵 정리 & 후처리
        AfterTeleportFinalize(spawnPoint.name);
    }

    private void AfterTeleportFinalize(string spawnName)
    {
        // 목적지 제외 모두 OFF
        MapManager.instance.DestroyMap(spawnName);

        // 목적지별 후처리
        switch (spawnName)
        {
            case "SpawnAI":
                GoAIMap();
                break;
            case "SpawnMeditation":
                GoMeditationMap();
                break;
            case "SpawnGame":
                GoGameMap();
                break;
            case "MainSpawn":
                GoLobby();
                break;
        }
    }

    public void GoAIMap()
    {
        BGMManager.Instance.ChangeBGM(1);
        AIManager.Instance.ShowAi();
        NPCManager.Instance.HideNpc();
        playerdata.CompleteContent("AI 상담");
    }

    public void GoGameMap()
    {
        BGMManager.Instance.ChangeBGM(3);
        NPCManager.Instance.HideNpc();
        playerdata.CompleteContent("성취감 게임");
    }

    public void GoMeditationMap()
    {
        BGMManager.Instance.ChangeBGM(3);
        NPCManager.Instance.HideNpc();
        playerdata.CompleteContent("명상");
        GuideManager.Instance.EnableGuide();
        GuideManager.Instance.setText("반가워요.");
        MeditationUIManager.Instance.MeditationUIEnabled();
    }

    public void GoLobby()
    {
        BGMManager.Instance.ChangeBGM(0);
        NPCManager.Instance.ShowNpc();
        AIManager.Instance.HideAi();
        GuideManager.Instance.DisableGuide();
        MeditationUIManager.Instance.MeditationUIDisabled();
    }

    private void SummonNpcAfterTeleport()
    {
        if (NpcAppear.Instance != null && NpcAppear.Instance.TryFindSummonSpot(out Vector3 pos))
        {
            NpcAppear.Instance.npc.transform.position = pos;
            NpcAppear.Instance.npc.SetActive(true);
            Debug.Log("npc : " + NpcAppear.Instance.npc.transform.position);
            Debug.Log("xr" + NpcAppear.Instance.hmd.transform.position);
        }
        else
        {
            Debug.LogWarning("NPC 소환 위치를 찾지 못했습니다.");
        }
    }
}
