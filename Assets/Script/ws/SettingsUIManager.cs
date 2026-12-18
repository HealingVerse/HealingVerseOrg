using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class SettingsUIManager : MonoBehaviour
{
    public static SettingsUIManager Instance;
    public GameObject settingsPanel;
    public TextMeshProUGUI settingText;
    public PlayerDataTest playerData;
    [SerializeField] InputActionProperty vrSettingButton;

    /*void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        if (settingsPanel.activeSelf) settingsPanel.SetActive(false);
    }*/

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) ToggleSettings();
        else if(vrSettingButton.action.WasPressedThisFrame()) ToggleSettings();
    }

    public void ToggleSettings()
    {
        bool isActive = settingsPanel.activeSelf;
        settingsPanel.SetActive(!isActive);

        if (!isActive) UpdateScoreDescription(); // 설정창을 켤 때만 설명 업데이트
    }

    public void AppearSettings()
    {
        UpdateScoreDescription();
        settingsPanel.SetActive(true);
    }

    private void UpdateScoreDescription()
    {
        string desc = ScoreAnalysis(playerData);
        settingText.text = desc;
    }

    private string ScoreAnalysis(PlayerDataTest data)
    {
        // 점수 분석 예시
        string result = "* CutOff : 정서적 소진 3.71점 이상, 냉소 3.56점 이상, 직무 효능감 3.98점 이상\n\n";
        result += $"{data.GetUserId()}님의 점수 : [ 정서적 소진 : {data.scoreEE}점 ], [ 냉소 : {data.scoreCY}점 ], [ 직무 효능감 : {data.scorePA}점 ]\n";
        result += "\n본 설문은 한국판 번아웃 진단 도구(K-MBI-GS)를 기반으로, 과학적 기준에 따라 정서 상태를 분석합니다.\n";
        result += "다음은 정서적 소진, 냉소, 직무 효능감 3가지 영역으로 구분됩니다\n";
        result += "\n경미한 증상형(3가지 영역에서 모두 안정)\n\t큰 번아웃은 없지만, 정기적인 정서 관리로 균형을 유지하세요.\n";
        result += "\n정서적 탈진형(정서적 소진 위험)\n\t지속적인 피로와 무기력함을 느끼고 있어요. 휴식과 에너지원이 필요합니다.\n";
        result += "\n탈인격화형(냉소 위험)\n\t타인이나 일에 감정적으로 거리감을 느끼고 있어요. 따뜻한 소통이 회복에 도움이 됩니다.\n";
        result += "\n성취감 저하형(직무 효능감 위험)\n\t내 일이 의미 없게 느껴지고, 자신감이 낮아지고 있어요. 작은 성취를 통해 회복해보세요.\n";
        result += "\n고강도 번아웃형(모든 영역에서 위험)\n\t모든 영역에서 번아웃 정도가 심해요. 전문가의 도움과 꾸준한 회복 루틴이 필요합니다.\n";
        return result;
    }
}
