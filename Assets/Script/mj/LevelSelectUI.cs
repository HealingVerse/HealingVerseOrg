using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class LevelSelectUI : MonoBehaviour
{
    [Header("Level Buttons (순서대로 1→n)")]
    public Button[] levelButtons;

    [Header("선택된 레벨 콜백")]
    public UnityEvent<int> onLevelSelected;

    void OnEnable()
    {
        ApplyUnlockState();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        ApplyUnlockState();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void ApplyUnlockState()
    {
        int highest = PlayerPrefs.GetInt("highestUnlockedLevel", 1);
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int level = i + 1;
            bool unlocked = level <= highest;
            var btn = levelButtons[i];
            if (!btn) continue;

            btn.interactable = unlocked;

            // 버튼 라벨에 잠금 표시(선택): Text(TMP) 찾아서 갱신
            var label = btn.GetComponentInChildren<TMPro.TMP_Text>();
            if (label)
            {
                label.text = unlocked ? $"Level {level}" : $"Level {level} (Locked)";
            }

            // 중복 등록 방지 후 등록
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => Select(level));
        }
    }

    void Select(int level)
    {
        Debug.Log($"[LevelSelectUI] Level {level} selected.");
        onLevelSelected?.Invoke(level);
        // 다음 단계에서: Hide(); → 인트로 패널 열기로 연결 예정
    }
}
