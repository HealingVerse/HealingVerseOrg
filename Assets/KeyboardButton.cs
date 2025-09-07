using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class KeyboardButton : MonoBehaviour
{
    public string fixedPayload;     // 비워두면 라벨(TMP_Text) 사용
    public KeyboardManager manager;
    void Awake()
    {
        var btn = GetComponent<Button>();
        btn.onClick.AddListener(() => {
            var payload = string.IsNullOrEmpty(fixedPayload)
                ? GetComponentInChildren<TMP_Text>(true)?.text
                : fixedPayload;
            if (!string.IsNullOrEmpty(payload)) manager.InputChar(payload);
        });
    }
}
