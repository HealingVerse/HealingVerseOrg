using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestionPanelController : MonoBehaviour
{
    public TextMeshProUGUI questionText;
    private int currentQuestionIndex;

    private List<string> questions = new List<string>()
        {
            "Q1. 내가 맡은 일을 하는 데 있어서 정서적으로 지쳐 있음을 느낀다.",
            "Q2. 직장일을 마치고 퇴근시에 완전히 지쳐있음을 느낀다.",
            "Q3. 아침에 일어나서 출근할 생각만 하면 피곤함을 느낀다.",
            "Q4. 하루종일 일하는 것이 나를 긴장시킨다.",
            "Q5. 내가 맡은 일을 수행하는데 있어서 완전히 지쳐있다.",
            "Q6. 현재 맡은 일을 시작한 이후로 직무에 대한 관심이 줄어들었다.",
            "Q7. 내가 맡은 일을 하는데 있어서 소극적이다.",
            "Q8. 나의 직무의 기여도에 대해서 더욱 냉소적으로 되었다.",
            "Q9. 나의 직무의 중요성이 의심스럽다.",
            "Q10. 나는 직무상에서 발생하는 문제들을 효과적으로 해결할 수 있다.",
            "Q11. 내가 현재 소속된 직장에 효과적인 기여를 하고 있다고 느낀다.",
            "Q12. 내가 생각할 때, 나는 일을 잘한다.",
            "Q13. 나는 직무상에서 무언가를 성취했을 때 기쁨을 느낀다.",
            "Q14. 나는 현재의 직무에서 가치 있는 많은 일들을 이루어왔다.",
            "Q15. 직무상에서, 나는 일들을 효과적으로 처리하고 있다는 자신감을 가지고 있다."
        };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentQuestionIndex = 0;
        questionText.text = questions[currentQuestionIndex];
    }

    public void setText(bool isNext)
    {
        if(isNext)
        {

            if (currentQuestionIndex >= questions.Count - 1)
                return;

            currentQuestionIndex++;
            questionText.text = questions[currentQuestionIndex];
        }
        else
        {

            if (currentQuestionIndex <= 0)
                return;

            currentQuestionIndex--;
            questionText.text = questions[currentQuestionIndex];
        }
    }

    public void ResetToFirst()
    {
        currentQuestionIndex = 0;
        questionText.text = questions[currentQuestionIndex];
    }
}