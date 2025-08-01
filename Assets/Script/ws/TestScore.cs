using UnityEngine;

public class TestScore : MonoBehaviour
{
    public double testScoreEE = 0; // 정서적 소진 점수
    public double tsetScoreCY = 0; // 냉소 점수
    public double testScorePA = 0; // 직무 효능감 점수
    public string testUserId;
    public PlayerDataTest playerData;
    void Start()
    {
        playerData.SetUserId(testUserId);
        playerData.SetUserScore(testScoreEE, tsetScoreCY, testScorePA);
    }
}
