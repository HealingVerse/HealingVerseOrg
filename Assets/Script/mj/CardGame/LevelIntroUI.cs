using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 레벨 설정값을 제공하는 DB가 있다고 가정: pairCount, timeLimit, hintCount 필드
public class LevelIntroUI : MonoBehaviour
{
    [Header("Refs")]
    public Canvas levelSelectCanvas;   // 레벨 선택 캔버스
    public Canvas levelIntroCanvas;    // 자기 자신(LevelIntroCanvas)
    public ScriptableObject levelConfigDB; // 실제 타입으로 교체: 예) LevelConfigDB
    public TMP_Text titleText;
    public TMP_Text detailText;
    public Button startButton;
    public Button backButton;

    public PlayUIController pui;

    int selectedLevel = 1;

    void Awake()
    {
        if (startButton) startButton.onClick.AddListener(OnStart);
        if (backButton) backButton.onClick.AddListener(OnBack);
    }

    // LevelSelectUI.onLevelSelected(int)에서 이 메서드를 호출하게 연결
    public void ShowForLevel(int level)
    {
        selectedLevel = Mathf.Max(1, level);

        // DB에서 정보 읽기 (너의 실제 API에 맞춰 아래만 바꿔줘)
        // 예시:
        // var cfg = ((LevelConfigDB)levelConfigDB).Get(selectedLevel);
        // int pairs = cfg.pairCount;
        // int time  = Mathf.RoundToInt(cfg.timeLimit);
        // int hints = cfg.hintCount;

        // 임시 값(당장 DB 없으면 우선 테스트용으로 표시)
        int pairs = 4 + (selectedLevel - 1) * 2;
        int time = new int[] { 60, 85, 110, 140 }[Mathf.Clamp(selectedLevel - 1, 0, 3)];
        int hints = new int[] { 2, 2, 1, 1 }[Mathf.Clamp(selectedLevel - 1, 0, 3)];
        int count = pairs * 2;
        if (titleText) titleText.text = $"Level {selectedLevel}";
        if (detailText) detailText.text = $"카드 수: {count}개({pairs}쌍)\n시간: {time}초\n힌트: {hints}개";

        if (levelSelectCanvas)
        {
            levelSelectCanvas.enabled = false;
            levelSelectCanvas.gameObject.SetActive(false);
        }
        if (levelIntroCanvas)
        {
            levelIntroCanvas.gameObject.SetActive(true);
            levelIntroCanvas.enabled = true;
        }
    }

    void OnBack()
    {
        if (levelIntroCanvas)
        {
            levelIntroCanvas.enabled = false;
            levelIntroCanvas.gameObject.SetActive(false);
        }
        if (levelSelectCanvas)
        {
            levelSelectCanvas.gameObject.SetActive(true);
            levelSelectCanvas.enabled = true;
        }
    }
    void OnStart()
    {
        Debug.Log($"[LevelIntroUI] Start Level {selectedLevel}");

        // 1) 선택 레벨의 값 계산 (표 그대로)
        int pairs = 4 + (selectedLevel - 1) * 2;
        int time = new int[] { 60, 85, 110, 140 }[Mathf.Clamp(selectedLevel - 1, 0, 3)];
        int hints = new int[] { 2, 2, 1, 1 }[Mathf.Clamp(selectedLevel - 1, 0, 3)];

        // 2) GameFlow로 전달: (level, pairCount, time)
        if (GameFlowManager.Instance != null)
            GameFlowManager.Instance.StartLevel(selectedLevel, pairs, time);

        // 3) 인트로 닫기
        if (levelIntroCanvas) levelIntroCanvas.gameObject.SetActive(false);

        // 4) HUD 초기화 (네가 쓰는 PlayUIController 기준)
        if (pui)
        {
            pui.SetScore(0);
            pui.SetStreak(0);
            pui.SetHints(hints);
            pui.Show();
        }
    }


    public int GetSelectedLevel() => selectedLevel;
}
