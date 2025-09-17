using UnityEngine;

public class FailPanelUI : MonoBehaviour
{
    public void OnRestart()
    {
        var gm = GameFlowManager.Instance;
        if (!gm) return;
        gameObject.SetActive(false);
        // 레벨 재시작: 같은 레벨/쌍/시간으로 다시 시작 (원하면 시간 리셋값을 고정 테이블로)
        gm.StartLevel(gm.currentLevel, gm.pairCount, gm.remainingTime <= 0 ? gm.remainingTime + 60f : gm.remainingTime);
    }

    public ExitToStartAction exitAction;  // (있으면 연결)
    public void OnExitToStart()
    {
        if (exitAction) exitAction.ExitToStart();
    }
}
