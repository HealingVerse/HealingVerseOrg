using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class VRScrollGrab : MonoBehaviour
{
    public ScrollRect scrollRect;
    public InputActionProperty triggerAction;
    public Transform rightHandTransform; // 오른손 컨트롤러 Transform

    private bool isGrabbing = false;
    private float previousY = 0f;

    void OnEnable()
    {
        triggerAction.action.Enable();
    }

    void OnDisable()
    {
        triggerAction.action.Disable();
    }

    void Update()
    {
        if (triggerAction.action.WasPressedThisFrame())
        {
            isGrabbing = true;
            previousY = rightHandTransform.position.y;
        }
        else if (triggerAction.action.WasReleasedThisFrame())
        {
            isGrabbing = false;
        }

        if (isGrabbing)
        {
            float currentY = rightHandTransform.position.y;
            float deltaY = currentY - previousY;

            scrollRect.verticalNormalizedPosition += deltaY * 3f; // 감도 조절
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition);

            previousY = currentY; // 기준점 갱신
        }
    }
}
