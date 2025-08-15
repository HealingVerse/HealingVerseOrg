using UnityEngine;

public class MainLobbyLightController : MonoBehaviour
{
    public static MainLobbyLightController Instance;
    public GameObject mainLight;
    void Start()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void ShowLight()
    {
        mainLight.SetActive(true);
    }

    public void HideLight()
    {
        mainLight.SetActive(false);
    }
}
