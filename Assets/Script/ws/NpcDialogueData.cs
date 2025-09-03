using System.Collections.Generic;
using UnityEngine;

public class NpcDialogueData
{
    public enum SpecialDialogueType { None, ExpertRecommend, FinalThanks };
    public string GetSupportMessageFor(string content)
    {
        switch (content)
        {
            case "명상":
                return "명상을 했구나.\n호흡이 가장 편안했던 순간은 언제였는지 떠올려봐.\n그 감각을 오늘 하루에 한 번만 더 꺼내 쓰는 건 어때?";
            case "AI 상담":
                return "AI 상담을 했구나.\n대화 속에서 위로되거나 힘이 된 말이 있었을까?\n너는 혼자가 아니야, 나는 언제나 네 편이야.";
            case "성취감 게임":
                return "성취감 게임을 했구나.\n오늘 해낸 일 중 가장 뿌듯했던 순간을 떠올려봐.\n그 힘으로 내일은 한 걸음 더 나아가 보자.";
            default:
                return "좋은 콘텐츠를 해줬구나!\n계속 그렇게 너 자신을 돌봐줘!";
        }
    }

    public string GetFinalThanksMessage()
    {
        string[] endings = {
            "오늘 하루, 우리 콘텐츠를 전부 경험해줘서 정말 고마워.\n너 자신에게도 박수를 보내줘!",
            "모든 콘텐츠를 마쳤다니 멋지다! 지금의 너는 정말 대단해.",
            "이제는 나보다 네가 더 너 자신을 잘 돌볼 수 있을 거야.\n나도 계속 응원할게!"
        };
        return endings[Random.Range(0, endings.Length)];
    }

    public string GetRemainingRecommendationMessage(PlayerDataTest user, out SpecialDialogueType type)
    {
        type = SpecialDialogueType.None;
        List<string> remaining = user.GetRemainingContents();
        if (remaining.Count == 0)
        {
            type = SpecialDialogueType.FinalThanks;
            return GetFinalThanksMessage();
        }
        else if (user.completedContents.Count == 0)
        {
            if (user.recommendedContents.Count == 1 && user.recommendedContents[0] == "전문가 상담")
            {
                type = SpecialDialogueType.ExpertRecommend;
                return "지금 번아웃 정도가 꽤 심각한 것 같아...\n우리 콘텐츠도 즐겨보고, 전문가와의 상담도 꼭 고려해봐.";
            }
            else if (user.recommendedContents.Count == 0)
            {
                return "지금 번아웃 정도가 심각한 정도는 아니야.\n우리의 여러 콘텐츠를 즐기면서 너의 상태가 회복되길 바래!";
            }
            else
            {
                string joined = string.Join(", ", user.recommendedContents);
                return $"먼저 [{joined}] 콘텐츠부터 해보는 건 어때?\n너에게 맞춤 추천이야. 천천히 하나씩 즐겨봐~";
            }
        }
        else
        {
            string joined = string.Join(", ", remaining);
            return $"오늘 하루 [{joined}] 콘텐츠가 남아 있어.\n하나 골라서 해보는 건 어때?";
        }
    }

    public string GetRandomEncouragement()
    {
        string[] messages = {
            "오늘도 수고했어. 너는 충분히 잘하고 있어!",
            "내일도 힘내자. 내가 항상 옆에 있어줄게.",
            "하루하루, 너의 성장을 응원할게!",
            "네가 얼마나 멋진 사람인지 스스로 잊지 마!",
        };
        return messages[Random.Range(0, messages.Length)];
    }
}