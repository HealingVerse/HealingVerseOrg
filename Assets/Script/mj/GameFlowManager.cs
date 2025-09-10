using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance; // 싱글톤 흉내, 어디서든 접근 편하게

    public int currentLevel;
    public float remainingTime;
    public bool isPlaying = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void StartLevel(int level, float timeLimit)
    {
        currentLevel = level;
        remainingTime = timeLimit;
        isPlaying = true;

        Debug.Log($"[GameFlow] Level {level} 시작, 제한 시간 {timeLimit}초");
    }

    void Update()
    {
        if (!isPlaying) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            isPlaying = false;
            Debug.Log("[GameFlow] TIME OVER");
        }
    }
}
