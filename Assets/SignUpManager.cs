using UnityEngine;
using UnityEngine.UI;

public class SignUpManager : MonoBehaviour
{

    public Button SignUpButton;
    public Button CheckDuplicatedIDButton;
    
    void Start()
    {
        SignUpButton.onClick.AddListener(OnClickSignUpButton);
        CheckDuplicatedIDButton.onClick.AddListener(OnClickCheckDuplicatedIDButton);
    }

    public void OnClickSignUpButton()
    {
        // 여기다가 db api 연결
    }

    public void OnClickCheckDuplicatedIDButton()
    {
        // 여기다가 db api 연결
    }
}
