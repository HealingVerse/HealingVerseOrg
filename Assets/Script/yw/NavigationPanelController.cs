using UnityEngine;
using UnityEngine.UI;


public class NavigationPanelController : MonoBehaviour
{

    //컴포넌트
    public GameObject InventoryUI;
    public QuestionPanelController QuestionPanelController;
    public Button nextButton;
    public Button backButton;
    public Button endButton;
    public PlayerDataTest playerData;
    
    //Toggle들
    public Toggle[] toggles;
    public Text[] toggleText;

    //section 별 포인트
    private int EEPoint;
    private int CYPoint;
    private int PAPoint;

    //설문 선택지 저장 배열
    private int[] selectedPointArray;

    //섹션 분할 변수
    private int seperateSection;

    void Start()
    {

        endButton.gameObject.SetActive(false);

        for (int i = 0; i < toggles.Length; i++)
        {
            int index = i;
            toggles[i].isOn = false;
            toggles[i].onValueChanged.AddListener((bool isOn) => OnToggleChanged(index, isOn));
        }

        EEPoint = 0;
        CYPoint = 0;
        PAPoint = 0;

        selectedPointArray = new int[15];

        for (int i = 0; i < selectedPointArray.Length; i++) selectedPointArray[i] = -1;

        seperateSection = 1;

        nextButton.onClick.AddListener(OnNextButtonClicked);
        backButton.onClick.AddListener(OnBackButtonClicked);
        endButton.onClick.AddListener(OnEndButtonclicked);
    }

    public void OnNextButtonClicked()
    {
        if (seperateSection >= 15)
        {
            return;
        }

        QuestionPanelController.setText(true);
        seperateSection++;

        if (seperateSection == 10) switchText();

        ClearAllToggles();
        if (selectedPointArray[seperateSection - 1] != -1) { 
            if(seperateSection >= 10)
            {
                toggles[6 - (selectedPointArray[seperateSection -1])].SetIsOnWithoutNotify(true);
            }
            else
            {
                toggles[selectedPointArray[seperateSection - 1]].SetIsOnWithoutNotify(true);
            }
        }
    }

    public void OnBackButtonClicked()
    {

        if (seperateSection <= 1)
        {
            return;
        }

        QuestionPanelController.setText(false);
        seperateSection--;

        if (seperateSection == 9) switchText();

        ClearAllToggles();
        if (selectedPointArray[seperateSection - 1] != -1)
        {
            if (seperateSection >= 10)
            {
                toggles[6 - (selectedPointArray[seperateSection - 1])].SetIsOnWithoutNotify(true);
            }
            else
            {
                toggles[selectedPointArray[seperateSection - 1]].SetIsOnWithoutNotify(true);
            }
        }
    }

    public void OnEndButtonclicked()
    {
        InventoryUI.SetActive(false);

        for(int i = 0; i < selectedPointArray.Length; i++)
        {
            if (i <= 4)
            {
                EEPoint += selectedPointArray[i];
            }
            else if (i <= 8)
            {
                CYPoint += selectedPointArray[i];
            }
            else {
                PAPoint += selectedPointArray[i];
            }
        }

        //playerData.SetUserScore(EEPoint, CYPoint, PAPoint);
        //SettingsUIManager.Instance.AppearSettings();
        //PlayerMoveLogic.Instance.CanMove();

        Debug.Log($"EE Point : {EEPoint:F2}");
        Debug.Log($"CY Point : {CYPoint:F2}");
        Debug.Log($"PA Point : {PAPoint:F2}");
    }

    public void OnToggleChanged(int index, bool isOn)
    {
        int score = index;

        if(isOn)
        {
            for (int i = 0; i < toggles.Length; i++)
            {
                if (i != index) toggles[i].SetIsOnWithoutNotify(false);
            }

            if (seperateSection >= 1 && seperateSection <= 5)
            {
                selectedPointArray[seperateSection - 1] = score;
            }

            else if(seperateSection >= 6 && seperateSection <= 9)
            {
                selectedPointArray[seperateSection - 1] = score;
            }

            else {
                selectedPointArray[seperateSection - 1] = (6 - score);
            }
        }

        else
        {
            if (seperateSection >= 1 && seperateSection <= 5)
            {
                selectedPointArray[seperateSection - 1] = -1;
            }

            else if (seperateSection >= 6 && seperateSection <= 9)
            {
                selectedPointArray[seperateSection - 1] = -1;
            }

            else
            {
                selectedPointArray[seperateSection - 1] = -1;
            }
        }

        if (AllQuestionsAnswered())
        {
            endButton.gameObject.SetActive(true);
        }
        else
        {
            endButton.gameObject.SetActive(false);
        }
    }

    public void switchText()
    {
        string tempText;

        for (int i = 0; i < toggleText.Length / 2; i++)
        {
            tempText = toggleText[i].text;
            toggleText[i].text = toggleText[toggleText.Length-1-i].text;
            toggleText[toggleText.Length-1-i].text = tempText;
        }
    }

    private void ClearAllToggles()
    {
        for (int i = 0; i < toggles.Length; i++)
        {
            toggles[i].SetIsOnWithoutNotify(false); // 이벤트 호출 없이 상태만 해제
        }
    }

    private bool AllQuestionsAnswered()
    {
        for (int i = 0; i < selectedPointArray.Length; i++)
        {
            if (selectedPointArray[i] == -1)
                return false;
        }
        return true;
    }
}