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

    public float maxInteractDistance = 3.0f;  // 이 거리 이내에서만 반응
    private bool wasBeingLookedAt = false;
    private bool firstMeet = true;
    private bool isTalking = false;
    public Transform PlayerTarget;
    public float followSpeed = 1.5f;     // 이동 속도
    public float followDistance = 1.5f;  // 카메라와의 거리 유지
    public float followHeight = 0f;      // NPC의 높이 조정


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
        if (npcDialogBox.activeSelf)
        {
            RotateTowardCamera(); // 플레이어 쳐다보기
        }
        FaceBubbleToCamera(); // 말풍선은 항상 카메라 쪽
        // if (isTalking) return;
        CheckForPlayerLook();
        FollowPlayer();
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
        else if (!isNowLooking && wasBeingLookedAt)
        {
            // 더 이상 안 바라볼 때
            wasBeingLookedAt = false;
            firstMeet = true;

            // 카메라 쪽 다시 바라보도록 설정
            Vector3 dir = (PlayerTarget.position - transform.position).normalized;
            dir.y = 0;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }

            npcDialogBox.SetActive(false);
        }
    }

    void FollowPlayer()
    {
        if (PlayerTarget == null) return;

        // Vector3 targetPos = PlayerTarget.position - PlayerTarget.forward * followDistance;
        Vector3 offset = PlayerTarget.right * followDistance;
        Vector3 targetPos = PlayerTarget.position + offset;
        targetPos.y = transform.position.y + followHeight;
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