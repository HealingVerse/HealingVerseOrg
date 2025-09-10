using UnityEngine;
using TMPro;

public class PlayUIController : MonoBehaviour
{
    [Header("Refs")]
    public GameFlowManager flow;      // GameManager의 GameFlowManager 할당
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text streakText;
    public TMP_Text hintText;

    void Update()
    {
        if (!flow || !flow.isPlaying) return;

        int sec = Mathf.CeilToInt(flow.remainingTime);
        if (timerText) timerText.text = $"시간: {sec}초";
    }

    public void SetScore(int v)
    {
        if (scoreText) scoreText.text = $"점수: {v}";
    }

    public void SetStreak(int v)
    {
        if (streakText) streakText.text = $"연속 성공: {v}";
    }

    public void SetHints(int v)
    {
        if (hintText) hintText.text = $"힌트: {v}개";
    }

    public void Show() { gameObject.SetActive(true); }
    public void Hide() { gameObject.SetActive(false); }
}