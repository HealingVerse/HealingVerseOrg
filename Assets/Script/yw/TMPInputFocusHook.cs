using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(TMP_InputField))]
public class TMPInputFocusHook : MonoBehaviour, IPointerDownHandler
{
    public KeyboardManager manager;
    TMP_InputField _field;

    void Awake() => _field = GetComponent<TMP_InputField>();

    public void OnPointerDown(PointerEventData e)
    {
        if (!manager) return;
        manager.ToggleFor(_field);  // 같은 필드면 닫기, 다른 필드면 전환+열기
    }
}
