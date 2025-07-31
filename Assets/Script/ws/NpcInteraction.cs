using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

public class NpcInteraction : MonoBehaviour
{
    public Transform[] waypoints;
    public float moveSpeed = 0.3f;
    public float rotationSpeed = 5f;
    public float arriveThreshold = 0.2f;

    public GameObject npcDialogBox;         // 말풍선
    private TextMeshProUGUI npcText;        // 말풍선 안의 텍스트
    private Animator anim;
    public Rob11ColorManager robotColorManager;
    public EmotionChanger emotionChanger;
    public InputActionProperty rightHandPrimaryButton;

    public float maxInteractDistance = 4.0f;  // 이 거리 이내에서만 반응

    private int currentTargetIndex = 0;
    private bool isPaused = false;
    private bool wasBeingLookedAt = false;
    private bool firstMeet = true;
    private bool isTalking = false;

    void Start()
    {
        anim = GetComponent<Animator>();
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
        if (isTalking) return;
        CheckForPlayerLook();

        if (!isPaused)
        {
            MoveAlongWaypoints();
        }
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
            isPaused = true;
            wasBeingLookedAt = true;

            npcDialogBox.SetActive(true);
            npcText.text = "힐링이 잘되고 있나?";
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
                GetComponent<NpcDialogueManager>().StartDialogue();
            }
            else if (rightHandPrimaryButton.action.WasPressedThisFrame())
            {
                GetComponent<NpcDialogueManager>().StartDialogue();
            }
        }
        else if (!isNowLooking && wasBeingLookedAt)
        {
            // 더 이상 안 바라볼 때
            isPaused = false;
            wasBeingLookedAt = false;
            firstMeet = true;

            npcDialogBox.SetActive(false);
        }
    }

    void MoveAlongWaypoints()
    {
        if (waypoints.Length == 0) return;

        resetEmo();

        Transform target = waypoints[currentTargetIndex];

        float distanceToTarget = Vector3.Distance(transform.position, target.position);

        if (distanceToTarget < arriveThreshold)
        {
            // 도착 처리
            transform.position = target.position; // 정확히 위치 정렬
            moveSpeed = 0.01f;

            // 회전 중단: 이미 도착했으므로 방향을 다시 잡을 필요 없음
            currentTargetIndex = (currentTargetIndex + 1) % waypoints.Length;

            anim.SetFloat("Speed", 0f);
            anim.SetBool("Win", true);
            setEmotion(1);
            return; // 도착했으면 아래 코드 실행 안 함
        }

        moveSpeed = 0.3f;

        // 이동
        Vector3 direction = (target.position - transform.position).normalized;
        Vector3 flatDirection = new Vector3(direction.x, 0, direction.z);

        transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);

        // 회전 (도착 전일 때만)
        if (flatDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(flatDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }

        // 애니메이션
        anim.SetFloat("Speed", 1f);
        anim.SetFloat("Side", 0);
        anim.SetFloat("run", 0);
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