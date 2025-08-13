using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class WalkBtnController : MonoBehaviour
{
    public GameObject walkBtn;
    public InputActionProperty rightHandPrimaryButton;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            walkBtn.SetActive(!walkBtn.activeSelf);
        }
        else if (rightHandPrimaryButton.action.WasPressedThisFrame())
        {
            walkBtn.SetActive(!walkBtn.activeSelf);
        }
    }
}
