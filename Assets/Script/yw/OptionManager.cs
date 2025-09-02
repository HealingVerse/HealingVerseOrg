using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class OptionManager : MonoBehaviour
{
    [SerializeField] private GameObject Option;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button soundButton;
    [SerializeField] private Button inventoryButton;
    [SerializeField] private Button backButton;
    [SerializeField] private ContentManager content;   // 참조 드래그
    [SerializeField] InputActionProperty vrSettingButton;


    void Awake()
    {
        backButton.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) ToggleSettings();
        else if (vrSettingButton.action.WasPressedThisFrame()) ToggleSettings(); 
    }

    public void ToggleSettings()
    {
        bool isActive = Option.activeSelf;
        Option.SetActive(!isActive);

        //if (!isActive) UpdateScoreDescription(); // 설정창을 켤 때만 설명 업데이트
    }

    void OnEnable()
    {
        loginButton.onClick.AddListener(() => Open(ContentManager.Option.Login));
        soundButton.onClick.AddListener(() => Open(ContentManager.Option.Sound));
        inventoryButton.onClick.AddListener(() => Open(ContentManager.Option.Inventory));
        backButton.onClick.AddListener(() => Open(ContentManager.Option.Main));
    }

    void OnDisable()
    {
        loginButton.onClick.RemoveAllListeners();
        soundButton.onClick.RemoveAllListeners();
        inventoryButton.onClick.RemoveAllListeners();
        backButton.onClick.RemoveAllListeners();
    }

    private void Open(ContentManager.Option opt)
    {
        content.Show(opt);
        backButton.gameObject.SetActive(opt != ContentManager.Option.Main);
    }
}
