using UnityEngine;
using UnityEngine.UI;

public class ButtonColorChange : MonoBehaviour
{
    private Button btn;
    private Image img;
    private Color originalColor;

    void Start()
    {
        btn = GetComponent<Button>();
        img = GetComponent<Image>();

        if (img != null)
            originalColor = img.color;

        if (btn != null)
            btn.onClick.AddListener(ChangeColor);
    }

    void ChangeColor()
    {
        if (img != null)
            img.color = Color.white;
    }

    public void ResetColor()
    {
        if (img != null)
            img.color = originalColor;
    }
}
