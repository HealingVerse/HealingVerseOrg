using UnityEngine;
using System.Threading.Tasks;
using TMPro;

public class LoginSystem : MonoBehaviour
{
    public TMP_InputField email;
    public TMP_InputField password;
    public TMP_InputField nickname;
    public TMP_InputField logInEmail;
    public TMP_InputField logInPassword;
    public PlayerDataTest playerData;
    public GameObject signInUI;
    public GameObject signUpUI;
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

        email.text = "";
        password.text = "";
        nickname.text = "";

        string result = await AuthService.Instance.Register(e, p, n);

        if (result == null)
        { // 성공
            Debug.Log("회원가입 성공!");
            signInUI.SetActive(true);
            signUpUI.SetActive(false);
        }
        else
        { // 실패
            Debug.LogError("회원가입 실패 " + result);
            StartCoroutine(LoginNoticeManager.Instance.Pop(result));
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

        logInEmail.text = "";
        logInPassword.text = "";

        if (result == null)
        { // 성공
            Debug.Log("로그인 성공!");
            string nickname = await UserDataLoader.Instance.LoadNickname();
            if (nickname != null)
                playerData.SetUserId(nickname);
            int? level = await UserDataLoader.Instance.LoadGameLevel();
            if (level != null)
                playerData.SetGameLevel(level.Value);
            int? total = await UserDataLoader.Instance.LoadGameTotalScore();
            if (total != null)
                playerData.SetGameScore(total.Value);
            logInUI.SetActive(false);
            logOutUI.SetActive(true);
            LoginUiManager.Instance.AfterLogin();
            bool isSurvey = await UserDataLoader.Instance.IsTimeToSurvey();
            if (isSurvey)
            {   // 설문 진행 시작
                Debug.Log("설문 진행해야 될 시기입니다.");
                SurveyUIManager.Instance.GoToSurvey();
            }
            else
            {   // 최근 점수 로드
                bool getReceunt = await UserDataLoader.Instance.GetRecentScore();
                if (getReceunt)
                {
                    playerData.SetUserScore(UserDataLoader.Instance.GetcurrentSurveyScoreEE(),
                    UserDataLoader.Instance.GetcurrentSurveyScoreCY(),
                    UserDataLoader.Instance.GetcurrentSurveyScorePA());
                }
                LoginSurveyTransportManager.Instance.Transport("Main");
            }
        }
        else
        { // 실패
            StartCoroutine(LoginNoticeManager.Instance.Pop(result));
            Debug.LogError("로그인 실패 " + result);
        }
    }
    public void OnLogoutButtonClicked()
    {
        _ = LogOut();
    }
    public async Task LogOut()
    {
        // 로그아웃할 때 게임 관련된 데이터 DB에 저장
        await UserDataLoader.Instance.SaveGameLevel(playerData.GetGameLevel());
        await UserDataLoader.Instance.SaveGameTotalScore(playerData.GetGameScore());
        AuthService.Instance.LogOut();
        playerData.InitData();
        LoginSurveyTransportManager.Instance.Transport("Login");
        OptionManager.Instance.HideOption();
    }
}
