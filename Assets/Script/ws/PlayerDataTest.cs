using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public class PlayerDataTest : MonoBehaviour
{
    public List<string> completedContents = new List<string>();
    public List<string> allContents = new List<string> { "자연 산책", "명상", "AI 상담", "성취감 게임" };

    public List<string> recommendedContents = new List<string>();
    public double scoreEE = 0; // 정서적 소진 점수
    public double scoreCY = 0; // 냉소 점수
    public double scorePA = 0; // 직무 효능감 점수
    private string userID = "코드부기";
    public bool HasCompletedContent(string content) => completedContents.Contains(content);
    public bool AllContentsCompleted() => completedContents.Count >= allContents.Count;

    public StatusManager StatusManager;

    public void SetUserId(string id)
    {
        userID = id;
        MainLobbyUIManager.Instance.UpdateLobbyUI();
    }

    public string GetUserId() { return userID; }

    public void SetUserScore(double ee, double cy, double pa)
    {
        scoreEE = Math.Round(ee / 5, 2, MidpointRounding.AwayFromZero);
        scoreCY = Math.Round(cy / 4, 2, MidpointRounding.AwayFromZero);
        scorePA = Math.Round(pa / 6, 2, MidpointRounding.AwayFromZero);
        CheckRecommendedContent();
        //MainLobbyUIManager.Instance.UpdateLobbyUI();
        StatusManager.SetScoreAndNotice(scoreEE, scoreCY, scorePA);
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

        if (count == 0)
            recommendedContents.Add("자연산책");
        else if (count > 2)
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
}