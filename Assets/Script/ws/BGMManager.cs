/* using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;

    [Header("Audio")]
    public AudioMixer audioMixer;
    public AudioSource bgmSource;
    public AudioClip[] bgmClips;

    [Header("UI")]
    public Slider volumeSlider;
    public Toggle muteToggle;

    private const string BGM_VOLUME_PARAM = "BGMVolume";
    private const string PREF_MUTE = "bgm_mute";
    private const string PREF_VOL = "bgm_vol";

    private float _savedVolume = 0.5f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (volumeSlider != null && audioMixer != null)
        {
            float currentVolume;
            if (audioMixer.GetFloat(BGM_VOLUME_PARAM, out currentVolume))
            {
                volumeSlider.value = 0.5f;
                SetVolume(0.5f);
            }
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (bgmClips.Length > 0 && bgmSource != null)
        {
            ChangeBGM(0); // 처음 시작할 때 첫 곡 재생
        }
    }

    public void SetVolume(float sliderValue)
    {
        float dB = Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f;
        audioMixer.SetFloat(BGM_VOLUME_PARAM, dB);
    }

    public void ChangeBGM(int index)
    {
        if (bgmSource != null && bgmClips != null && index < bgmClips.Length)
        {
            bgmSource.clip = bgmClips[index];
            bgmSource.Play();
        }
    }
}*/

using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;

    [Header("Audio")]
    public AudioMixer audioMixer;
    public AudioSource bgmSource;
    public AudioClip[] bgmClips;

    [Header("UI")]
    public Slider volumeSlider;
    public Toggle muteToggle;              // ← 슬라이드 토글

    private const string BGM_VOLUME_PARAM = "BGMVolume";
    private const string PREF_MUTE = "bgm_mute";
    private const string PREF_VOL = "bgm_vol";

    // 음소거 해제 시 복원할 직전 볼륨(0~1)
    private float _savedVolume = 0.5f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        // 초기 볼륨 복원
        float vol = PlayerPrefs.GetFloat(PREF_VOL, 0.5f);
        _savedVolume = Mathf.Clamp01(vol);
        volumeSlider?.SetValueWithoutNotify(_savedVolume);
        SetVolume(_savedVolume);

        // 초기 뮤트 복원
        bool isMuted = PlayerPrefs.GetInt(PREF_MUTE, 0) == 1;
        muteToggle?.SetIsOnWithoutNotify(isMuted);
        SetMuted(isMuted);

        // 리스너 연결
        if (volumeSlider != null) volumeSlider.onValueChanged.AddListener(OnSliderChanged);
        if (muteToggle != null) muteToggle.onValueChanged.AddListener(SetMuted);

        // 첫 곡 재생
        if (bgmClips != null && bgmClips.Length > 0 && bgmSource != null)
            ChangeBGM(0);
    }

    private void OnSliderChanged(float v)
    {
        _savedVolume = v;
        PlayerPrefs.SetFloat(PREF_VOL, _savedVolume);

        // 뮤트 중에는 슬라이더 움직여도 소리 바꾸지 않음(시각적만 변경)
        if (muteToggle != null && muteToggle.isOn) return;

        SetVolume(_savedVolume);
    }

    public void SetMuted(bool muted)
    {
        PlayerPrefs.SetInt(PREF_MUTE, muted ? 1 : 0);

        if (muted)
        {
            // 매우 작은 볼륨으로 → 사실상 무음
            audioMixer.SetFloat(BGM_VOLUME_PARAM, -80f);
            if (volumeSlider) volumeSlider.interactable = false; // 선택: 회색 처리
        }
        else
        {
            SetVolume(_savedVolume);                              // 이전 볼륨 복원
            if (volumeSlider) volumeSlider.interactable = true;
        }
    }

    public void SetVolume(float sliderValue)
    {
        // 0~1 -> dB
        float dB = Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f;
        audioMixer.SetFloat(BGM_VOLUME_PARAM, dB);
    }

    public void ChangeBGM(int index)
    {
        if (bgmSource != null && bgmClips != null && index >= 0 && index < bgmClips.Length)
        {
            bgmSource.clip = bgmClips[index];
            bgmSource.Play();
        }
    }
}
