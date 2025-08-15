using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BugsSoundController : MonoBehaviour
{
    [System.Serializable]
    public class AmbientClip
    {
        public AudioClip clip;
        [Range(0f, 1f)] public float weight = 1f; // 확률 가중치(높을수록 자주)
        public float minGap = 7f;                 // 이 클립 자체의 최소 쿨다운(초)
        public float maxGap = 15f;                // 이 클립 자체의 최대 쿨다운(초)
        [Header("Burst (연속 재생)")]
        public int burstCount = 1;                // 연속 재생 횟수 (부엉이는 2)
        public float burstGap = 0f;               // 연속 사이 간격(초). 0이면 “틈 없이”
    }

    [Header("Setup")]
    public List<AudioSource> sources;                     // 여러 bug들의 AudioSource
    public List<AmbientClip> playlist;            // <- 기존 List<AudioClip> 대체

    [Header("Options")]
    public bool avoidImmediateRepeat = true;              // 직전 곡은 피하기

    // 소스별 상태
    private Dictionary<AudioSource, int> lastIndexMap = new Dictionary<AudioSource, int>();
    private Dictionary<AudioSource, List<int>> bagMap = new Dictionary<AudioSource, List<int>>();
    // 클립 쿨다운(모든 소스에 공통으로 적용)
    private float[] clipNextPlayableAt;

    void Start()
    {
        if (playlist == null || playlist.Count == 0)
        {
            Debug.LogWarning("[BugsSoundController] Playlist is empty.");
            return;
        }
        if (sources == null || sources.Count == 0)
        {
            Debug.LogWarning("[BugsSoundController] No AudioSources assigned.");
            return;
        }

        clipNextPlayableAt = new float[playlist.Count];
        for (int i = 0; i < playlist.Count; i++)
        {
            // 시작 오프셋: 각 클립이 처음 울리기까지 랜덤 대기
            clipNextPlayableAt[i] = Time.time + Random.Range(playlist[i].minGap, playlist[i].maxGap);
        }

        foreach (AudioSource src in sources)
        {
            if (src == null) continue;
            src.loop = false;
            lastIndexMap[src] = -1;
            bagMap[src] = new List<int>();

            // 시작 타이밍 랜덤 오프셋(겹치지 않게)
            float desync = Random.Range(0f, 1f);
            StartCoroutine(PlayLoop(src, desync));
        }
    }

    IEnumerator PlayLoop(AudioSource source, float initialDelay)
    {
        if (initialDelay > 0f) yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            int next = GetNextIndexFor(source);
            lastIndexMap[source] = next;
            
            var ac = playlist[next];
            AudioClip clip = ac.clip;

            // 쿨다운이 남아있다면 끝날 때까지 대기 (fallback 케이스 대비)
            float waitUntil = clipNextPlayableAt[next] - Time.time;
            if (waitUntil > 0f)
                yield return new WaitForSeconds(waitUntil);
            
            int burst = Mathf.Max(1, ac.burstCount);
            for (int k = 0; k < burst; k++)
            {
                source.clip = clip;
                source.Play();

                // 이번 턴 재생 끝까지 대기
                yield return new WaitForSeconds(clip.length);

                // 다음 연속 재생 사이에 틈(부엉이는 0으로 설정하면 '틈 없이')
                if (k < burst - 1 && ac.burstGap > 0f)
                    yield return new WaitForSeconds(ac.burstGap);
            }

            // 버스트 전체가 끝난 "지금" 시점 기준으로 쿨다운 예약
            clipNextPlayableAt[next] = Time.time + Random.Range(ac.minGap, ac.maxGap);
        }
    }

    int GetNextIndexFor(AudioSource source)
    {
        int count = playlist.Count;
        if (count == 1) return 0;

        int last = lastIndexMap[source];
        float now = Time.time;

        // 1) 쿨다운 끝난 후보만 모으기 (+ 직전 반복 회피)
        List<int> candidates = new List<int>();
        float totalWeight = 0f;

        for (int i = 0; i < count; i++)
        {
            if (now < clipNextPlayableAt[i]) continue;              // 아직 쿨다운
            if (avoidImmediateRepeat && count > 1 && i == last) continue;

            float w = Mathf.Max(0.0001f, playlist[i].weight);
            candidates.Add(i);
            totalWeight += w;
        }

        // 후보가 없으면: 직전 반복 허용하고 가장 먼저 풀리는 것 fallback
        if (candidates.Count == 0)
        {
            // 직전 회피를 풀고 다시 시도
            for (int i = 0; i < count; i++)
            {
                if (now >= clipNextPlayableAt[i])
                {
                    candidates.Add(i);
                    totalWeight += Mathf.Max(0.0001f, playlist[i].weight);
                }
            }
            // 그래도 없으면: 가장 빠른 nextPlayable을 가진 인덱스 반환
            if (candidates.Count == 0)
            {
                int best = 0;
                float soonest = clipNextPlayableAt[0];
                for (int i = 1; i < count; i++)
                    if (clipNextPlayableAt[i] < soonest) { soonest = clipNextPlayableAt[i]; best = i; }
                return best;
            }
        }

        // 2) 가중 랜덤 선택
        float r = Random.value * totalWeight;
        float acc = 0f;
        int chosen = candidates[candidates.Count - 1];
        foreach (int i in candidates)
        {
            acc += Mathf.Max(0.0001f, playlist[i].weight);
            if (r <= acc) { chosen = i; break; }
        }

        return chosen;
    }
}
