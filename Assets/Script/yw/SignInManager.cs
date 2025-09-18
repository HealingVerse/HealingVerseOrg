using UnityEngine;
using UnityEngine.UI;

public class SignInManager : MonoBehaviour
{
    public Button SignInButton;
    void Start()
    {
           SignInButton.onClick.AddListener(OnClickSignInButton);
    }

    public void OnClickSignInButton()
    {
        // 여기다가 db api 연결      
    }
}
