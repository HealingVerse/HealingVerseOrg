using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface INarrationProvider { Task<List<string>> FetchAsync(int count, string theme, string tone); }
public interface ITTSProvider { void Speak(string text); bool IsSpeaking { get; } }

public class NarrationManager : MonoBehaviour
{
    [SerializeField] Button NarrationButton;
    [SerializeField] TextMeshProUGUI GuideText;
    [SerializeField] CanvasGroup GuidePanel;
    [SerializeField] float fade = 0.25f;
    [SerializeField] float minShowSeconds = 2.5f;
    [SerializeField] float intervalSeconds = 45f;
    [SerializeField] MonoBehaviour providerBehaviour;
    [SerializeField] MonoBehaviour ttsBehaviour;
    [SerializeField] int highWatermark = 12;
    [SerializeField] int lowWatermark = 5;
    [SerializeField] string theme = "meditation";
    [SerializeField] string tone = "calm";

    readonly Queue<string> q = new Queue<string>();
    INarrationProvider provider;
    ITTSProvider tts;
    bool refilling;
    bool playing;
    Coroutine loop;

    void Awake()
    {
        provider = providerBehaviour as INarrationProvider;
        tts = ttsBehaviour as ITTSProvider;
        //if (provider == null) provider = new DummyNarrationProvider();
        if (NarrationButton) NarrationButton.onClick.AddListener(Toggle);
        if (GuidePanel) GuidePanel.alpha = 0f;
    }

    public void SetInterval(float sec) { intervalSeconds = Mathf.Max(1f, sec); }

    public void Prewarm()
    {
        if (q.Count >= lowWatermark) return;
        TryRefill(true);
    }

    public void StartPlay(float firstDelay = 5f)
    {
        StopPlay();
        playing = true;
        loop = StartCoroutine(Loop(firstDelay));
    }

    public void StopPlay()
    {
        playing = false;
        if (loop != null) StopCoroutine(loop);
        loop = null;
        if (GuidePanel) GuidePanel.alpha = 0f;
    }

    public void Pause() { StopPlay(); }
    public void Resume() { if (!playing) { StartPlay(0f); } }

    public void Toggle()
    {
        if (playing) StopPlay();
        else StartPlay(0.5f);
    }

    IEnumerator Loop(float firstDelay)
    {
        yield return new WaitForSeconds(firstDelay);
        TryRefill(false);
        while (true)
        {
            if (q.Count == 0) { yield return new WaitForSeconds(0.25f); TryRefill(false); continue; }
            var line = q.Dequeue();
            if (GuideText) GuideText.text = line;
            if (GuidePanel) yield return FadeTo(1f);
            if (tts != null) tts.Speak(line);

            float shown = 0f;
            while (true)
            {
                bool talking = tts != null && tts.IsSpeaking;
                if (!talking && shown >= minShowSeconds) break;
                shown += Time.deltaTime;
                yield return null;
            }

            if (GuidePanel) yield return FadeTo(0f);

            float wait = intervalSeconds;
            while (wait > 0f)
            {
                wait -= Time.deltaTime;
                yield return null;
            }

            TryRefill(false);
        }
    }

    void TryRefill(bool force)
    {
        if (refilling) return;
        if (!force && q.Count > lowWatermark) return;
        StartRefill();
    }

    async void StartRefill()
    {
        refilling = true;
        int need = Mathf.Max(0, highWatermark - q.Count);
        if (need > 0)
        {
            var list = await SafeFetch(need);
            if (list != null) for (int i = 0; i < list.Count; i++) q.Enqueue(list[i]);
        }
        refilling = false;
    }

    async Task<List<string>> SafeFetch(int need)
    {
        try { return await provider.FetchAsync(need, theme, tone); }
        catch { return new List<string> { "지금 이 순간의 호흡을 느껴보세요.", "어깨 힘을 풀고, 턱을 이완합니다." }; }
    }

    IEnumerator FadeTo(float a)
    {
        float s = GuidePanel.alpha;
        float t = 0f;
        while (t < fade)
        {
            t += Time.deltaTime;
            GuidePanel.alpha = Mathf.Lerp(s, a, t / fade);
            yield return null;
        }
        GuidePanel.alpha = a;
    }
}
