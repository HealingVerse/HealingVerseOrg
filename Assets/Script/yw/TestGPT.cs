using UnityEngine;
using UnityEngine.UI;

public class TestGPT : MonoBehaviour
{
    public Button TestButton;
    public NLPManager NlpManager;
    public string SttMessage;

    void Start()
    {
        TestButton.onClick.AddListener(OnClickTestButton);
    }

    public void OnClickTestButton()
    {
        NlpManager.SendMessageToGPT(SttMessage, (response) =>
        {
            Debug.Log("GPT ¿¿¥‰: " + response);
        });
    }
}
