using System.Collections.Generic;
using UnityEngine;

public class NpcDialogueData
{
    public enum SpecialDialogueType { None, ExpertRecommend, FinalThanks };
    public string GetSupportMessageFor(string content)
    {
        switch (content)
        {
            case "자연 산책":
                return "자연 산책 콘텐츠를 했구나\n자연 속에서 너 자신을 돌아보는 시간을 가졌구나.\n고요한 시간을 함께해서 좋았어.";
            case "명상":
                return "명상을 했구나\n잠시 숨을 고르고 스스로를 바라봤던 그 시간이,\n분명 너에게 힘이 되었을 거야.";
            case "AI 상담":
                return "AI 상담을 했구나\n너 주변에도 항상 널 응원해주는 친구가 있다는걸 잊지마.\n나도 항상 네 편이야!";
            case "성취감 게임":
                return "성취감 게임을 했구나\n이것봐 성공했잖아. 넌 모든 잘할 수 있어!\n너 스스로를 더 믿어도 괜찮아!";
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
            else
            {
                string joined = string.Join(", ", user.recommendedContents);
                return $"먼저 [{joined}] 콘텐츠부터 해보는 건 어때?\n너에게 맞춤 추천이야. 천천히 하나씩 즐겨봐~";
            }
        }
        else
        {
            string joined = string.Join(", ", remaining);
            return $"오늘 하루 [{joined}]\n콘텐츠가 남아 있어.\n하나 골라서 해보는 건 어때?";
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