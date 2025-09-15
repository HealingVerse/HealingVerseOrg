using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SessionManager : MonoBehaviour
{
    public enum Kind { Min5 = 0, Min10 = 1, Free = 2 }

    [SerializeField] Button BackButton;
    [SerializeField] Button PlayButton;
    [SerializeField] Button NextButton;
    [SerializeField] TextMeshProUGUI SessionText;

    Kind selected = Kind.Min5;
    bool running;
    int lastShown = -1;

    void Start()
    {
        if (BackButton) BackButton.onClick.AddListener(OnBack);
        if (PlayButton) PlayButton.onClick.AddListener(OnPlay);
        if (NextButton) NextButton.onClick.AddListener(OnNext);
        UpdateLabelSelected();
    }

    void Update()
    {
        if (!running) { return; }
        if (GuideManager.I == null) return;
        if (GuideManager.I.Active == null) return;

        if (GuideManager.I.Active.durationSec > 0f)
        {
            int sec = Mathf.CeilToInt(GuideManager.I.RemainingSec);
            if (sec != lastShown) { lastShown = sec; SessionText.text = Format(sec); }
        }
        else
        {
            SessionText.text = "FREE";
        }
    }

    void OnBack()
    {
        selected = (Kind)(((int)selected + 3 - 1) % 3);
        UpdateLabelSelected();
        if (running) RestartSelected();
    }

    void OnNext()
    {
        selected = (Kind)(((int)selected + 1) % 3);
        UpdateLabelSelected();
        if (running) RestartSelected();
    }

    void OnPlay()
    {
        if (GuideManager.I == null) return;
        if (!running) { StartSelected(); running = true; }
        else { GuideManager.I.StopSession(); running = false; UpdateLabelSelected(); }
    }

    void StartSelected()
    {
        if (selected == Kind.Min5) GuideManager.I.StartShort();
        else if (selected == Kind.Min10) GuideManager.I.StartLong();
        else GuideManager.I.StartFree();
        lastShown = -1;
    }

    void RestartSelected()
    {
        GuideManager.I.StopSession();
        StartSelected();
    }

    void UpdateLabelSelected()
    {
        if (SessionText == null) return;
        if (selected == Kind.Min5) SessionText.text = "05:00";
        else if (selected == Kind.Min10) SessionText.text = "10:00";
        else SessionText.text = "FREE";
        lastShown = -1;
    }

    string Format(int total)
    {
        int m = total / 60;
        int s = total % 60;
        return m.ToString("00") + ":" + s.ToString("00");
    }
}
