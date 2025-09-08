using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public class StartButtonAction : MonoBehaviour
{
    [Header("잠글 이동 컴포넌트 할당(선택)")]
    public MonoBehaviour continuousMoveProvider; // ContinuousMoveProviderBase 파생
    public MonoBehaviour snapTurnProvider;       // SnapTurnProviderBase 파생(선택)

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

        // 미리 할당 안 했으면 자동 탐색(씬에 1개만 있다고 가정)
        if (!continuousMoveProvider)
            continuousMoveProvider = FindObjectOfType<ContinuousMoveProviderBase>(true) as MonoBehaviour;
        if (!snapTurnProvider)
            snapTurnProvider = FindObjectOfType<SnapTurnProviderBase>(true) as MonoBehaviour;

        if (continuousMoveProvider) continuousMoveProvider.enabled = false;
        if (snapTurnProvider) snapTurnProvider.enabled = false;

        // 버튼 중복 입력 방지
        btn.interactable = false;

        // 시작 버튼 캔버스 숨김(선택)
        if (rootCanvasToHide) rootCanvasToHide.enabled = false;

        // 다음 단계(레벨 선택 열기 등) 호출
        onStarted?.Invoke();

        Debug.Log("[StartButtonAction] Locomotion disabled and start invoked.");
    }
    public void ResetState()
    {
        started = false;
        if (btn) btn.interactable = true;
        if (rootCanvasToHide) rootCanvasToHide.enabled = true; // 시작 캔버스 다시 보이게
    }

}
