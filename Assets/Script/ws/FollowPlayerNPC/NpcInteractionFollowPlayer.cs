using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class NpcInteractionFollowPlayer : MonoBehaviour
{
    public float moveSpeed = 0.3f;
    public float rotationSpeed = 5f;

    public GameObject npcDialogBox;         // 말풍선
    private TextMeshProUGUI npcText;        // 말풍선 안의 텍스트
    private Animator anim;
    public Rob11ColorManager robotColorManager;
    public EmotionChanger emotionChanger;
    public InputActionProperty rightHandPrimaryButton;

    public float maxInteractDistance = 4.0f;  // 이 거리 이내에서만 반응
    private bool wasBeingLookedAt = false;
    private bool firstMeet = true;
    private bool isTalking = false;
    public Transform PlayerTarget;
    public float followSpeed = 3.0f;     // 이동 속도
    public float heightLerpSpeed = 6f;
    public float followDistance = 2.5f;  // 사용자와의 거리 유지
    public float minHeadDistance = 2.0f;  // 카메라와 최소 간격(m)


    void Start()
    {
        anim = GetComponent<Animator>();
        if (PlayerTarget == null) return;
        if (npcDialogBox != null)
        {
            npcText = npcDialogBox.GetComponentInChildren<TextMeshProUGUI>();
            npcDialogBox.SetActive(false);
        }
    }

    void Update()
    {
        // if (npcDialogBox.activeSelf)
            RotateTowardCamera(); // 플레이어 쳐다보기
        FaceBubbleToCamera(); // 말풍선은 항상 카메라 쪽
        CheckForPlayerLook();
        // FollowPlayer();
    }

    void CheckForPlayerLook()
    {
        Transform camera = Camera.main.transform;
        Ray ray = new Ray(camera.position, camera.forward);
        RaycastHit hit;

        bool isNowLooking = false;

        if (Physics.Raycast(ray, out hit, maxInteractDistance))
        {
            if (hit.collider.gameObject == this.gameObject)
            {
                isNowLooking = true;
            }
        }
        // 상태 변화가 있을 때만 처리
        if (isNowLooking && !wasBeingLookedAt)
        {
            // 처음 바라보는 순간
            wasBeingLookedAt = true;

            npcDialogBox.SetActive(true);
            // 말풍선 위치 유지
            if (npcDialogBox != null)
            {
                npcDialogBox.transform.position = transform.position + Vector3.up * 0.7f;
            }
            npcText.text = "안녕?";
            if (firstMeet)
            {
                // 정지 애니메이션
                anim.SetFloat("Speed", 0f);
                anim.SetFloat("Side", 0);
                anim.SetFloat("run", 0);
                anim.SetBool("Hello", true);
                setEmotion(0);
                firstMeet = false;
            }
        }
        else if (isNowLooking && wasBeingLookedAt && !isTalking)
        {
            // 바라보고 있는 동안 → 키 입력 체크!
            if (Input.GetKeyDown(KeyCode.E))
            {
                GetComponent<NpcDialogueManagerFollowPlayer>().StartDialogue();
            }
            else if (rightHandPrimaryButton.action.WasPressedThisFrame())
            {
                GetComponent<NpcDialogueManagerFollowPlayer>().StartDialogue();
            }
        }
        else if (!isNowLooking && wasBeingLookedAt && !isTalking)
        {
            // 더 이상 안 바라볼 때
            wasBeingLookedAt = false;
            firstMeet = true;

            /* 카메라 쪽 다시 바라보도록 설정
            Vector3 dir = (PlayerTarget.position - transform.position).normalized;
            dir.y = 0;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
            */

            npcDialogBox.SetActive(false);
        }
    }

    void FollowPlayer()
    {
        if (PlayerTarget == null) return;

        Vector3 moveDir  = Vector3.ProjectOnPlane(PlayerTarget.forward, Vector3.up).normalized;           // 플레이어 전진 방향(수평)
        Vector3 toNpcDir = Vector3.ProjectOnPlane(transform.position - PlayerTarget.position, Vector3.up).normalized; // 플레이어→NPC

        Vector3 sideDir = PlayerTarget.right; // 기본은 오른쪽
        if (moveDir.sqrMagnitude > 0.0001f && toNpcDir.sqrMagnitude > 0.0001f)
        {
            // 플레이어가 NPC 쪽으로 가는지 판단 (임계값 0.5 ≈ 60도 이내)
            if (Vector3.Dot(moveDir, toNpcDir) > 0.5f)
            {
                // 더 옆으로 90도 회전해 피하기
                sideDir = Quaternion.AngleAxis(90f, Vector3.up) * sideDir;
            }
        }

        // Vector3 targetPos = PlayerTarget.position - PlayerTarget.forward * followDistance;
        Vector3 offset = sideDir * followDistance;
        Vector3 targetPos = PlayerTarget.position + offset;
        // NPC 높이를 "사용자 눈높이"로 고정
        Transform head = Camera.main != null ? Camera.main.transform : null;

        if (head != null)
        {
            float targetY = head.position.y;
            // 부드럽게 따라가려면 Lerp, 즉시 맞추려면 바로 대입
            targetPos.y = Mathf.Lerp(transform.position.y, targetY, Time.deltaTime * heightLerpSpeed);
        }
        else
        {
            targetPos.y = transform.position.y; // 카메라 없으면 기존 높이 유지
        }

        // 카메라와 최소 거리 유지 (수평 기준)
        if (head != null)
        {
            // 수평 평면에서 카메라→타겟 벡터
            Vector3 headPos = head.position;
            Vector3 toTargetFlat = targetPos - headPos;

            float flatMag = toTargetFlat.magnitude;
            // 1e-3f = 0.001f
            if (flatMag < minHeadDistance && flatMag > 1e-3f)
            {
                // 카메라 주위를 반지름 minHeadDistance로 클램프
                Vector3 clampedFlat = toTargetFlat.normalized * minHeadDistance;
                targetPos = new Vector3(headPos.x + clampedFlat.x, targetPos.y, headPos.z + clampedFlat.z);
            }
            else if (flatMag <= 1e-3f)
            {
                // 거의 같은 위치면 카메라 오른쪽으로 최소 거리만큼 밀어냄
                Vector3 safeRight = Vector3.Cross(Vector3.up, head.forward).normalized;
                Vector3 clampedFlat = safeRight * minHeadDistance;
                targetPos = new Vector3(headPos.x + clampedFlat.x, targetPos.y, headPos.z + clampedFlat.z);
            }
        }
        else
            Debug.Log("head null");

        // 거리 계산
            float distance = Vector3.Distance(transform.position, targetPos);
        Vector3 direction = (targetPos - transform.position).normalized;

        // 이동 처리
        if (distance > 0.05f) // 너무 가까우면 이동 생략
        {

            // 위치 이동
            transform.position = Vector3.MoveTowards(transform.position, targetPos, followSpeed * Time.deltaTime);

            // 걷는 애니메이션 재생
            anim.SetFloat("Speed", 1f);
            anim.SetFloat("Side", 0);
            anim.SetFloat("run", 0);
        }
        else
        {
            // 정지 애니메이션
            anim.SetFloat("Speed", 0f);
        }

        // 회전: 내가 NPC를 보고 있다면 → 카메라 회전 우선
        if (wasBeingLookedAt)
        {
            RotateTowardCamera();
        }
        else
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        }

        // 말풍선 위치 유지
        if (npcDialogBox != null)
        {
            npcDialogBox.transform.position = transform.position + Vector3.up * 0.7f;
        }
    }

    void RotateTowardCamera()
    {
        Transform camera = Camera.main.transform;
        Vector3 lookDir = camera.position - transform.position;
        lookDir.y = 0f; // y축 회전만

        if (lookDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
    }

    void FaceBubbleToCamera()
    {
        if (npcDialogBox != null && npcDialogBox.activeSelf)
        {
            Vector3 camPos = Camera.main.transform.position;
            npcDialogBox.transform.LookAt(camPos);
            npcDialogBox.transform.Rotate(0f, 180f, 0f); // 뒤집힘 보정
        }
    }

    public void setEmotion(int emoNumber)
    {
        robotColorManager.ChangeBodyColor(emoNumber);
        emotionChanger.SetEmotionEyes(emoNumber);
        emotionChanger.SetEmotionMouth(emoNumber);
    }
    void resetEmo()
    {
        setEmotion(0);
        anim.SetBool("reset", true);
    }

    public void StartTalk()
    {
        isTalking = true;
    }
    public void EndTalk()
    {
        isTalking = false;
    }
}