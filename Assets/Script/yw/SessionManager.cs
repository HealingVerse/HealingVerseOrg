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
    [SerializeField] Sprite StartImage;
    [SerializeField] Sprite StopImage;

    Kind selected = Kind.Min5;
    bool running;
    int lastShown = -1;
    Image image;

    void Start()
    {
        if (BackButton) BackButton.onClick.AddListener(OnBack);
        if (PlayButton) PlayButton.onClick.AddListener(OnPlay);
        if (NextButton) NextButton.onClick.AddListener(OnNext);
        UpdateLabelSelected();

        image = PlayButton.GetComponent<Image>();
        image.sprite = StartImage;
    }

    void Update()
    {
        if (!running) { return; }
        if (GuideManager.Instance == null) return;
        if (GuideManager.Instance.Active == null) return;

        if (GuideManager.Instance.Active.durationSec > 0f)
        {
            int sec = Mathf.CeilToInt(GuideManager.Instance.RemainingSec);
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
        if (GuideManager.Instance == null) return;
        if (!running) { StartSelected(); running = true; image.sprite = StopImage; }
        else { GuideManager.Instance.StopSession(); running = false; UpdateLabelSelected(); image.sprite = StartImage; }
    }

    void StartSelected()
    {
        if (selected == Kind.Min5) GuideManager.Instance.StartShort();
        else if (selected == Kind.Min10) GuideManager.Instance.StartLong();
        else GuideManager.Instance.StartFree();
        lastShown = -1;
    }

    void RestartSelected()
    {
        GuideManager.Instance.StopSession();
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
