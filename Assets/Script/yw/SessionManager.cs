using System.Collections;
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

    private Kind selected;
    private bool isRunning;
    private Image image;
    private float sessionTime;

    void Awake()
    {
        if (BackButton) BackButton.onClick.AddListener(Back);
        if (PlayButton) PlayButton.onClick.AddListener(Play);
        if (NextButton) NextButton.onClick.AddListener(Next);
        selected = Kind.Min5;
        sessionTime = setTime(selected);
        isRunning = false;
        image = PlayButton.GetComponent<Image>();
        image.sprite = StartImage;
    }

    void Start()
    {
        UpdateLabelSelected();
    }

    private void Update()
    {

        if (selected == Kind.Free) return;

        else
        {
            if (isRunning)
            {
                if (sessionTime <= 0f)
                {
                    isRunning = false;
                    image.sprite = StartImage;
                    sessionTime = 0f;
                    TimeText(sessionTime);
                    End();
                    return;
                }
                else
                {
                    sessionTime -= Time.deltaTime;
                    TimeText(sessionTime);
                }
            }
        }
    }

    // 세션 시간 조정 컨트롤러 이전 버튼
    void Back()
    {
        selected = (Kind)(((int)selected + 3 - 1) % 3);
        sessionTime = setTime(selected);
        UpdateLabelSelected();   
    }

    // 세션 시간 조정 컨트롤러 이후 버튼
    void Next()
    {
        selected = (Kind)(((int)selected + 1) % 3);
        sessionTime = setTime(selected);
        UpdateLabelSelected();
    }

    // 세션 시작 로직
    void Play()
    {
        if(selected == Kind.Free) return;

        if (isRunning)
        {
            NextButton.interactable = true;
            BackButton.interactable = true;
            isRunning = false;
            image.sprite = StartImage;
            TimeText(sessionTime);
        }
        else
        {
            NextButton.interactable = false;
            BackButton.interactable = false;
            isRunning = true;
            image.sprite = StopImage;

            if (selected != Kind.Free && sessionTime <= 0f)
                sessionTime = setTime(selected);

            TimeText(sessionTime);
        }
    }

    // 세션 마무리 로직
    void End()
    {
        isRunning = false;
        image.sprite = StartImage;
        BackButton.interactable = true;
        NextButton.interactable = true;
        selected = Kind.Min5;
        sessionTime = setTime(selected);
        UpdateLabelSelected();

        //세션 종료 시 GuideManager 알려서 후처리

    }

    void UpdateLabelSelected()
    {
        if (SessionText == null) return;
        if (selected == Kind.Min5) SessionText.text = "05:00";
        else if (selected == Kind.Min10) SessionText.text = "10:00";
        else SessionText.text = "FREE";
    }

    private void TimeText(float sessionTime)
    {
        int total = Mathf.CeilToInt(Mathf.Max(0f, sessionTime));
        int minutes = total / 60;
        int seconds = total % 60;
        SessionText.text = $"{minutes:00}:{seconds:00}";
    }

    private float setTime(Kind k)
    {
        if (k == Kind.Min5) return 300f;
        else if (k == Kind.Min10) return 600f;
        else return 0f;
    }
}
