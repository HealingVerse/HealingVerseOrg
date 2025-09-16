using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class NarrationManager : MonoBehaviour
{
    [SerializeField] Button NarrationButton;
    [SerializeField] TextMeshProUGUI GuideText;
    [SerializeField] CanvasGroup GuidePanel;
    [SerializeField] float fade = 0.25f;
    [SerializeField] float minShowSeconds = 2f;
    [SerializeField] float postDelayAfterTtsEnd = 4f;
    [SerializeField] GPTNarrationProvider provider;
    [SerializeField] AITTS_SingleShot tts;
    [SerializeField] int highWatermark = 12;
    [SerializeField] int lowWatermark = 5;
    [SerializeField] string theme = "meditation";
    [SerializeField] string tone = "calm";
    [SerializeField] bool clearOnStop = false;
    [SerializeField] float firstQueueWaitTimeout = 5f;
    [SerializeField] float refillWaitTimeout = 5f;
    [SerializeField] float ttsSafetyTimeout = 30f;
    [SerializeField] bool logDetail = true;

    readonly Queue<string> q = new Queue<string>();
    bool playing;
    bool refilling;
    Coroutine loop;

    void Awake()
    {
        if (NarrationButton) NarrationButton.onClick.AddListener(Toggle);
        if (GuidePanel) GuidePanel.alpha = 0f;
    }

    public void SetInterval(float sec)
    {
        postDelayAfterTtsEnd = Mathf.Max(0f, sec);
    }

    public void Prewarm()
    {
        if (q.Count < lowWatermark) StartCoroutine(Refill());
    }

    public void StartPlay(float firstDelay = 0f)
    {
        StopPlay();
        playing = true;
        Prewarm();
        loop = StartCoroutine(Loop(firstDelay));
    }

    public void StopPlay()
    {
        playing = false;
        if (loop != null) StopCoroutine(loop);
        loop = null;
        if (tts) tts.StopNow();
        if (clearOnStop) q.Clear();
        if (GuidePanel) GuidePanel.alpha = 0f;
    }

    public void Toggle() { if (playing) StopPlay(); else StartPlay(0.3f); }

    IEnumerator Loop(float firstDelay)
    {
        if (firstDelay > 0f) yield return new WaitForSeconds(firstDelay);

        float t = 0f;
        while (q.Count == 0 && t < firstQueueWaitTimeout)
        {
            if (!refilling) Prewarm();
            t += Time.deltaTime;
            yield return null;
        }

        while (playing)
        {
            if (q.Count == 0)
            {
                if (!refilling) Prewarm();
                float w = 0f;
                while (q.Count == 0 && w < refillWaitTimeout)
                {
                    w += Time.deltaTime;
                    yield return null;
                }
                if (q.Count == 0) { yield return null; continue; }
            }

            var line = q.Dequeue();
            if (logDetail) Debug.Log("[Narration] line: " + line);
            if (GuideText) GuideText.text = line;
            if (GuidePanel) yield return FadeTo(1f);

            if (tts) tts.Speak(line);

            float shown = 0f;
            float safety = 0f;
            while (true)
            {
                bool talking = tts != null && tts.IsSpeaking;
                if (!talking && shown >= minShowSeconds) break;
                shown += Time.deltaTime;
                safety += Time.deltaTime;
                if (safety > ttsSafetyTimeout) { if (logDetail) Debug.LogWarning("[Narration] TTS timeout"); break; }
                yield return null;
            }

            if (GuidePanel) yield return FadeTo(0f);

            float wait = postDelayAfterTtsEnd;
            if (logDetail) Debug.Log("[Narration] post wait " + wait + "s");
            while (wait > 0f) { wait -= Time.deltaTime; yield return null; }

            if (q.Count <= lowWatermark) Prewarm();
        }
    }

    IEnumerator Refill()
    {
        if (refilling) yield break;
        refilling = true;

        var task = provider != null ? provider.FetchAsync(Mathf.Max(1, highWatermark - q.Count), theme, tone) : null;
        while (task != null && !task.IsCompleted) yield return null;

        if (task != null && task.Result != null)
        {
            for (int i = 0; i < task.Result.Count; i++)
            {
                var s = task.Result[i];
                if (!string.IsNullOrEmpty(s)) q.Enqueue(s);
            }
            if (logDetail) Debug.Log("[Narration] refill added: " + task.Result.Count + " (q=" + q.Count + ")");
        }
        refilling = false;
    }

    IEnumerator FadeTo(float a)
    {
        if (!GuidePanel) yield break;
        float s = GuidePanel.alpha, t = 0f;
        while (t < fade) { t += Time.deltaTime; GuidePanel.alpha = Mathf.Lerp(s, a, t / fade); yield return null; }
        GuidePanel.alpha = a;
    }
}
