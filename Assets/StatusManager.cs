using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatusManager : MonoBehaviour
{
    [Header("EE UI")]
    [SerializeField] private Image CountEE;              
    [SerializeField] private TextMeshProUGUI ScoreEEText;

    [Header("CY UI")]
    [SerializeField] private Image CountCY;
    [SerializeField] private TextMeshProUGUI ScoreCYText;

    [Header("PA UI")]
    [SerializeField] private Image CountPA;
    [SerializeField] private TextMeshProUGUI ScorePAText;

    [SerializeField] public PlayerDataTest PlayerDataTest;

    public double ScoreEE;
    public double ScoreCY;
    public double ScorePA;

    public void SetScore(double scoreEE, double scoreCY, double scorePA)
    {
        this.ScoreEE = scoreEE;
        this.ScoreCY = scoreCY;
        this.ScorePA = scorePA;
    }

    public void FillGraphForScore()
    {
        // 0~6 → 0~1 정규화
        float normalizeEE = (float)(ScoreEE / 6f);
        float normalizeCY = (float)(ScoreCY / 6f);
        float normalizePA = (float)(ScorePA / 6f);

        // fillAmount 적용
        CountEE.fillAmount = normalizeEE;
        CountCY.fillAmount = normalizeCY;
        CountPA.fillAmount = normalizePA;

        // 텍스트 표시도 같이 업데이트
        ScoreEEText.text = $"{ScoreEE:F2}";
        ScoreCYText.text = $"{ScoreCY:F2}";
        ScorePAText.text = $"{ScorePA:F2}";
    }
}
