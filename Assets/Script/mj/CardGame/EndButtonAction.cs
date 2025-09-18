using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

[RequireComponent(typeof(Button))]
public class EndButtonAction : MonoBehaviour
{
    [Header("다시 켤 이동 컴포넌트(직접 할당 필수)")]
    public ContinuousMoveProvider continuousMoveProvider; // 또는 ActionBasedContinuousMoveProvider
    public SnapTurnProvider snapTurnProvider;       // 또는 ActionBasedSnapTurnProvider

    [Header("UI 캔버스")]
    public Canvas levelSelectCanvas; // 레벨선택 캔버스
    public Canvas startCanvas;       // START 버튼이 있는 캔버스

    [Header("START 버튼 스크립트")]
    public StartButtonAction startButtonAction;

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
        if (continuousMoveProvider) continuousMoveProvider.enabled = true;
        if (snapTurnProvider) snapTurnProvider.enabled = true;

        if (levelSelectCanvas) { levelSelectCanvas.enabled = false; levelSelectCanvas.gameObject.SetActive(false); }
        if (startCanvas) { startCanvas.gameObject.SetActive(true); startCanvas.enabled = true; }

        if (startButtonAction) startButtonAction.ResetState();

        Debug.Log("[EndButtonAction] Restored locomotion and returned to START.");
    }
}
