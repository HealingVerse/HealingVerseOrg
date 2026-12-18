using UnityEngine;
using UnityEngine.UI;

public class SignUpManager : MonoBehaviour
{

    public Button SignUpButton;
    public Button CheckDuplicatedIDButton;
    
    void Start()
    {
        SignUpButton.onClick.AddListener(OnClickSignUpButton);
    }

    public void OnClickSignUpButton()
    {
        // 여기다가 db api 연결
    }
    
}
