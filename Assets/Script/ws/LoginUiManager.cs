using UnityEngine;

public class LoginUiManager : MonoBehaviour
{
    public static LoginUiManager Instance;
    public GameObject optionUi;
    public GameObject optionLoginUi;
    public GameObject backBtn;
    public GameObject optionMainUi;
    public GameObject keyboard;

    void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AfterLogin()
    {
        optionLoginUi.SetActive(false);
        optionMainUi.SetActive(true);
        backBtn.SetActive(false);
        optionUi.SetActive(false);
        keyboard.SetActive(false);
    }
}