using UnityEngine;
using UnityEngine.UI;

public class UserUIManager : MonoBehaviour
{
    [Header("Guide Button")]
    [SerializeField] private Button GuideButton;

    [Header("Guide Object")]   
    [SerializeField] private GameObject GuideObject;

    void Awake()
    {
        GuideButton.onClick.AddListener(OnClickGuideButton);
        GuideObject.SetActive(false);
    }

    public void OnClickGuideButton()
    {
        bool isActive = GuideObject.activeSelf;
        GuideObject.SetActive(!isActive);
    }
}
