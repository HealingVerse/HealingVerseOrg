using UnityEngine;

public class GameDataTest : MonoBehaviour
{
    public int score;
    public int level;
    public PlayerDataTest player;

    public void setScore()
    {
        Debug.Log("테스트 진행");
        player.SetGameLevel(level);
        player.SetGameScore(score);
    }
}
