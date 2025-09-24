using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class OptionManager : MonoBehaviour
{
    public static OptionManager Instance;
    [SerializeField] private GameObject Option;
    [SerializeField] private Button soundButton;
    [SerializeField] private Button backButton;
    [SerializeField] private ContentManager content;
    [SerializeField] private InputActionProperty vrSettingButton;

    // Option/Content/OptionMain �Ʒ��� ���� ������Ʈ�� �巡��
    [SerializeField] private GameObject loginUI;     // OptionMain/Login
    [SerializeField] private GameObject inventoryUI; // OptionMain/Inventory

    void Awake()
    {
        backButton.gameObject.SetActive(false);
        if (Instance == null) Instance = this;
        else Destroy(this);
    }

    void Start()
    {
        Option.SetActive(false);
        RefreshAuthUIs(); // ���� �� �� �� ���� ����ȭ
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
            Open(ContentManager.Option.Main); // ���� �� ���� ��
            RefreshAuthUIs();                 // ������ ���� �α��� ���� �ݿ�
        }
    }

    public void HideOption()
    {
        Option.SetActive(false);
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
            RefreshAuthUIs(); // ���� ���� ���� ����ȭ
    }

    // �� �ٽ�: �α��� ���θ����� �� UI�� ���
    private void RefreshAuthUIs()
    {
        bool loggedIn = (AuthService.Instance != null) && AuthService.Instance.IsLoggedIn();
        // loginUI.SetActive(loggedIn);
        inventoryUI.SetActive(loggedIn);
    }
}
