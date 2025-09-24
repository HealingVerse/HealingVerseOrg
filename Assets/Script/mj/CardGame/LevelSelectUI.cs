using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class LevelSelectUI : MonoBehaviour
{
    [Header("Level Buttons (순서대로 1→n)")]
    public Button[] levelButtons;
    public GameObject[] lockOverlays;      // 선택
    public TMP_Text totalScoreText;        // "누적 점수: XXXX"

    [Header("데이터")]
    public PlayerDataTest playerData;      // 드래그

    [Header("선택된 레벨 콜백")]
    public UnityEvent<int> onLevelSelected;

    void Awake()
    {
        // 버튼 리스너는 한 번만 등록 (인덱스 캡처 주의)
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int level = i + 1;
            var btn = levelButtons[i];
            if (!btn) continue;
            btn.onClick.AddListener(() => Select(level));
        }
    }

    void OnEnable()
    {
        UpdateTotalScore();
        ApplyUnlockState();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        OnEnable(); // 강제 갱신
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void UpdateTotalScore()
    {
        int totalScore = 0;
        if (playerData) totalScore = Mathf.Max(0, playerData.GetGameScore());
        if (totalScoreText) totalScoreText.text = $"누적 점수: {totalScore}";
    }

    void ApplyUnlockState()
    {
        // 저장 소스: PlayerDataTest 우선, 없으면 PlayerPrefs 폴백
        int highest =
            playerData ? Mathf.Max(1, playerData.GetGameLevel())
                       : PlayerPrefs.GetInt("highestUnlockedLevel", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int level = i + 1;
            bool unlocked = level <= highest;

            var btn = levelButtons[i];
            if (btn) btn.interactable = unlocked;

            if (lockOverlays != null && i < lockOverlays.Length && lockOverlays[i])
                lockOverlays[i].SetActive(!unlocked);

            // (선택) 라벨에 Locked suffix
            var label = btn ? btn.GetComponentInChildren<TMP_Text>() : null;
            if (label) label.text = unlocked ? $"Level {level}" : $"Level {level} (Locked)";
        }
    }

    void Select(int level)
    {
        Debug.Log($"[LevelSelectUI] Level {level} selected.");
        onLevelSelected?.Invoke(level); // 인스펙터/코드 어디서든 구독 가능
        // 필요 시 Hide(); 호출
    }
}
