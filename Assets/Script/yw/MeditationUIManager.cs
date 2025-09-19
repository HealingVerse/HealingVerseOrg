using UnityEngine;
using UnityEngine.InputSystem;
using static ContentManager;

public class MeditationUIManager : MonoBehaviour
{
    public static MeditationUIManager Instance;
    [SerializeField] private GameObject MeditationUI;
    //[SerializeField] InputActionProperty vrSettingButton;

    private bool isEnabled;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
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
        //else if (vrSettingButton.action.WasPressedThisFrame()) ToggleSettings();
    }

    public void ToggleSettings()
    {
        bool isActive = MeditationUI.activeSelf;
        MeditationUI.SetActive(!isActive);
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
