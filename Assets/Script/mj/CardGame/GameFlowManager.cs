using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance; // 싱글톤 흉내, 어디서든 접근 편하게

    public int currentLevel;
    public int pairCount;
    public float remainingTime;
    public bool isPlaying = false;
    public BoardSpawner board;
    public PlayUIController hud;
    public float previewDuration = 2.0f; // 원하는 시간
    public Canvas clearPanel;
    public Canvas failPanel;

    Coroutine previewCo;         // 프리뷰 코루틴 핸들
    float currentTimeLimit;       // 이번 레벨의 원래 제한시간 저장(재시작용)

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void StartLevel(int level, int pairCount, float timeLimit)
    {

        // 이전 코루틴/상태 정리
        AbortSessionVisualOnly(); // 아래 메서드 호출로 잔여 UI/코루틴 정리


        currentLevel = level;
        this.pairCount = pairCount;   // 저장
        remainingTime = timeLimit;
        isPlaying = true;

        if (board) board.BuildGridPairs(pairCount);

        // 매칭 매니저 초기화
        MatchManager.Instance?.ResetForNewLevel();
        MatchManager.Instance?.SetInputLock(true); // 아래에 메서드 추가 안내

        isPlaying = false; // 프리뷰 동안 타이머 멈춤
        StartCoroutine(PreviewThenStart());
        Debug.Log($"[GameFlow] Level {level} 준비(프리뷰 {previewDuration}s) …");

        if (hud)
        {
            hud.SetScore(0);
            hud.SetStreak(0);
            // 레벨별 힌트 초기화 필요하면 여기서 hud.SetHints(x);
            hud.Show();
        }

        Debug.Log($"[GameFlow] Level {level} 시작, 쌍 {pairCount}, 시간 {timeLimit}초");
    }

    private System.Collections.IEnumerator PreviewThenStart()
    {
        // 1) 전부 앞면
        if (board != null)
            foreach (var c in board.cards) c.RevealInstant();

        yield return new WaitForSeconds(previewDuration);

        // 2) 전부 뒷면
        if (board != null)
            foreach (var c in board.cards) c.HideInstant();

        // 3) 게임 시작
        MatchManager.Instance?.SetInputLock(false);
        isPlaying = true;
        Debug.Log("[GameFlow] START!");
    }

    void Update()
    {
        if (!isPlaying) return;
        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            TimeOver();
        }
    }

    public void TimeOver()
    {
        isPlaying = false;
        MatchManager.Instance?.SetInputLock(true);

        // HUD/보드 정리
        if (hud) hud.Hide();
        if (board) board.Clear();

        // 실패 패널 표시
        if (failPanel) { failPanel.gameObject.SetActive(true); failPanel.enabled = true; }

        Debug.Log("[GameFlow] TIME OVER");
    }

    public void LevelClear()
    {
        isPlaying = false;
        MatchManager.Instance?.SetInputLock(true);
        Debug.Log("[GameFlow] LEVEL CLEAR!");

        if (hud) hud.Hide();

        if (board) board.Clear();

        if (clearPanel)
        {
            clearPanel.gameObject.SetActive(true);
            clearPanel.enabled = true;
        }

        // 점수, 남은 시간 등 표시
        var texts = clearPanel.GetComponentsInChildren<TMPro.TMP_Text>();
        foreach (var t in texts)
        {
            if (t.name == "Text_Time") t.text = $"남은 시간: {Mathf.CeilToInt(remainingTime)}초";
            if (t.name == "Text_Score") t.text = $"점수: {hud?.GetCurrentScore()}";
        }
        
            
    }

    public void AbortToStart()
    {
        // 코루틴/타이머 완전 종료
        if (previewCo != null) { StopCoroutine(previewCo); previewCo = null; }
        StopAllCoroutines(); // 안전망
        isPlaying = false;
        remainingTime = 0f;

        // 상호작용/보드/패널 정리
        MatchManager.Instance?.SetInputLock(true);
        hud?.Hide();
        board?.Clear();
        ShowCanvas(clearPanel, false);
        ShowCanvas(failPanel, false);
        Debug.Log("[GameFlow] Aborted to START.");
    }

    void AbortSessionVisualOnly()
    {
        if (previewCo != null) { StopCoroutine(previewCo); previewCo = null; }
        isPlaying = false;
        MatchManager.Instance?.SetInputLock(true);
        ShowCanvas(clearPanel, false);
        ShowCanvas(failPanel, false);
        // 보드/HUD는 새 레벨에서 다시 세팅되므로 여기선 생략 가능(원하면 board.Clear(), hud.Hide() 호출)
    }

    void ShowCanvas(Canvas cv, bool on)
    {
        if (!cv) return;
        cv.gameObject.SetActive(on);
        cv.enabled = on;
    }

    // 실패 패널에서 쓰는 재시작용(원레벨 시간으로)
    public void RestartCurrentLevel()
    {
        StartLevel(currentLevel, pairCount, currentTimeLimit);
    }


}
