using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class StartButtonAction : MonoBehaviour
{
    [Header("레벨 선택 패널")]
    public Canvas levelSelectCanvas;

    [Header("잠글 이동 컴포넌트(선택)")]
    public MonoBehaviour continuousMoveProvider; // ContinuousMoveProviderBase 파생
    public MonoBehaviour snapTurnProvider;       // SnapTurnProviderBase 파생(선택)

    [Header("플레이어 이동(선택)")]
    public Transform playerRig;       // XR Origin Transform
    public Transform startAnchor;     // Start 누르면 서 있을 기준 위치(보드/패널 앞)
    public bool keepRigY = true;      // true면 XR Origin의 현재 Y(키/바닥 높이) 유지
    public bool matchYRotation = true;// true면 앵커의 Y회전으로 바라보게

    [Header("시작 버튼이 포함된 캔버스(선택: 숨김)")]
    public Canvas rootCanvasToHide;

    [Header("시작 후 콜백(레벨 선택 열기 등)")]
    public UnityEvent onStarted;

    bool started;
    Button btn;

    void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OnClicked);
    }

    void OnDestroy()
    {
        if (btn) btn.onClick.RemoveListener(OnClicked);
    }

    void OnClicked()
    {
        if (started) return;
        started = true;

        // 0) 플레이어 위치/방향 이동 (AIInteraction과 동일한 로직)
        if (playerRig && startAnchor)
        {
            Vector3 targetPos = playerRig.position;
            targetPos.x = startAnchor.position.x;
            targetPos.z = startAnchor.position.z;
            if (!keepRigY) targetPos.y = startAnchor.position.y;

            // CharacterController가 있으면 잠깐 비활성 후 이동(권장)
            var cc = playerRig.GetComponent<CharacterController>();
            if (cc && cc.enabled) { cc.enabled = false; playerRig.position = targetPos; cc.enabled = true; }
            else { playerRig.position = targetPos; }

            if (matchYRotation)
            {
                var e = playerRig.eulerAngles;
                e.y = startAnchor.eulerAngles.y;
                playerRig.eulerAngles = e;
            }
        }

        // 1) 이동/회전 비활성화
        if (continuousMoveProvider) continuousMoveProvider.enabled = false;
        if (snapTurnProvider) snapTurnProvider.enabled = false;

        // 2) 버튼 중복 입력 방지 및 Start 캔버스 숨김(선택)
        btn.interactable = false;
        if (rootCanvasToHide) rootCanvasToHide.enabled = false;

        // 3) 레벨 선택 패널 표시
        if (levelSelectCanvas)
        {
            levelSelectCanvas.gameObject.SetActive(true);
            levelSelectCanvas.enabled = true;
        }

        // 4) 후속 콜백
        onStarted?.Invoke();

        Debug.Log("[StartButtonAction] Moved to startAnchor, locked locomotion, and opened level select.");
    }

    public void ResetState()
    {
        started = false;
        if (btn) btn.interactable = true;
        if (rootCanvasToHide) rootCanvasToHide.enabled = true;
    }
}
