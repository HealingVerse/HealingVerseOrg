using UnityEngine;
using UnityEngine.InputSystem;
using static ContentManager;

public class MeditationUIManager : MonoBehaviour
{
    [SerializeField] private GameObject MeditationUI;
    //[SerializeField] InputActionProperty vrSettingButton;

    void Start()
    {
        MeditationUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) ToggleSettings();
        //else if (vrSettingButton.action.WasPressedThisFrame()) ToggleSettings();
    }

    public void ToggleSettings()
    {
        bool isActive = MeditationUI.activeSelf;
        MeditationUI.SetActive(!isActive);
    }
}
