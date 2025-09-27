using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static ContentManager;

public class MeditationUIManager : MonoBehaviour
{
    public static MeditationUIManager Instance;
    public GameObject MeditationUI;
    public InputActionProperty rightHandPrimaryButton;
    public Button mainButton;

    private bool isEnabled;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        mainButton.onClick.AddListener(OnclickMainButton);
    }

    void Start()
    {
        MeditationUI.SetActive(false);
        isEnabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1) && isEnabled) ToggleSettings();
        else if (rightHandPrimaryButton.action.WasPressedThisFrame() && isEnabled) ToggleSettings();
    }

    public void ToggleSettings()
    {
        bool isActive = MeditationUI.activeSelf;
        MeditationUI.SetActive(!isActive);
    }

    private void OnclickMainButton()
    {
        ToggleSettings();
    }

    public void Hide()
    {
        MeditationUI.SetActive(false);
    }

    public void MeditationUIEnabled()
    {
        isEnabled = true;
    }

    public void MeditationUIDisabled()
    {
        isEnabled = false;
    }
}
