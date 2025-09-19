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

    private void Start()
    {
        Option.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) ToggleSettings();
        else if (vrSettingButton.action.WasPressedThisFrame()) ToggleSettings(); 
    }

    public void ToggleSettings()
    {
        bool willShow = !Option.activeSelf;
        Option.SetActive(willShow);

        // 열 때만 초기화해서 Main 보이기 + 뒤로가기 버튼 숨김
        if (willShow)
        {
            Open(ContentManager.Option.Main);
        }
    }

    void OnEnable()
    {
        soundButton.onClick.AddListener(() => Open(ContentManager.Option.Sound));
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
