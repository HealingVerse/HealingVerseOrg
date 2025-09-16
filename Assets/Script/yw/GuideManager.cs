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
    public static GuideManager I;

    [SerializeField] SessionProfile shortProfile = new SessionProfile { inhale = 4, hold = 2, exhale = 4, narrationOn = true, breathOn = true, durationSec = 300 };
    [SerializeField] SessionProfile longProfile = new SessionProfile { inhale = 5, hold = 2, exhale = 5, narrationOn = true, breathOn = true, durationSec = 600 };
    [SerializeField] SessionProfile freeProfile = new SessionProfile { inhale = 4, hold = 2, exhale = 4, narrationOn = true, breathOn = true, durationSec = -1 };

    [SerializeField] NarrationManager narrationManager;
    [SerializeField] BreathManager breathManager;
    [SerializeField] float narrationIntervalFixed = 7f;
    [SerializeField] float narrationFirstDelay = 6f;

    public MedState State { get; private set; } = MedState.Idle;
    public SessionProfile Active { get; private set; }
    public float RemainingSec { get; private set; }

    void Awake()
    {
        if (I == null) { I = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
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

    public void StartShort() { StartSession(shortProfile); }
    public void StartLong() { StartSession(longProfile); }
    public void StartFree() { StartSession(freeProfile); }

    public void StartSession(SessionProfile p)
    {
        Active = p;
        RemainingSec = p.durationSec > 0 ? p.durationSec : 0f;
        State = MedState.Preparing;

        if (narrationManager)
        {
            narrationManager.SetInterval(narrationIntervalFixed);
            narrationManager.Prewarm();
            if (p.narrationOn) narrationManager.StartPlay(narrationFirstDelay);
            else narrationManager.StopPlay();
        }

        /*if (breathManager)
        {
            if (p.breathOn) breathManager.StartRoutine(p.inhale, p.hold, p.exhale);
            else breathManager.StopRoutine();
        }*/

        State = MedState.Running;
    }

    public void StopSession()
    {
        if (State == MedState.Idle) return;
        narrationManager?.StopPlay();
        //breathManager?.StopRoutine();
        Active = null;
        State = MedState.Idle;
    }

    public void OnWorldChanged()
    {
        narrationManager?.Prewarm();
    }
}
