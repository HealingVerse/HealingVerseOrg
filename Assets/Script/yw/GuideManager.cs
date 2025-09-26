using TMPro;
using UnityEngine;

[System.Serializable]
public class SessionProfile
{
    public float inhale = 4f;
    public float hold = 2f;
    public float exhale = 4f;
    public bool narrationOn = true;
    public bool breathOn = true;
    public float durationSec = -1f;
}

public enum MedState { Idle, Preparing, Running }

public class GuideManager : MonoBehaviour
{
    public static GuideManager Instance;
    [SerializeField] private GameObject GuideObject;

    [Header("Profiles")]
    [SerializeField] SessionProfile shortProfile = new SessionProfile { inhale = 4, hold = 2, exhale = 4, narrationOn = true, breathOn = true, durationSec = 300 };
    [SerializeField] SessionProfile longProfile = new SessionProfile { inhale = 5, hold = 2, exhale = 5, narrationOn = true, breathOn = true, durationSec = 600 };
    [SerializeField] SessionProfile freeProfile = new SessionProfile { inhale = 4, hold = 2, exhale = 4, narrationOn = true, breathOn = true, durationSec = -1 };

    [Header("Modules")]
    [SerializeField] NarrationManager narration;
    [SerializeField] BreathManager breathManager;

    [Header("Guide Behavior")]
    [SerializeField] bool autoStartGuideOnSessionStart = false;
    [SerializeField] bool stopGuideOnSessionStop = true;
    [SerializeField] bool guideLoopDefault = true;

    [Header("text")]
    [SerializeField] private TextMeshProUGUI textObject;

    [Header("Effect")]
    [SerializeField] private GameObject MainEffect;
    [SerializeField] private GameObject BreathEffect;

    public MedState State { get; private set; } = MedState.Idle;
    public SessionProfile Active { get; private set; }
    public float RemainingSec { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Debug.Log("싱글톤 문제");
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        GuideObject.SetActive(false);
    }

    void Update()
    {
        if (State != MedState.Running) return;

        if (Active != null && Active.durationSec > 0f)
        {
            RemainingSec = Mathf.Max(0f, RemainingSec - Time.deltaTime);
            if (RemainingSec <= 0f) StopSession();
        }
    }

    public void StartShort() => StartSession(shortProfile);
    public void StartLong() => StartSession(longProfile);
    public void StartFree() => StartSession(freeProfile);

    public void StartSession(SessionProfile p)
    {
        if (State == MedState.Running) StopSession();

        Active = p;
        RemainingSec = p.durationSec > 0 ? p.durationSec : 0f;
        State = MedState.Preparing;

        if (narration != null)
        {
            narration.SetLoop(guideLoopDefault);
            if (autoStartGuideOnSessionStart && p.narrationOn) narration.PlayFromStart();
            else narration.StopPlay();
        }

        State = MedState.Running;
    }

    public void StopSession()
    {
        if (State == MedState.Idle) return;

        if (stopGuideOnSessionStop) narration?.StopPlay();

        Active = null;
        State = MedState.Idle;
        RemainingSec = 0f;
    }

    public void StartGuide()
    {
        if (!narration) return;
        narration.SetLoop(guideLoopDefault);
        narration.PlayFromStart();
    }

    public void setText(string str)
    {
        if (textObject != null)
        {
            textObject.text = str;
        }
    }

    public void EnableGuide()
    {
        GuideObject.SetActive(true);
    }

    public void DisableGuide()
    {
        GuideObject.SetActive(false);
    }

    public void StopGuide() => narration?.StopPlay();
    public void ToggleGuide() => narration?.Toggle();
    public void PauseGuide() => narration?.GetComponent<AudioSource>()?.Pause();
    public void ResumeGuide() => narration?.GetComponent<AudioSource>()?.UnPause();

    public void ToggleBreathExclusive()
    {
        if (!breathManager) return;
        if (!breathManager.IsBreathing)
            narration?.StopPlay();
        breathManager.OnBreathButtonClick();
    }

    public void StartNarrationExclusiveFromStart()
    {
        if (!narration) return;
        if (breathManager && breathManager.IsBreathing)
            breathManager.OnBreathButtonClick();
        narration.SetLoop(guideLoopDefault);
        narration.PlayFromStart();
    }

    public void ToggleNarrationExclusive()
    {
        if (!narration) return;
        if (breathManager && breathManager.IsBreathing)
            breathManager.OnBreathButtonClick();
        narration.Toggle();
    }
}
