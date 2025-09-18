using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class NarrationManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioSource audioSource;        // mp3가 붙은 AudioSource
    [SerializeField] private Button narrationButton;         // (선택) 토글 버튼
    [SerializeField] private TextMeshProUGUI guideText;      // 자막
    [SerializeField] private CanvasGroup guidePanel;         // 페이드(선택)

    [Header("UI Options")]
    [SerializeField] private bool useFade = true;
    [SerializeField] private float fadeSec = 0.25f;
    [SerializeField] private bool clearTextOnStop = true;

    [Header("Loop")]
    [Tooltip("기본값: 무한 반복")]
    [SerializeField] private bool loop = true;

    [Header("Timeline")]
    [Tooltip("각 문장의 '시작 시점'(초). 오름차순으로 입력하세요.")]
    [SerializeField]
    private float[] marks;

    [Header("Lines (1~N)")]
    [TextArea(1, 3)]
    [SerializeField]
    private string[] lines = new string[]
    {
        "편안히 앉아주세요.","눈을 감고 깊게 숨을 들이마십니다.","천천히 내쉬며 몸의 긴장을 풀어봅니다.",
        "어깨를 가볍게 내려놓으세요.","목과 턱의 힘을 풀어줍니다.","호흡은 자연스럽게 흘러가도록 두세요.",
        "바람이 스쳐가는 듯 부드럽게 들이마십니다.","파도처럼 잔잔하게 내쉽니다.",
        "가슴이 열리며 편안함이 스며듭니다.","지금은 아무것도 할 필요가 없습니다.",
        "그저 존재하는 이 순간을 느껴봅니다.","발끝부터 따뜻한 감각이 올라옵니다.",
        "종아리와 허벅지가 무겁게 이완됩니다.","허리가 부드럽게 내려앉습니다.",
        "배가 호흡에 맞춰 오르락내리락 합니다.","가슴이 넓어지며 여유가 생깁니다.",
        "손끝이 풀리며 편안해집니다.","두 팔 전체가 무겁게 가라앉습니다.",
        "목과 어깨가 풀리며 평온해집니다.","얼굴 근육이 이완됩니다.",
        "이마를 매끄럽게 펴봅니다.","눈가의 긴장을 내려놓습니다.",
        "코끝에 닿는 공기를 느껴봅니다.","입술을 부드럽게 닫습니다.",
        "턱의 힘을 놓아주세요.","머리 전체가 가볍게 떠오르는 듯합니다.",
        "온몸이 고요하게 가라앉습니다.","당신은 안전합니다.","당신은 평화롭습니다.",
        "당신은 충분히 쉴 자격이 있습니다.","들숨마다 새로움이 들어옵니다.",
        "날숨마다 불필요한 것이 빠져나갑니다.","걱정을 내쉬고, 평온을 들이마십니다.",
        "긴장을 내쉬고, 안정감을 들이마십니다.","불안을 내쉬고, 차분함을 들이마십니다.",
        "마음이 맑아집니다.","정신이 고요해집니다.","깊은 평화가 자리잡습니다."
    };

    private int idx = -1;
    private bool playing;
    private Coroutine fadeCo;
    private float lastTime = 0f;

    void Awake()
    {
        if (!audioSource) audioSource = GetComponent<AudioSource>();
        if (narrationButton) narrationButton.onClick.AddListener(Toggle);
        if (guidePanel) guidePanel.alpha = 0f;
        if (guideText) guideText.text = "";
        if (audioSource) audioSource.loop = loop;   // AudioSource와 동기화

        marks = new float[]
        {
            // 예시(쉼표 X, 소수점은 . 사용 / 42.8f)
            0f, 8f, 17f, 26f, 34.2f, 42.8f, 52f, 61f, 69.5f, 78f,
            87f, 96f, 105f, 114f, 123f, 132f, 140f, 149f, 158f, 167f,
            175f, 183f, 192f, 200.5f, 209f, 217f, 226f, 234f, 242f, 250f,
            259f, 267f, 276.5f, 286f, 295f, 304f, 312f, 319.5f
        };
    }

    void Update()
    {
        if (!playing || audioSource == null || audioSource.clip == null || lines == null || lines.Length == 0)
            return;

        float t = audioSource.time;

        // 루프 랩어라운드 감지(되감김)
        if (loop && t + 0.01f < lastTime)
            ResetTimelineForLoop();

        int newIdx = IndexByStart(t);
        if (newIdx != idx)
        {
            idx = newIdx;
            ApplyLine(idx >= 0 && idx < lines.Length ? lines[idx] : "");
        }

        lastTime = t;

        // 루프 OFF이면 끝에서 정지
        if (!loop && !audioSource.isPlaying && audioSource.time >= audioSource.clip.length - 0.01f)
            StopPlay();
    }

    // ── Index helpers ───────────────────────────────────────────
    int ValidCount()
    {
        if (marks == null) return 0;
        int n = Mathf.Min(marks.Length, lines.Length);
        if (n == 0) return 0;

        int c = 0;
        float prev = float.NegativeInfinity;
        for (int i = 0; i < n; i++)
        {
            float m = marks[i];
            // i==0만 0 허용, 그 외는 이전값보다 커야 유효
            if (i > 0 && (m <= prev + 1e-4f)) break;
            c++;
            prev = m;
        }
        return c;
    }

    int IndexByStart(float t)
    {
        int count = ValidCount();
        if (count == 0) return -1;

        int last = -1;
        for (int i = 0; i < count; i++)
        {
            if (t >= marks[i] - 1e-4f) last = i;
            else break;
        }
        return last;
    }

    // ── UI apply ────────────────────────────────────────────────
    void ApplyLine(string s)
    {
        if (!useFade || guidePanel == null)
        {
            if (guideText) guideText.text = s;
            return;
        }
        if (fadeCo != null) StopCoroutine(fadeCo);
        fadeCo = StartCoroutine(FadeSwap(s));
    }

    IEnumerator FadeSwap(string s)
    {
        // Fade-out
        float t = 0f, start = guidePanel.alpha;
        while (t < fadeSec) { t += Time.deltaTime; guidePanel.alpha = Mathf.Lerp(start, 0f, t / fadeSec); yield return null; }
        guidePanel.alpha = 0f;

        if (guideText) guideText.text = s;
        if (string.IsNullOrEmpty(s)) yield break;

        // Fade-in
        t = 0f; start = guidePanel.alpha;
        while (t < fadeSec) { t += Time.deltaTime; guidePanel.alpha = Mathf.Lerp(start, 1f, t / fadeSec); yield return null; }
        guidePanel.alpha = 1f;
    }

    // ── Controls ────────────────────────────────────────────────
    public void Toggle() { if (playing) StopPlay(); else PlayFromStart(); }
    public void SetLoop(bool on) { loop = on; if (audioSource) audioSource.loop = loop; }

    public void PlayFromStart()
    {
        if (audioSource == null || audioSource.clip == null)
        {
            Debug.LogWarning("[Narration] AudioSource 또는 클립이 없음");
            return;
        }
        playing = true;
        idx = -1;
        lastTime = 0f;
        if (guideText) guideText.text = "";
        if (guidePanel) guidePanel.alpha = 0f;

        audioSource.loop = loop;
        audioSource.time = 0f;
        audioSource.Play();
    }

    public void StopPlay()
    {
        playing = false;
        if (audioSource) audioSource.Stop();
        if (clearTextOnStop && guideText) guideText.text = "";
        if (guidePanel) guidePanel.alpha = 0f;
        idx = -1;
        lastTime = 0f;
    }

    void ResetTimelineForLoop()
    {
        idx = -1;
        if (guideText) guideText.text = "";
        if (guidePanel) guidePanel.alpha = 0f;
    }

    void OnValidate()
    {
        //if (lines != null && (marks == null || marks.Length != lines.Length))
            //Array.Resize(ref marks, lines.Length);
        if (audioSource) audioSource.loop = loop;
    }
}
