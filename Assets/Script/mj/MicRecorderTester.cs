using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class MicRecorderTester : MonoBehaviour
{
    public InputActionProperty triggerAction; // XR Controller의 트리거 버튼 연결
    public int sampleRate = 16000;
    public int maxRecordTime = 10;

    private AudioClip recordedClip;
    private bool isRecording = false;
    private string microphoneDevice;

    void OnEnable()
    {
        triggerAction.action.Enable();
    }

    void OnDisable()
    {
        triggerAction.action.Disable();
    }

    void Update()
    {
        if (triggerAction.action.WasPressedThisFrame())
        {
            ToggleRecording();
        }
    }

    void ToggleRecording()
    {
        if (isRecording)
            StopRecording();
        else
            StartRecording();
    }

    void StartRecording()
    {
        Debug.Log(" 녹음 시작됨");
        microphoneDevice = Microphone.devices.Length > 0 ? Microphone.devices[0] : null;
        if (microphoneDevice == null)
        {
            Debug.LogError("마이크 장치를 찾을 수 없습니다.");
            return;
        }

        recordedClip = Microphone.Start(microphoneDevice, false, maxRecordTime, sampleRate);
        isRecording = true;
    }

    void StopRecording()
    {
        if (!isRecording) return;

        Debug.Log("녹음 종료됨");
        Microphone.End(microphoneDevice);
        isRecording = false;

        int recordedLength = Microphone.GetPosition(microphoneDevice);
        float[] samples = new float[recordedLength * recordedClip.channels];
        recordedClip.GetData(samples, 0);

        AudioClip trimmedClip = AudioClip.Create("TrimmedClip", recordedLength, recordedClip.channels, recordedClip.frequency, false);
        trimmedClip.SetData(samples, 0);

        SaveClipToFile(trimmedClip);
    }

    void SaveClipToFile(AudioClip clip)
    {
        string path = Path.Combine(Application.persistentDataPath, "recorded.wav");
        Debug.Log($"저장 경로: {path}");

        byte[] wavData = WavUtility.FromAudioClip(clip);
        File.WriteAllBytes(path, wavData);

        Debug.Log("녹음 파일 저장 완료");
    }
}
