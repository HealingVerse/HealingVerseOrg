using UnityEngine;
using TMPro;
using System.Collections;

public class LoginNoticeManager : MonoBehaviour
{
    public static LoginNoticeManager Instance;
    public TextMeshProUGUI textUi;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);
    }

    public void show()
    {
        textUi.gameObject.SetActive(true);
    }

    public IEnumerator Pop(string msg)
    {
        textUi.text = msg;
        show();
        yield return new WaitForSeconds(2.0f);
        Hide();
    }

    public void Hide()
    {
        textUi.gameObject.SetActive(false);
    }
}
