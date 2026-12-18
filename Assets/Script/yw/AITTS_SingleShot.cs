using UnityEngine;
using UnityEngine.Networking;
using System.Text;
using System.Collections;

public class AITTS_SingleShot : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] string apiKey = "AIzaSyAGK9TIcNHwGST-JRd-azyNbrM1yxwMJpU";
    [SerializeField] string languageCode = "ko-KR";
    [SerializeField] string voiceName = "ko-KR-Standard-A";
    [SerializeField] float speakingRate = 1f;
    [SerializeField] float pitch = 0f;
    [SerializeField] bool logDetail = true;

    public bool IsSpeaking { get; private set; }

    [System.Serializable] class InputObj { public string text; }
    [System.Serializable] class VoiceObj { public string languageCode; public string name; }
    [System.Serializable] class AudioCfg { public string audioEncoding = "MP3"; public float speakingRate = 1f; public float pitch = 0f; }
    [System.Serializable] class Payload { public InputObj input; public VoiceObj voice; public AudioCfg audioConfig; }
    [System.Serializable] class TTSResponse { public string audioContent; }

    void Awake()
    {
        if (!audioSource) audioSource = GetComponent<AudioSource>();
    }

    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrEmpty(apiKey)) return;
        StopAllCoroutines();
        StartCoroutine(SpeakCo(text));
    }

    public void StopNow()
    {
        StopAllCoroutines();
        if (audioSource) audioSource.Stop();
        IsSpeaking = false;
    }

    IEnumerator SpeakCo(string text)
    {
        IsSpeaking = true;

        var payload = new Payload
        {
            input = new InputObj { text = text },
            voice = new VoiceObj { languageCode = languageCode, name = voiceName },
            audioConfig = new AudioCfg { audioEncoding = "MP3", speakingRate = speakingRate, pitch = pitch }
        };
        var json = JsonUtility.ToJson(payload);
        var url = "https://texttospeech.googleapis.com/v1/text:synthesize?key=" + apiKey;

        using (var req = new UnityWebRequest(url, "POST"))
        {
            var body = Encoding.UTF8.GetBytes(json);
            req.uploadHandler = new UploadHandlerRaw(body);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                if (logDetail) Debug.LogError("[TTS] HTTP Error: " + req.error);
                IsSpeaking = false; yield break;
            }

            var resp = JsonUtility.FromJson<TTSResponse>(req.downloadHandler.text);
            if (resp == null || string.IsNullOrEmpty(resp.audioContent))
            {
                if (logDetail) Debug.LogError("[TTS] Empty audioContent");
                IsSpeaking = false; yield break;
            }

            var bytes = System.Convert.FromBase64String(resp.audioContent);
            var path = System.IO.Path.Combine(Application.temporaryCachePath, System.Guid.NewGuid().ToString("N") + ".mp3");
            System.IO.File.WriteAllBytes(path, bytes);

            using (var clipReq = UnityWebRequestMultimedia.GetAudioClip("file://" + path, AudioType.MPEG))
            {
                yield return clipReq.SendWebRequest();
                if (clipReq.result != UnityWebRequest.Result.Success)
                {
                    if (logDetail) Debug.LogError("[TTS] Clip load error: " + clipReq.error);
                }
                else
                {
                    var clip = DownloadHandlerAudioClip.GetContent(clipReq);
                    if (audioSource != null && clip != null)
                    {
                        audioSource.clip = clip;
                        audioSource.Play();
                        if (logDetail) Debug.Log("[TTS] Play " + clip.length + "s");
                        while (audioSource.isPlaying) yield return null;
                    }
                }
            }
            try { if (System.IO.File.Exists(path)) System.IO.File.Delete(path); } catch { }
        }
        IsSpeaking = false;
    }
}
