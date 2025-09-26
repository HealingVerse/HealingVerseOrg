using UnityEngine;

public class SurveyUIManager : MonoBehaviour
{
    public static SurveyUIManager Instance;
    public GameObject surveyUi;
    public GameObject optionUi;

    void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void GoToSurvey()
    {
        surveyUi.SetActive(true);
        optionUi.SetActive(false);
    }
}