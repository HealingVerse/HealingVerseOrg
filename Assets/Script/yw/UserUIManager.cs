using UnityEngine;
using UnityEngine.UI;

public class UserUIManager : MonoBehaviour
{

    public Button GuideButton;
    public Button MapButton;

    [SerializeField] private GameObject[] Maps;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        for(int i = 0; i < Maps.Length; i++)
        {
            Maps[i].SetActive(false);
        }

        MapButton.onClick.AddListener(OnClickMapButton);
        GuideButton.onClick.AddListener(OnClickGuideButton);
    }

    public void OnClickGuideButton()
    {
    
    }
    
    public void OnClickMapButton()
    {
        for(int i = 0; i < Maps.Length; i++)
        {
            Maps[i].SetActive(!Maps[i].activeSelf);
        }
    }
}
