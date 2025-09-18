using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class ExitToStartAction : MonoBehaviour
{
    [Header("Locomotion (직접 할당)")]
    public ContinuousMoveProvider continuousMoveProvider;   // 또는 ActionBasedContinuousMoveProvider
    public SnapTurnProvider snapTurnProvider;         // 또는 ActionBasedSnapTurnProvider

    [Header("UI Canvases (직접 할당)")]
    public Canvas startCanvas;        // START 버튼 있는 캔버스 (보이게)
    public Canvas levelSelectCanvas;  // 레벨 선택 (숨김)
    public Canvas levelIntroCanvas;   // 인트로 (숨김)
    public Canvas playHUDCanvas;      // HUD (숨김)
    public Canvas clearPanelCanvas;   // 클리어 패널 (숨김)

    [Header("Refs")]
    public StartButtonAction startButtonAction; // START 버튼 스크립트 (ResetState 호출)
    public BoardSpawner board;             // 보드 정리용
    public GameFlowManager flow;              // 타이머/상태 정리
    public MatchManager match;             // 선택/락 초기화


    /// <summary>
    /// 클리어/중단 등 어떤 상황에서든 "시작 화면"으로 되돌림
    /// </summary>
    public void ExitToStart()
    {
        flow?.AbortToStart();

        // 1) 이동/회전 복구
        if (continuousMoveProvider) continuousMoveProvider.enabled = true;
        if (snapTurnProvider) snapTurnProvider.enabled = true;

        // 2) 플레이 상태 정리
        if (flow)
        {
            flow.isPlaying = false;
            flow.remainingTime = 0f;
        }
        if (match) match.ResetForNewLevel(); // 선택/입력락/스트릭 리셋
        if (board) board.Clear();            // 생성된 카드 모두 삭제

        // 3) UI 토글
        SetActiveSafe(levelSelectCanvas, false);
        SetActiveSafe(levelIntroCanvas, false);
        SetActiveSafe(playHUDCanvas, false);
        SetActiveSafe(clearPanelCanvas, false);
        SetActiveSafe(startCanvas, true);

        // 4) START 버튼 상태 초기화
        if (startButtonAction) startButtonAction.ResetState();

        Debug.Log("[ExitToStartAction] Returned to START (locomotion restored, board cleared).");
    }

    void SetActiveSafe(Canvas cv, bool on)
    {
        if (!cv) return;
        cv.gameObject.SetActive(on);
        cv.enabled = on;
    }
}
