using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class NpcAppear : MonoBehaviour
{
    public static NpcAppear Instance;
    [Header("Refs")]
    public Transform hmd;                 // Main Camera(HMD)
    public GameObject npc;                // NPC(기본 비활성 권장)
    public GameObject npcDialogBox;

    [Header("Input")]
    public InputActionProperty interactAction; // VR 액션(선택)

    [Header("Summon Settings")]
    public float summonDistance = 2.2f;   // 플레이어 주변 반경
    public float sampleRadius = 1.0f;     // NavMesh.SamplePosition 반경
    public float maxInteractDistance = 4.0f;
    public float eyeLevelOffset = -0.1f;  // NPC 피벗 보정
    public LayerMask obstacleMask;        // 시야가림 레이어(비워도 동작)

    // 전방 기준 후보 각도(보이는 자리 우선 시도)
    private readonly float[] candidateAngles = { 15f, -15f, 60f, -60f, 90f, -90f, 135f, -135f, 180f };

    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        bool pressed = Input.GetKeyDown(KeyCode.E) || (interactAction.action != null && interactAction.action.WasPressedThisFrame());
        if (!pressed) return;

        if (!hmd) hmd = Camera.main ? Camera.main.transform : null;
        if (!hmd || !npc) return;

        // NPC를 보고 있으면 토글 동작 안함
        if (npc.activeSelf && npcDialogBox.activeSelf) return;

        // 보고 있지 않다면 토글(소환/해제)
        if (!npc.activeSelf)
        {
            if (TryFindSummonSpot(out Vector3 pos))
            {
                // 위치만 세팅 (회전은 NpcInteractionFollowPlayer가 처리)
                npc.transform.position = pos;
                npc.SetActive(true);
            }
            else
            {
                Debug.LogWarning("NPC 소환 위치를 찾지 못했습니다.");
            }
        }
        else
        {
            npc.SetActive(false);
        }
    }

    public bool TryFindSummonSpot(out Vector3 bestPos)
    {
        bestPos = Vector3.zero;

        Vector3 headPos = hmd.position;
        Vector3 baseFwd = Vector3.ProjectOnPlane(hmd.forward, Vector3.up).normalized;
        if (baseFwd.sqrMagnitude < 1e-6f) baseFwd = Vector3.forward;

        int mask = (obstacleMask.value == 0) ? Physics.DefaultRaycastLayers : obstacleMask.value;

        foreach (float ang in candidateAngles)
        {
            Vector3 dir = Quaternion.AngleAxis(ang, Vector3.up) * baseFwd;
            Vector3 candidate = headPos + dir.normalized * summonDistance;

            // 1) NavMesh에 스냅 (없어도 SamplePosition은 false로만 리턴)
            Vector3 navPos = candidate;
            if (NavMesh.SamplePosition(candidate, out NavMeshHit navHit, sampleRadius, NavMesh.AllAreas))
                navPos = navHit.position;

            // 2) 시야 가림 체크(옵션: obstacleMask 미지정 시 기본 레이어로 검사)
            Vector3 toCandidate = navPos - headPos;
            float dist = toCandidate.magnitude;
            if (dist < 0.1f) continue;

            if (Physics.Raycast(headPos, toCandidate.normalized, out RaycastHit block, dist, mask, QueryTriggerInteraction.Ignore))
            {
                // 가려지면 다음 후보
                continue;
            }

            // 3) 눈높이에 맞춘 최종 위치(y만 교체)
            bestPos = new Vector3(navPos.x, headPos.y + eyeLevelOffset, navPos.z);
            return true;
        }

        // 전부 실패 → 오른쪽으로 강제 배치(최후 보루)
        Vector3 fallback = headPos + hmd.right * summonDistance;
        bestPos = new Vector3(fallback.x, headPos.y + eyeLevelOffset, fallback.z);
        return true;
    }
}