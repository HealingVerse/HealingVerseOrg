using UnityEngine;

public class APIKey
{
    private string TextAndSpeechApiKey = "AIzaSyAGK9TIcNHwGST-JRd-azyNbrM1yxwMJpU";
    private string GPTApiKey = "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";

    public string GetTextAndSpeechKey()
    {
        return TextAndSpeechApiKey;
    }

    public string GetGPTKey()
    {
        return GPTApiKey;
    }
}
