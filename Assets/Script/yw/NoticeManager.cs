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

    private double ScoreEE;
    private double ScoreCY;
    private double ScorePA;
    private double CutOffEE;
    private double CutOffCY;
    private double CutOffPA;
    private int OverCutOffCount;

    [SerializeField] private Sprite defaultInformationImage;
    [SerializeField] private Sprite ClickedInformationImage;
    Image buttonImage;

    void Start()
    {
        InformationButton.onClick.AddListener(OnClickInformationButton);

        buttonImage = InformationButton.GetComponent<Image>();
        buttonImage.sprite = defaultInformationImage;

        CutOffEE = 3.71;
        CutOffCY = 3.56;
        CutOffPA = 3.98;

        if (EffectEE != null) EffectEE.gameObject.SetActive(false);
        if (EffectCY != null) EffectCY.gameObject.SetActive(false);
        if (EffectPA != null) EffectPA.gameObject.SetActive(false);
    }

    public void SetScoreAndNotice(double scoreEE, double scoreCY, double scorePA, int OverCutOffCount)
    {
        this.ScoreEE = scoreEE;
        this.ScoreCY = scoreCY;
        this.ScorePA = scorePA;
        this.OverCutOffCount = OverCutOffCount;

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

        // SubUI Update 파트
        UpdateSubUI();
    }

    public void OnClickInformationButton()
    {
        if (InformationPanel != null)
        {
            InformationPanel.SetActive(!InformationPanel.activeSelf);
        }

        if (buttonImage.sprite == defaultInformationImage) buttonImage.sprite = ClickedInformationImage;
        else buttonImage.sprite = defaultInformationImage;
    }

    public void UpdateSubUI()
    {
        if (SubUIText == null) return;

        // 유형-추천-점수-컷오프 매핑
        var dims = new List<(string type, string rec, double score, double cut)>
    {
        ("정서적 탈진",   "명상",       ScoreEE, CutOffEE),
        ("냉소",         "AI 상담",    ScoreCY, CutOffCY),
        ("직무 효능감 저하", "성취감 게임", ScorePA, CutOffPA),
    };

        // 3개 모두 초과(고강도)
        if (OverCutOffCount >= 3)
        {
            SubUIText.text = "번아웃 유형 : 고강도 번아웃    추천 콘텐츠 : 전문가 상담";
            return;
        }

        // 0개(경미): 컷오프에 가장 근접한 영역의 '가벼운' 추천 제시
        if (OverCutOffCount < 1)
        {
            SubUIText.text = "번아웃 유형 : 경미    추천 콘텐츠 : 자율선택";
            return;
        }

        // 컷오프 이상인 항목만 추림
        var active = dims.Where(d => d.score >= d.cut).ToList();

        // 1개 초과
        if (active.Count == 1)
        {
            var a = active[0];
            SubUIText.text = $"번아웃 유형 : {a.type}    추천 콘텐츠 : {a.rec}";
            return;
        }

        // 2개 초과
        if (active.Count == 2)
        {
            const double EPS = 1e-4;

            bool tie = System.Math.Abs(active[0].score - active[1].score) <= EPS;

            if (tie)
            {
                // 동점이면 PlayerDataTest.recommendedContents의 순서를 따름
                List<string> order = (PlayerDataTest != null && PlayerDataTest.recommendedContents != null)
                    ? PlayerDataTest.recommendedContents
                    : new List<string>();

                // order에 없는 경우 대비: 현재 active의 순서를 fallback로 사용
                if (order.Count < 2)
                    order = active.Select(x => x.rec).ToList();

                active = active.OrderBy(x => order.IndexOf(x.rec)).ToList();
            }
            else
            {
                // 점수 높은 순
                active = active.OrderByDescending(x => x.score).ToList();
            }

            string types = string.Join("/", active.Select(x => x.type));
            string recs = string.Join("/", active.Select(x => x.rec));
            SubUIText.text = $"번아웃 유형 : {types}    추천 콘텐츠 : {recs}";
            return;
        }

        // 이외 예외상황(안 들어올 케이스지만 안전망)
        SubUIText.text = "번아웃 유형 : 경미    추천 콘텐츠 : 자율선택";
    }

}
