using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using System.Collections;

public class TriggerVR : MonoBehaviour
{
    public TeleportationProvider teleportProvider;
    public Transform spawnPoint;

    private Collider triggerCollider;
    private bool playerInside = false; // 트리거 내부에 있는지
    private bool isBusy = false;       // 텔레포트/후처리 중복 방지

    private void Awake()
    {
        triggerCollider = GetComponent<Collider>();
        if (!triggerCollider || !triggerCollider.isTrigger)
            Debug.LogWarning("[TriggerVR] Trigger Collider가 없거나 isTrigger=false 입니다.");
    }

    private void OnEnable()
    {
        // 맵이 꺼졌다 켜져도 상태 꼬임 방지
        playerInside = false;
        isBusy = false;
        if (triggerCollider) triggerCollider.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playerInside) return;              // 이미 내부면 무시 (재발동 방지)
        if (isBusy) return;                    // 처리 중이면 무시
        if (teleportProvider == null || spawnPoint == null) return;

        playerInside = true;                   // 이제 내부 상태
        isBusy = true;                         // 중복 방지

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
        StartCoroutine(AfterTeleportFinalize(spawnPoint.name));
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        // 완전히 나가야 다음 번에 다시 발동 가능
        playerInside = false;
    }

    private IEnumerator AfterTeleportFinalize(string spawnName)
    {
        // 텔레포트 완료 대기
        var system = teleportProvider.system;
        float timeout = 2f, t = 0f;
        while (system != null && system.busy && t < timeout)
        {
            t += Time.deltaTime;
            yield return null;
        }
        yield return null; // 한 프레임 안정화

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

        // 처리 완료 → 다음 진입(=Exit 후)부터 재발동 가능
        isBusy = false;
    }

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
        StartCoroutine(SummonNpcAfterTeleport());
    }

    private IEnumerator SummonNpcAfterTeleport()
    {
        yield return null; // 텔레포트 시작 프레임 양보

        var system = teleportProvider.system;
        float timeout = 2.0f, t = 0f;
        while (system != null && system.busy && t < timeout)
        {
            t += Time.deltaTime;
            yield return null;
        }
        yield return null; // 안정화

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
        PlayerMoveLogic.Instance.CanMove();
    }
}
