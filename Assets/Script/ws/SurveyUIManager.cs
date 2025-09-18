using UnityEngine;

public class SurveyUIManager : MonoBehaviour
{
    public static SurveyUIManager Instance;
    public GameObject surveyUi;
    public GameObject optionUi;
    public GameObject keyboard;

    void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void GoToSurvey()
    {
        surveyUi.SetActive(true);
        optionUi.SetActive(false);
        keyboard.SetActive(false);
    }
}