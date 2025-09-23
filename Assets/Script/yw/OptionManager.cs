using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class OptionManager : MonoBehaviour
{
    [SerializeField] private GameObject Option;
    [SerializeField] private Button soundButton;
    [SerializeField] private Button backButton;
    [SerializeField] private ContentManager content;
    [SerializeField] private InputActionProperty vrSettingButton;

    // Option/Content/OptionMain 아래의 실제 오브젝트로 드래그
    [SerializeField] private GameObject loginUI;     // OptionMain/Login
    [SerializeField] private GameObject inventoryUI; // OptionMain/Inventory

    void Awake()
    {
        backButton.gameObject.SetActive(false);
    }

    void Start()
    {
        Option.SetActive(false);
        RefreshAuthUIs(); // 시작 시 한 번 상태 동기화
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || vrSettingButton.action.WasPressedThisFrame())
            ToggleSettings();
    }

    public void ToggleSettings()
    {
        bool willShow = !Option.activeSelf;
        Option.SetActive(willShow);

        if (willShow)
        {
            Open(ContentManager.Option.Main); // 열릴 때 메인 탭
            RefreshAuthUIs();                 // 열리는 순간 로그인 상태 반영
        }
    }

    void OnEnable()
    {
        soundButton.onClick.AddListener(() => Open(ContentManager.Option.Sound));
        backButton.onClick.AddListener(() => Open(ContentManager.Option.Main));
    }

    void OnDisable()
    {
        soundButton.onClick.RemoveAllListeners();
        backButton.onClick.RemoveAllListeners();
    }

    private void Open(ContentManager.Option opt)
    {
        content.Show(opt);
        backButton.gameObject.SetActive(opt != ContentManager.Option.Main);

        if (opt == ContentManager.Option.Main)
            RefreshAuthUIs(); // 메인 탭일 때만 동기화
    }

    // ★ 핵심: 로그인 여부만으로 두 UI를 토글
    private void RefreshAuthUIs()
    {
        bool loggedIn = (AuthService.Instance != null) && AuthService.Instance.IsLoggedIn();
        loginUI.SetActive(loggedIn);
        inventoryUI.SetActive(loggedIn);
    }
}
