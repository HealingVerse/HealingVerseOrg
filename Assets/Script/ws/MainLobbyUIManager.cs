using UnityEngine;
using TMPro;

public class MainLobbyUIManager : MonoBehaviour
{
    public static MainLobbyUIManager Instance;
    public PlayerDataTest platerData;
    public GameObject lobbyUI;
    private TextMeshProUGUI lobbyText;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogWarning("Singleton Error");
        }
    }

    void Start()
    {
        if (lobbyUI != null)
        {
            lobbyText = lobbyUI.GetComponentInChildren<TextMeshProUGUI>();
            // UI에 표시
            string joined = string.Join(", ", platerData.recommendedContents);
            lobbyText.text = $"{platerData.GetUserId()}님의 추천 콘텐츠 : [{joined}]";
        }
    }

    public void ShowLobbyUI()
    {
        if (lobbyUI != null)
        {
            lobbyUI.SetActive(true);
            // UI에 표시
            string joined = string.Join(", ", platerData.recommendedContents);
            lobbyText.text = $"{platerData.GetUserId()}님의 추천 콘텐츠 : [{joined}]";
            lobbyUI.SetActive(false);
        }
    }
    public void HideLobbyUI()
    {
        lobbyUI.SetActive(false);
    }
}
