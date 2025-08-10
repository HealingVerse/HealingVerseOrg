using UnityEngine;
using TMPro;

public class MainLobbyUIManager : MonoBehaviour
{
    public static MainLobbyUIManager Instance;
    public PlayerDataTest playerData;
    public GameObject lobbyUI;
    private TextMeshProUGUI lobbyText;

    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            Debug.LogWarning("Singleton Error");
        }
        if (lobbyUI != null)
        {
            lobbyText = lobbyUI.GetComponentInChildren<TextMeshProUGUI>();
            // UI에 표시
            string joined = string.Join(", ", playerData.recommendedContents);
            lobbyText.text = $"{playerData.GetUserId()}님의 추천 콘텐츠 : [{joined}]";
        }
    }

    public void UpdateLobbyUI()
    {
        if (lobbyUI != null)
        {
            lobbyUI.SetActive(true);
            // UI에 표시
            string joined = string.Join(", ", playerData.recommendedContents);
            lobbyText.text = $"{playerData.GetUserId()}님의 추천 콘텐츠 : [{joined}]";
            // lobbyUI.SetActive(false);
        }
    }

    public void ShowLobbyUI()
    {
        if (lobbyUI != null)
        {
            lobbyUI.SetActive(true);
            // UI에 표시
            string joined = string.Join(", ", playerData.recommendedContents);
            lobbyText.text = $"{playerData.GetUserId()}님의 추천 콘텐츠 : [{joined}]";
        }
    }
    public void HideLobbyUI()
    {
        lobbyUI.SetActive(false);
    }
}
