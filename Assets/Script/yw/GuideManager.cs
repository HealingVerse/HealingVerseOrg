using TMPro;
using UnityEngine;

[System.Serializable]
public class SessionProfile
{
    public float inhale = 4f;
    public float hold = 2f;
    public float exhale = 4f;
    public bool narrationOn = true;   // 가이드 사용 여부(세션과 독립)
    public bool breathOn = true;
    public float durationSec = -1f;   // -1 = 무제한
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
    [SerializeField] NarrationManager narration;   // 오디오+자막 루프
    [SerializeField] BreathManager breathManager; // 필요 시 사용

    [Header("Guide Behavior")]
    [SerializeField] bool autoStartGuideOnSessionStart = false; // 기본: 세션 시작 시 가이드 자동 시작 안 함
    [SerializeField] bool stopGuideOnSessionStop = true;  // 세션 종료 시 가이드 정지
    [SerializeField] bool guideLoopDefault = true;  // 가이드 기본 루프

    [Header("text")]
    [SerializeField] private TextMeshProUGUI textObject;

    public MedState State { get; private set; } = MedState.Idle;
    public SessionProfile Active { get; private set; }
    public float RemainingSec { get; private set; }

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }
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

    // ── 단축 시작 ──
    public void StartShort() => StartSession(shortProfile);
    public void StartLong() => StartSession(longProfile);
    public void StartFree() => StartSession(freeProfile);

    // ── 세션 제어 ──
    public void StartSession(SessionProfile p)
    {
        if (State == MedState.Running) StopSession();

        Active = p;
        RemainingSec = p.durationSec > 0 ? p.durationSec : 0f;
        State = MedState.Preparing;

        // 가이드는 자동 시작을 강제하지 않음
        if (narration != null)
        {
            narration.SetLoop(guideLoopDefault);
            if (autoStartGuideOnSessionStart && p.narrationOn) narration.PlayFromStart();
            else narration.StopPlay(); // 기본은 꺼진 상태
        }

        // 호흡 루틴(필요시)
        /*
        if (breathManager != null)
        {
            if (p.breathOn) breathManager.StartRoutine(p.inhale, p.hold, p.exhale);
            else            breathManager.StopRoutine();
        }
        */

        State = MedState.Running;
    }

    public void StopSession()
    {
        if (State == MedState.Idle) return;

        if (stopGuideOnSessionStop) narration?.StopPlay();
        //breathManager?.StopRoutine();

        Active = null;
        State = MedState.Idle;
        RemainingSec = 0f;
    }

    // ── 가이드 수동 제어(버튼 연결용) ──
    public void StartGuide()
    {
        if (!narration) return;
        narration.SetLoop(guideLoopDefault);
        narration.PlayFromStart();
    }

    public void setStext(string str)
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
}
