using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelIntroUI : MonoBehaviour
{
    [Header("Refs")]
    public Canvas levelSelectCanvas;   // 레벨 선택 캔버스
    public Canvas levelIntroCanvas;    // 자기 자신(LevelIntroCanvas)
    public TMP_Text titleText;
    public TMP_Text detailText;
    public Button startButton;
    public Button backButton;

    public PlayUIController pui;

    int selectedLevel = 1;

    void Awake()
    {
        if (startButton) startButton.onClick.AddListener(OnStart);
        if (backButton) backButton.onClick.AddListener(OnBack);
    }

    // LevelSelectUI.onLevelSelected(int)에서 이 메서드를 호출하게 연결
    public void ShowForLevel(int level)
    {
        selectedLevel = Mathf.Max(1, level);

        //config에서 db없이 가져옴(프로토타입이므로 임시)
   
        int pairs = Config.GetPairs(selectedLevel);
        int time = Config.GetTime(selectedLevel);
        int hints = new int[] { 2, 2, 1, 1 }[Mathf.Clamp(selectedLevel - 1, 0, 3)];
        int count = pairs * 2;
        if (titleText) titleText.text = $"Level {selectedLevel}";
        if (detailText) detailText.text = $"카드 수: {count}개({pairs}쌍)\n시간: {time}초\n힌트: {hints}개";

        if (levelSelectCanvas)
        {
            levelSelectCanvas.enabled = false;
            levelSelectCanvas.gameObject.SetActive(false);
        }
        if (levelIntroCanvas)
        {
            levelIntroCanvas.gameObject.SetActive(true);
            levelIntroCanvas.enabled = true;
        }
    }

    void OnBack()
    {
        if (levelIntroCanvas)
        {
            levelIntroCanvas.enabled = false;
            levelIntroCanvas.gameObject.SetActive(false);
        }
        if (levelSelectCanvas)
        {
            levelSelectCanvas.gameObject.SetActive(true);
            levelSelectCanvas.enabled = true;
        }
    }
    void OnStart()
    {
        Debug.Log($"[LevelIntroUI] Start Level {selectedLevel}");

        var gm = GameFlowManager.Instance;
        if (gm != null && !gm.sessionLogged && gm.playerDataTest != null)
        {
            gm.playerDataTest.CompleteContent("성취감 게임"); // 세션 시작 시 1회
            gm.sessionLogged = true;
        }

        gm?.StartLevel(selectedLevel);

        if (levelIntroCanvas) levelIntroCanvas.gameObject.SetActive(false);

        if (pui)
        {
            pui.SetScore(0);
            pui.SetStreak(0);
            pui.Show();
        }
    }


    public int GetSelectedLevel() => selectedLevel;
}
