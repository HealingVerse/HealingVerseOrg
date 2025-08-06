using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;
using UnityEngine.UI;
public class GoogleSTT : MonoBehaviour
{
    public string googleApiKey = "AIzaSyAGK9TIcNHwGST-JRd-azyNbrM1yxwMJpU"; // 여기에 키 삽입
    public Text transcriptTextUI;

    public IEnumerator RecognizeSpeech(AudioClip clip)
    {
        byte[] wavData = WavUtility.FromAudioClip(clip);
        string base64Audio = System.Convert.ToBase64String(wavData);

        string jsonBody = $@"
        {{
            'config': {{
                'encoding': 'LINEAR16',
                'sampleRateHertz': 16000,
                'languageCode': 'ko-KR'
            }},
            'audio': {{
                'content': '{base64Audio}'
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

        string transcript = ExtractTranscriptFromJson(www.downloadHandler.text);

        Debug.Log($"STT 결과: {transcript}");

        if (transcriptTextUI != null)
            transcriptTextUI.text = transcript;
    }
    private string ExtractTranscriptFromJson(string json)
    {
        // 실제 JSON 파싱 구조는 여기에 맞춰 구현
        return "예시 텍스트"; // 임시로 테스트용
    }
}
