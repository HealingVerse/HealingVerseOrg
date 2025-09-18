using UnityEngine;

public class LoginUiManager : MonoBehaviour
{
    public static LoginUiManager Instance;
    //[SerializeField] private GameObject optionUi;
    [SerializeField] private GameObject optionLoginUi;
    [SerializeField] private GameObject backBtn;
    [SerializeField] private GameObject optionMainUi;
    [SerializeField] private GameObject keyboard;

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
        //optionUi.SetActive(false);
        keyboard.SetActive(false);
    }
}