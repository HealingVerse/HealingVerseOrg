using UnityEngine;
using System.Collections;
using UnityEngine.Android;
using UnityEngine.UI;
using TMPro;

public class MicRecorder : MonoBehaviour
{

    public string microphoneDevice;
    public int sampleRate = 16000;
    public int maxRecordTime = 100;

    private AudioClip recordedClip;
    private bool isRecording = false;
    public Button endAIBtn;
    public Button recordBtn;
    private TextMeshProUGUI btnText;
    public GameObject loadingImg;

    void Start()
    {
        btnText = recordBtn.GetComponentInChildren<TextMeshProUGUI>();
        // 런타임 마이크 권한 요청
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Debug.Log("마이크 권한이 없음. 요청 중...");
            Permission.RequestUserPermission(Permission.Microphone);
        }
        else
        {
            Debug.Log("마이크 권한 이미 허용됨.");
        }
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("[EditorTest] R 키로 ToggleRecording 호출");
            ToggleRecording();
        }
    }
    public void ToggleRecording()
    {
        Debug.Log("버튼 눌림: ToggleRecording() 호출됨"); // 이거 추가
        if (isRecording)
        {
            btnText.text = "말하기";
            StopRecording();
            loadingImg.SetActive(true);
            recordBtn.gameObject.SetActive(false);
            if (ControllAIAnimation.Instance != null)
                ControllAIAnimation.Instance.LoadingAnim();
        }
        else
        {
            btnText.text = "중지";
            StartRecording();
            endAIBtn.gameObject.SetActive(false);
        }
    }

    public void StartRecording()
    {
        if (isRecording) return;

        // 마이크 장치 목록 확인
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError(" 마이크 장치 없음");
            return;
        }

        microphoneDevice = Microphone.devices[0]; // ← 반드시 필드에 저장해야 함
        Debug.Log("사용 중인 마이크: " + microphoneDevice);


        // 녹음 시작
        recordedClip = Microphone.Start(microphoneDevice, false, maxRecordTime, sampleRate);
        if (recordedClip == null)
        {
            Debug.LogError("Microphone.Start() 실패! AudioClip 생성 안됨");
            return;
        }

        if (recordedClip == null)
        {
            Debug.LogError("녹음된 오디오 클립이 null입니다. Microphone.Start() 실패 가능성 있음");
            return;
        }

        isRecording = true;
        Debug.Log("녹음 시작 성공");

        StartCoroutine(CheckMicStatusRoutine());
    }

    public void StopRecording()
    {
        if (!isRecording) return;

        Debug.Log("녹음 종료");
        isRecording = false;

        StartCoroutine(StopAfterBufferReady(microphoneDevice));

    }

    public bool IsRecording()
    {
        return isRecording;
    }

    public AudioClip GetRecordedClip()
    {
        return recordedClip;
    }

    IEnumerator StopAfterBufferReady(string deviceName)
    {
        yield return new WaitForSeconds(0.5f); // 충분한 시간 대기

        int sampleLength = Microphone.GetPosition(deviceName);
        Debug.Log($"녹음 샘플 길이: {sampleLength}");

        if (sampleLength > 0)
        {
            float[] samples = new float[sampleLength * recordedClip.channels];
            recordedClip.GetData(samples, 0);

            AudioClip trimmedClip = AudioClip.Create("TrimmedClip", sampleLength, recordedClip.channels, recordedClip.frequency, false);
            trimmedClip.SetData(samples, 0);
            Debug.Log($"clip 길이: {trimmedClip.length}초, 샘플: {trimmedClip.samples}, 채널: {trimmedClip.channels}");
            Debug.Log("녹음 완료 및 클립 생성 성공");

            // Google STT 연동
            GoogleSTT stt = FindObjectOfType<GoogleSTT>();
            if (stt != null)
                StartCoroutine(stt.RecognizeSpeech(trimmedClip));
            else
                Debug.LogError("GoogleSTT 오브젝트가 씬에 없습니다!");
        }
        else
        {
            Debug.LogError("녹음 실패: 샘플 없음");
        }

        Microphone.End(deviceName);
    }

    IEnumerator CheckMicStatusRoutine()
    {
        while (isRecording)
        {
            yield return new WaitForSeconds(3f);
            int position = Microphone.GetPosition(microphoneDevice);
            Debug.Log(" 3초마다 확인 - 현재 마이크 샘플 위치: " + position);
        }
    }

}