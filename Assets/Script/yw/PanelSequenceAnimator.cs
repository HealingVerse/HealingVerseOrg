using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelSequenceAnimator : MonoBehaviour
{
    public enum Style { Fade, FadePop, FadeSlide }

    [Tooltip("작은 것 → 큰 것 순서대로 등록 (1~5)")]
    public List<RectTransform> panels = new List<RectTransform>();

    [Header("재생")]
    public bool playOnEnable = true;
    public bool loop = false;
    public bool reverseOnOut = false; // 퇴장을 5→1로

    [Header("타이밍")]
    public float inDuration = 0.25f;   // 패널 1개 등장 시간
    public float outDuration = 0.20f;   // 패널 1개 퇴장 시간
    public float stepDelay = 0.08f;   // 다음 패널로 넘어가기 전 딜레이
    public float holdAfterIn = 0.5f;    // 모두 등장 후 유지

    [Header("연출 스타일")]
    public Style style = Style.Fade;
    [Tooltip("FadePop: 시작 스케일 배수 (최종 크기는 유지)")]
    public float popStartScale = 0.85f;
    [Tooltip("FadeSlide: 시작 오프셋(앵커 기준)")]
    public Vector2 slideOffset = new Vector2(-40f, 0f);

    [Header("곡선")]
    public AnimationCurve inCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public AnimationCurve outCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);

    // 내부
    readonly List<Vector3> baseScales = new();
    readonly List<Vector2> baseAnchored = new();
    readonly List<CanvasGroup> groups = new();

    void Reset()
    {
        panels.Clear();
        foreach (Transform c in transform)
            if (c is RectTransform rt) panels.Add(rt);
    }

    void Awake()
    {
        CacheBasesAndCanvasGroups();
        InitState(0f); // 전부 숨김
    }

    void OnEnable()
    {
        if (playOnEnable) StartCoroutine(Run());
    }

    public void PlayOnce() => StartCoroutine(Run());

    void CacheBasesAndCanvasGroups()
    {
        baseScales.Clear();
        baseAnchored.Clear();
        groups.Clear();

        foreach (var p in panels)
        {
            baseScales.Add(p.localScale);
            baseAnchored.Add(p.anchoredPosition);

            var cg = p.GetComponent<CanvasGroup>();
            if (!cg) cg = p.gameObject.AddComponent<CanvasGroup>();
            groups.Add(cg);
        }
    }

    void InitState(float alpha)
    {
        for (int i = 0; i < panels.Count; i++)
        {
            var p = panels[i];
            var cg = groups[i];
            cg.alpha = alpha;

            // 스타일별 초기화
            switch (style)
            {
                case Style.Fade:
                    p.localScale = baseScales[i];
                    p.anchoredPosition = baseAnchored[i];
                    break;
                case Style.FadePop:
                    p.localScale = baseScales[i] * popStartScale; // 최종 크기 기준 배수
                    p.anchoredPosition = baseAnchored[i];
                    break;
                case Style.FadeSlide:
                    p.localScale = baseScales[i];
                    p.anchoredPosition = baseAnchored[i] + slideOffset;
                    break;
            }
        }
    }

    IEnumerator Run()
    {
        // 초기 숨김·준비
        InitState(0f);

        // 1) 순차 등장 (1→5)
        for (int i = 0; i < panels.Count; i++)
        {
            yield return StartCoroutine(AnimateOne(i, true));
            if (i < panels.Count - 1) yield return new WaitForSeconds(stepDelay);
        }

        if (holdAfterIn > 0) yield return new WaitForSeconds(holdAfterIn);

        // 2) 순차 퇴장 (기본 1→5, 옵션: 5→1)
        if (reverseOnOut)
        {
            for (int i = panels.Count - 1; i >= 0; i--)
            {
                yield return StartCoroutine(AnimateOne(i, false));
                if (i > 0) yield return new WaitForSeconds(stepDelay);
            }
        }
        else
        {
            for (int i = 0; i < panels.Count; i++)
            {
                yield return StartCoroutine(AnimateOne(i, false));
                if (i < panels.Count - 1) yield return new WaitForSeconds(stepDelay);
            }
        }

        if (loop) StartCoroutine(Run());
    }

    IEnumerator AnimateOne(int idx, bool fadeIn)
    {
        var rt = panels[idx];
        var cg = groups[idx];

        float dur = fadeIn ? inDuration : outDuration;
        var curve = fadeIn ? inCurve : outCurve;

        Vector3 s0 = rt.localScale, s1 = baseScales[idx];
        Vector2 p0 = rt.anchoredPosition, p1 = baseAnchored[idx];
        float a0 = cg.alpha, a1 = fadeIn ? 1f : 0f;

        // 타겟 계산(스타일별)
        switch (style)
        {
            case Style.Fade:
                s0 = s1 = baseScales[idx];              // 크기 고정
                p0 = p1 = baseAnchored[idx];            // 위치 고정
                break;
            case Style.FadePop:
                s0 = fadeIn ? baseScales[idx] * popStartScale : baseScales[idx];
                s1 = fadeIn ? baseScales[idx] : baseScales[idx] * popStartScale;
                p0 = p1 = baseAnchored[idx];            // 위치 고정
                break;
            case Style.FadeSlide:
                s0 = s1 = baseScales[idx];              // 크기 고정
                p0 = fadeIn ? baseAnchored[idx] + slideOffset : baseAnchored[idx];
                p1 = fadeIn ? baseAnchored[idx] : baseAnchored[idx] + slideOffset;
                break;
        }

        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / dur);
            float k = curve.Evaluate(u);

            cg.alpha = Mathf.LerpUnclamped(a0, a1, k);
            rt.localScale = Vector3.LerpUnclamped(s0, s1, k);
            rt.anchoredPosition = Vector2.LerpUnclamped(p0, p1, k);
            yield return null;
        }

        cg.alpha = a1;
        rt.localScale = s1;
        rt.anchoredPosition = p1;
    }
}
