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

            switch (spawnPoint.name)
            {
                case "SpawnAI":
                    GoAIMap();
                    break;
                /*case "SpawnWalk":
                    GoWalkMap();
                    break;*/
                case "SpawnMeditation":
                    GoMeditationMap();
                    break;
                case "SpawnGame":
                    GoGameMap();
                    break;
                case "MainSpawn":
                    GoLobby();
                    break;
                default:
                    break;
            }

            // Trigger 비활성화 후 3초 뒤 재활성화
            StartCoroutine(ReactivateTrigger(3f));
        }
    }

    public void GoAIMap()
    {
        BGMManager.Instance.ChangeBGM(1);
        AIManager.Instance.ShowAi();
        NPCManager.Instance.HideNpc();
    }
    /*public void GoWalkMap()
    {
        BGMManager.Instance.ChangeBGM(2);
        NPCManager.Instance.HideNpc();
        WalkManager.Instance.StartWalk();
        MainLobbyLightController.Instance.HideLight();
        StartCoroutine(StartWalkAfterTeleport());
    }*/
    public void GoGameMap()
    {
        BGMManager.Instance.ChangeBGM(3);
        NPCManager.Instance.HideNpc();
    }
    public void GoMeditationMap()
    {
        BGMManager.Instance.ChangeBGM(3);
        NPCManager.Instance.HideNpc();
    }
    public void GoLobby()
    {
        BGMManager.Instance.ChangeBGM(0);
        MainLobbyUIManager.Instance.ShowLobbyUI();
        NPCManager.Instance.ShowNpc();
        AIManager.Instance.HideAi();
        WalkManager.Instance.EndWalk();
        MainLobbyLightController.Instance.ShowLight();
        StartCoroutine(SummonNpcAfterTeleport());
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

    private IEnumerator SummonNpcAfterTeleport()
    {
        // 한 프레임 양보(텔레포트 시작)
        yield return null;

        // Locomotion이 끝날 때까지 대기
        var system = teleportProvider.system;
        float timeout = 2.0f; // 안전 타임아웃
        float t = 0f;
        while (system != null && system.busy && t < timeout)
        {
            t += Time.deltaTime;
            yield return null;
        }

        // HMD 위치가 새 자리로 안정화되도록 한 프레임 더 대기(선택)
        yield return null;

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
    
    private IEnumerator StartWalkAfterTeleport()
    {
        // 한 프레임 양보(텔레포트 시작)
        yield return null;

        // Locomotion이 끝날 때까지 대기
        var system = teleportProvider.system;
        float timeout = 2.0f; // 안전 타임아웃
        float t = 0f;
        while (system != null && system.busy && t < timeout)
        {
            t += Time.deltaTime;
            yield return null;
        }

        // HMD 위치가 새 자리로 안정화되도록 한 프레임 더 대기(선택)
        yield return null;

        PlayerMoveLogic.Instance.StopMove();
    }
}