using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NoticeManager : MonoBehaviour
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

    [Header("Effect")]
    [SerializeField] public ParticleSystem EffectEE;
    [SerializeField] public ParticleSystem EffectCY;
    [SerializeField] public ParticleSystem EffectPA;

    [Header("Sub UI")]
    [SerializeField] public TextMeshProUGUI SubUIText;

    [Header("Player Data Test")]
    [SerializeField] public PlayerDataTest PlayerDataTest;

    [Header("Information UI")]
    [SerializeField] public Button InformationButton;
    [SerializeField] public GameObject InformationPanel;

    [Header("Scores")]
    public double ScoreEE;
    public double ScoreCY;
    public double ScorePA;

    public double CutOffEE;
    public double CutOffCY;
    public double CutOffPA;

    void Start()
    {
        InformationButton.onClick.AddListener(OnClickInformationButton);

        CutOffEE = 3.71;
        CutOffCY = 3.56;
        CutOffPA = 3.98;

        if (EffectEE != null) EffectEE.gameObject.SetActive(false);
        if (EffectCY != null) EffectCY.gameObject.SetActive(false);
        if (EffectPA != null) EffectPA.gameObject.SetActive(false);
    }

    public void SetScoreAndNotice(double scoreEE, double scoreCY, double scorePA)
    {
        this.ScoreEE = scoreEE;
        this.ScoreCY = scoreCY;
        this.ScorePA = scorePA;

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

        // 이펙트 제어 코드 추가 파트
        if (EffectEE != null)
        {
            if (ScoreEE >= CutOffEE) EffectEE.gameObject.SetActive(true);
            else EffectEE.gameObject.SetActive(false);
        }

        if (EffectCY != null)
        {
            if (ScoreCY >= CutOffCY) EffectCY.gameObject.SetActive(true);
            else EffectCY.gameObject.SetActive(false);
        }

        if (EffectPA != null)
        {
            if (ScorePA >= CutOffPA) EffectPA.gameObject.SetActive(true);
            else EffectPA.gameObject.SetActive(false);
        }

        UpdateSubUITextOneLine();
    }

    public void OnClickInformationButton()
    {
        if (InformationPanel != null)
        {
            InformationPanel.SetActive(!InformationPanel.activeSelf);
        }
    }

    private void UpdateSubUITextOneLine()
    {
        var dims = new List<(string key, string name, string rec, double score, double cut)>
    {
        ("EE","정서적 탈진","명상",         ScoreEE, CutOffEE),
        ("CY","냉소","AI 상담",             ScoreCY, CutOffCY),
        ("PA","직무 효능감 저하","성취형 게임", ScorePA, CutOffPA),
    };

        // 컷오프 이상 항목만
        var active = dims.Where(d => d.score >= d.cut).ToList();

        // ① 모두 미만이면 "경미"
        if (active.Count == 0)
        {
            SubUIText.text = "경미";
            return;
        }

        double eps = 1e-4;
        double maxDelta = active.Max(d => d.score - d.cut);

        // 공동 1위(동점) 그룹과 보조 그룹
        var primary = active.Where(d => (d.score - d.cut) >= maxDelta - eps).ToList();
        var secondary = active.Except(primary)
                              .OrderByDescending(d => d.score - d.cut)
                              .ToList();

        string JoinNames(IEnumerable<(string key, string name, string rec, double score, double cut)> list)
            => string.Join("/", list.Select(x => x.name));
        string JoinRecs(IEnumerable<(string key, string name, string rec, double score, double cut)> list)
            => string.Join("/", list.Select(x => x.rec));

        // ② 출력 (구분자 '·' 없이)
        if (active.Count == 1)
        {
            var p = active[0];
            SubUIText.text = $"유형: {p.name}  추천: {p.rec}";
            return;
        }

        // 공동 ‘주요’(동점) 있을 때
        if (primary.Count >= 2)
        {
            string text = $"주요: {JoinNames(primary)}  추천: {JoinRecs(primary)}";
            if (secondary.Count > 0)
                text += $"  보조: {JoinNames(secondary)}";
            SubUIText.text = text;
            return;
        }

        // 단일 ‘주요’ + 보조들
        var top = primary[0];
        if (secondary.Count == 1)
        {
            var s = secondary[0];
            SubUIText.text = $"주요: {top.name}  보조: {s.name}  추천: {top.rec}/{s.rec}";
        }
        else // 보조 2개(셋 다 초과)
        {
            SubUIText.text = $"주요: {top.name}  보조: {JoinNames(secondary)}  추천: {top.rec}/{JoinRecs(secondary)}";
        }
    }
}
