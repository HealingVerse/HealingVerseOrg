using UnityEngine;

public class MicRecorder : MonoBehaviour
{

    public string microphoneDevice;
    public int sampleRate = 16000;
    public int maxRecordTime = 100;

    private AudioClip recordedClip;
    private bool isRecording = false;

   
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
            StopRecording();
        else
            StartRecording();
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

        string mic = Microphone.devices[0];
        Debug.Log(" 사용 중인 마이크: " + mic);

        // 녹음 시작
        recordedClip = Microphone.Start(mic, false, maxRecordTime, sampleRate);
        if (recordedClip == null)
        {
            Debug.LogError("Microphone.Start() 실패! AudioClip 생성 안됨");
            return;
        }

        isRecording = true;
        Debug.Log("녹음 시작 성공");

    }

    public void StopRecording()
    {
        if (!isRecording) return;

        Debug.Log("녹음 종료");
        Microphone.End(microphoneDevice);
        isRecording = false;

        int recordedLength = Microphone.GetPosition(microphoneDevice);
        float[] samples = new float[recordedLength * recordedClip.channels];
        recordedClip.GetData(samples, 0);

        AudioClip trimmedClip = AudioClip.Create("TrimmedClip", recordedLength, recordedClip.channels, recordedClip.frequency, false);
        trimmedClip.SetData(samples, 0);

        Debug.Log("녹음 완료. 길이: " + recordedLength + " 샘플");

        GoogleSTT stt = FindObjectOfType<GoogleSTT>();
        if (stt == null)
        {
            Debug.LogError("GoogleSTT 오브젝트가 씬에 없습니다!");
            return;
        }
        StartCoroutine(stt.RecognizeSpeech(trimmedClip));
    }

    public bool IsRecording()
    {
        return isRecording;
    }

    public AudioClip GetRecordedClip()
    {
        return recordedClip;
    }
}
