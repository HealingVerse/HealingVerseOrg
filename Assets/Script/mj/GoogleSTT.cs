using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;
using UnityEngine.UI;
public class GoogleSTT : MonoBehaviour
{
    private string googleApiKey = "AIzaSyAGK9TIcNHwGST-JRd-azyNbrM1yxwMJpU"; // 여기에 키 삽입
    public NLPManager nlp;

    public IEnumerator RecognizeSpeech(AudioClip clip)
    {
        byte[] wavData = WavUtility.FromAudioClip(clip);
        string base64Audio = System.Convert.ToBase64String(wavData);

        string jsonBody = $@"
        {{
            ""config"": {{
                ""encoding"": ""LINEAR16"",
                ""sampleRateHertz"": {clip.frequency},
                ""languageCode"": ""ko-KR""
            }},
            ""audio"": {{
                ""content"": ""{base64Audio}""
            }}
        }}";

        using UnityWebRequest www = new UnityWebRequest($"https://speech.googleapis.com/v1/speech:recognize?key={googleApiKey}", "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("STT 요청 실패: " + www.error);
        }
        else
        {
            Debug.Log("STT 응답: " + www.downloadHandler.text);
        }

        ExtractTranscriptFromJson(www.downloadHandler.text);
    }
    private void ExtractTranscriptFromJson(string json)
    {
        STTResponse response = JsonUtility.FromJson<STTResponse>(json);
        if (response.results != null && response.results.Length > 0)
        {
            if (response.results[0].alternatives != null && response.results[0].alternatives.Length > 0)
            {
                string responseSTT = response.results[0].alternatives[0].transcript;
                nlp.SendMessageToGPT(responseSTT, (response) =>
                {
                    Debug.Log("GPT 응답: " + response);
                });

                Debug.Log($"STT 결과: {responseSTT}");
            }
        }
    }

    [System.Serializable]
    public class STTAlternative
    {
        public string transcript;
        public float confidence;
    }

    [System.Serializable]
    public class STTResult
    {
        public STTAlternative[] alternatives;
    }

    [System.Serializable]
    public class STTResponse
    {
        public STTResult[] results;
    }
}