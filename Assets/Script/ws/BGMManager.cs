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

    private const string BGM_VOLUME_PARAM = "BGMVolume";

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
}