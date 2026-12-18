using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class ExitToStartAction : MonoBehaviour
{
    [Header("Locomotion (직접 할당)")]
    public ContinuousMoveProvider continuousMoveProvider;
    public SnapTurnProvider snapTurnProvider;

    [Header("UI Canvases (직접 할당)")]
    public Canvas startCanvas;
    public Canvas levelSelectCanvas;
    public Canvas levelIntroCanvas;
    public Canvas playHUDCanvas;
    public Canvas clearPanelCanvas;

    [Header("Refs")]
    public StartButtonAction startButtonAction;
    public GameFlowManager flow;

    public void ExitToStart()
    {
        if (GameFlowManager.Instance) GameFlowManager.Instance.ResetSessionLog();

        // 0) 타이머/코루틴/보드/패널 완전 중단 (GameFlow 쪽에 위임)
        flow?.AbortToStart();

        // 1) 이동/회전 복구
        if (continuousMoveProvider) continuousMoveProvider.enabled = true;
        if (snapTurnProvider) snapTurnProvider.enabled = true;

        // 2) UI 토글 (START만 보이게)
        SetActiveSafe(levelSelectCanvas, false);
        SetActiveSafe(levelIntroCanvas, false);
        SetActiveSafe(playHUDCanvas, false);
        SetActiveSafe(clearPanelCanvas, false);
        SetActiveSafe(startCanvas, true);

        // 3) START 버튼 상태 초기화
        if (startButtonAction) startButtonAction.ResetState();

        Debug.Log("[ExitToStartAction] Returned to START.");
    }

    void SetActiveSafe(Canvas cv, bool on)
    {
        if (!cv) return;
        cv.gameObject.SetActive(on);
        cv.enabled = on;
    }
}
