using UnityEngine;

public class AITTSTest : MonoBehaviour
{
    public AITTS tts;
    void Start()
    {
        string inputText = "요즘 잠은 잘 자고 있나요? 피곤하지는 않으세요? 혹시 고민이 있다면, 함께 이야기해봐요.";
        tts.StartTTS(inputText);
    }
}
