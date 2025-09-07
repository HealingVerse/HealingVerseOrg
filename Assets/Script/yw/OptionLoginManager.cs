using UnityEngine;
using UnityEngine.UI;

public class OptionLoginManager : MonoBehaviour
{

    [Header("Login Control")]
    [SerializeField] public Button SignUpbutton;
    [SerializeField] public Button Backbutton;

    [Header("Login Panel")]
    [SerializeField] public GameObject SignIn;
    [SerializeField] public GameObject SignUp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SignIn.SetActive(true);
        SignUp.SetActive(false);

        SignUpbutton.onClick.AddListener(OnClickSignUpButton);
        Backbutton.onClick.AddListener(OnClickBackButton);
    }

    public void OnClickSignUpButton()
    {
        SignIn.SetActive(false);
        SignUp.SetActive(true);
    }

    public void OnClickBackButton()
    {
        SignIn.SetActive(true);
        SignUp.SetActive(false);
    }
}
