using UnityEngine;
using System.Threading.Tasks;
using Firebase;
using TMPro;

public class LoginSystem : MonoBehaviour
{
    public TMP_InputField email;
    public TMP_InputField password;
    public TMP_InputField nickname;
    public TMP_InputField logInEmail;
    public TMP_InputField logInPassword;
    public PlayerDataTest playerData;
    public GameObject logInUI;
    public GameObject logOutUI;

    // _ : 결과를 무시
    public void OnRegisterButtonClicked()
    {
        _ = Register();
    }
    public async Task Register()
    {
        string e = email.text + "@healing.verse";
        string p = password.text;
        string n = nickname.text;

        string result = await AuthService.Instance.Register(e, p, n);

        if (result == null)
        { // 성공
            Debug.Log("회원가입 성공!");
        }
        else
        { // 실패
            Debug.LogError("회원가입 실패 " + result);
        }
    }

    public void OnLoginButtonClicked()
    {
        _ = LogIn();
    }
    public async Task LogIn()
    {
        string e = logInEmail.text + "@healing.verse";
        string p = logInPassword.text;
        string result = await AuthService.Instance.LogIn(e, p);

        if (result == null)
        { // 성공
            Debug.Log("로그인 성공!");
            string nickname = await UserDataLoader.Instance.LoadNickname();
            if (nickname != null)
                playerData.SetUserId(nickname);
            logInUI.SetActive(false);
            logOutUI.SetActive(true);
        }
        else
        { // 실패
            Debug.LogError("로그인 실패 " + result);
        }
    }
    public void LogOut()
    {
        AuthService.Instance.LogOut();
        logInUI.SetActive(true);
        logOutUI.SetActive(false);
    }
}
