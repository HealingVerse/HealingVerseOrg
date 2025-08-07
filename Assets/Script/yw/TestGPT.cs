using UnityEngine;
using UnityEngine.UI;

public class TestGPT : MonoBehaviour
{
    public Button TestButton;
    public NLPManager NlpManager;
    private string SttMessage = "gpt api에 대해서 설명해줘";

    void Start()
    {
        TestButton.onClick.AddListener(OnClickTestButton);
    }

    public void OnClickTestButton()
    {
        NlpManager.SendMessageToGPT(SttMessage, (response) =>
        {
            Debug.Log("GPT 응답: " + response);
        });
    }
}
