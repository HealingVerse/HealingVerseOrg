using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class PlayerDataTest : MonoBehaviour
{
    public List<string> completedContents = new List<string>();
    public List<string> allContents = new List<string> { "명상", "AI 상담", "성취감 게임" };

    public List<string> recommendedContents = new List<string>();
    public double scoreEE = 0; // 정서적 소진 점수
    public double scoreCY = 0; // 냉소 점수
    public double scorePA = 0; // 직무 효능감 점수
    private string userID = "코드부기";
    private int gameLevel;
    private int gameScore;
    private int OverCutOffCount;

    public NoticeManager NoticeManager;

    public bool HasCompletedContent(string content) => completedContents.Contains(content);
    public bool AllContentsCompleted() => completedContents.Count >= allContents.Count;

    public void SetUserId(string id)
    {
        userID = id;
        // MainLobbyUIManager.Instance.UpdateLobbyUI();
    }

    public string GetUserId() => userID;
    public void SetGameLevel(int level)
    {
        gameLevel = level;
        _ = UserDataLoader.Instance.SaveGameLevel(level);
    }
    public int GetGameLevel() => gameLevel;
    public void SetGameScore(int score)
    {
        gameScore = score;
        _ = UserDataLoader.Instance.SaveGameTotalScore(score);
    }
    public int GetGameScore() => gameScore;

    public void SetUserScore(double ee, double cy, double pa)
    {
        _ = ChartManager.Instance.DrawFirstPage();
        scoreEE = ee;
        scoreCY = cy;
        scorePA = pa;
        CheckRecommendedContent();
        NoticeManager.SetScoreAndNotice(scoreEE, scoreCY, scorePA, OverCutOffCount);
    }

    public void CheckRecommendedContent()
    {
        recommendedContents.Clear();

        bool addMeditation = (scoreEE >= 3.71);
        bool addAISession = (scoreCY >= 3.56);
        bool addAchievementGame = (scorePA >= 3.98);

        if (addMeditation) recommendedContents.Add("명상");
        if (addAISession) recommendedContents.Add("AI 상담");
        if (addAchievementGame) recommendedContents.Add("성취감 게임");

        int count = (addMeditation ? 1 : 0) + (addAISession ? 1 : 0) + (addAchievementGame ? 1 : 0);
        OverCutOffCount = count;

        if (count > 2)
        {
            recommendedContents.Clear();
            recommendedContents.Add("전문가 상담");
        }
    }

    public void CompleteContent(string content)
    {
        if (!completedContents.Contains(content))
            completedContents.Add(content);
    }

    public List<string> GetRemainingContents()
    {
        return allContents.Except(completedContents).ToList();
    }

    public void InitData()
    {
        completedContents = new List<string>();
        recommendedContents = new List<string>();
        scoreEE = 0;
        scoreCY = 0;
        scorePA = 0;
        userID = "코드부기";
        gameLevel = 0;
        gameScore = 0;
        OverCutOffCount = 0;
    }
}