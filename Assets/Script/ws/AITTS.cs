using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using System;
using System.IO;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine.UI;

public class AITTS : MonoBehaviour
{
    public AudioSource audioSource;
    public GameObject aiDialogBox;
    public GameObject loadingImg;
    private TextMeshProUGUI aiText;
    public Button startTalkBtn;
    public Button endAIBtn;
    private string apiKey = "AIzaSyAGK9TIcNHwGST-JRd-azyNbrM1yxwMJpU";

    void Awake()
    {
        aiText = aiDialogBox.GetComponentInChildren<TextMeshProUGUI>();
    }

    public void StartTTS(string inputText)
    {
        loadingImg.SetActive(false);
        if (ControllAIAnimation.Instance != null)
            ControllAIAnimation.Instance.IdleAnim();
        StartCoroutine(SpeakSentences(inputText));
    }

    private IEnumerator SpeakSentences(string inputText)
    {
        // ".", "?", "!" 뒤에 올 수 있는 따옴표와 공백/줄바꿈을 기준으로 문장을 나누는 정규식
        string[] sentences = Regex.Split(inputText, "(?<=[.!?]['\"”’\"]?)(?:\\s+|\\n+)");

        foreach (string sentence in sentences)
        {
            string trimmed = sentence.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                yield return StartCoroutine(RequestTTS(trimmed));
            }
        }

        Debug.Log("모든 문장 음성 출력 완료됨");
        // 자막 말풍선 비활성화, 녹음 버튼 활성화
        startTalkBtn.gameObject.SetActive(true);
        endAIBtn.gameObject.SetActive(true);
        aiDialogBox.SetActive(false);
        // ControllAIAnimation.Instance.IdleAnim();
    }

    IEnumerator RequestTTS(string inputText)
    {
        string url = $"https://texttospeech.googleapis.com/v1/text:synthesize?key={apiKey}";

        /*
        Google TTS API에 전달할 JSON 데이터입니다
        {   input.text: 변환하고 싶은 텍스트
            voice.languageCode: 언어 코드 (ko-KR = 한국어)
            voice.name: 목소리 종류 (Standard-A는 여성 기본 음성)
            audioEncoding: MP3로 음성을 요청
        }
        */
        string jsonData = @"{
            ""input"": { ""text"": """ + inputText + @""" },
            ""voice"": { ""languageCode"": ""ko-KR"", ""name"": ""ko-KR-Standard-A"" },
            ""audioConfig"": { ""audioEncoding"": ""MP3"", ""speakingRate"": 1.2 }
        }";

        // Unity에서 HTTP POST 요청을 준비하는 부분으로 JSON 데이터를 byte 배열로 바꿔서 uploadHandler에 넣고 Content-Type을 application/json으로 설정
        UnityWebRequest www = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");

        // 네트워크 요청이 끝날 때까지 기다림
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            // audioContent라는 base64 문자열을 JSON에서 파싱, base64 문자열을 byte 배열로 디코딩
            // audioContent는 base64로 인코딩된 MP3 음성 데이터
            // audioBytes는 base64 → byte[]로 디코딩한 결과지만, 현재 구조에선 사용되지 않음 (파일 저장 시 사용 가능)
            string base64Audio = JsonUtility.FromJson<TTSResponse>(www.downloadHandler.text).audioContent;
            byte[] audioBytes = Convert.FromBase64String(base64Audio);

            // 1. 파일 저장
            string filePath = Path.Combine(Application.persistentDataPath, "tts_audio.mp3");
            File.WriteAllBytes(filePath, audioBytes);

            // 2. 저장한 파일을 AudioClip으로 로딩
            using (UnityWebRequest clipRequest = UnityWebRequestMultimedia.GetAudioClip("file://" + filePath, AudioType.MPEG))
            {
                yield return clipRequest.SendWebRequest();

                if (clipRequest.result == UnityWebRequest.Result.Success)
                {
                    AudioClip clip = DownloadHandlerAudioClip.GetContent(clipRequest);
                    audioSource.clip = clip;
                    aiText.text = InsertLineBreaks(inputText);
                    aiDialogBox.SetActive(true);
                    audioSource.Play();
                    yield return WaitForAudioEndAndDeleteFile(filePath);
                }
                else
                {
                    Debug.LogError("Clip Load Error: " + clipRequest.error);
                }
            }
        }
        else
        {
            Debug.LogError("TTS Error: " + www.error);
        }
    }

    // 재생된 오디오가 종료되었는지 확인하는 코루틴으로 오디오가 종료되면 오디오 파일 삭제
    IEnumerator WaitForAudioEndAndDeleteFile(string filePath)
    {
        while (audioSource.isPlaying)
        {
            yield return null;
        }

        Debug.Log("TTS 음성 재생 완료됨");

        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Debug.Log("TTS 파일 삭제 완료됨: " + filePath);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("파일 삭제 실패: " + ex.Message);
        }
    }

    // 35자 기준으로 강제 줄바꿈
    public string InsertLineBreaks(string input)
    {
        StringBuilder sb = new StringBuilder();
        int count = 0;
        int maxCharsPerLine = 35;

        foreach (char c in input)
        {
            sb.Append(c);
            count++;

            if (count >= maxCharsPerLine && char.IsWhiteSpace(c))
            {
                sb.Append('\n');
                count = 0;
            }
        }

        return sb.ToString();
    }

    // 해당 클래스를 직렬화(serialize) 가능한 클래스로 만들겠다는 뜻
    // 직렬화 => 객체 → 저장 가능한 형태(텍스트, JSON 등)로 변환하는 과정
    // 역직렬화(deserialize) => JSON → 객체로 변환
    [Serializable]
    public class TTSResponse
    {
        public string audioContent;
    }
}