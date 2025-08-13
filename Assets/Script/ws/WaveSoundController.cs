using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSoundController : MonoBehaviour
{
    [Header("Setup")]
    public List<AudioSource> sources;                     // 해안선의 여러 AudioSource
    public List<AudioClip> playlist;

    [Header("Options")]
    public bool avoidImmediateRepeat = true;              // 직전 곡은 피하기
    public bool shuffleNoRepeatsPerCycle = false;         // 한 바퀴(전체 곡) 돌기 전 중복 금지
    public float minSilenceBetweenTracks = 0f;            // 곡 사이 정적(초)
    public float maxSilenceBetweenTracks = 0f;

    // 소스별 상태
    private Dictionary<AudioSource, int> lastIndexMap = new Dictionary<AudioSource, int>();
    private Dictionary<AudioSource, List<int>> bagMap = new Dictionary<AudioSource, List<int>>();

    void Start()
    {
        if (playlist == null || playlist.Count == 0)
        {
            Debug.LogWarning("[WaveSoundController] Playlist is empty.");
            return;
        }
        if (sources == null || sources.Count == 0)
        {
            Debug.LogWarning("[WaveSoundController] No AudioSources assigned.");
            return;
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

            AudioClip clip = playlist[next];
            source.clip = clip;
            source.Play();

            // 클립 길이만큼 대기 (간단·확실)
            yield return new WaitForSeconds(clip.length);

            // 곡 사이 랜덤 정적
            float wait = (maxSilenceBetweenTracks > minSilenceBetweenTracks)
                ? Random.Range(minSilenceBetweenTracks, maxSilenceBetweenTracks)
                : minSilenceBetweenTracks;
            if (wait > 0f) yield return new WaitForSeconds(wait);
        }
    }

    int GetNextIndexFor(AudioSource source)
    {
        int count = playlist.Count;
        if (count == 1) return 0;

        int last = lastIndexMap[source];

        if (shuffleNoRepeatsPerCycle)
        {
            List<int> bag = bagMap[source];

            // 백이 비었으면 새로 채우기
            if (bag.Count == 0)
            {
                for (int i = 0; i < count; i++) bag.Add(i);
                if (avoidImmediateRepeat && last >= 0 && count > 1)
                    bag.Remove(last); // 직전 곡 제외(첫 뽑기만)
            }

            int pick = Random.Range(0, bag.Count);
            int idx = bag[pick];
            bag.RemoveAt(pick);
            return idx;
        }
        else
        {
            int idx = Random.Range(0, count);
            if (avoidImmediateRepeat && count > 1)
            {
                int tries = 3;
                while (idx == last && tries-- > 0)
                    idx = Random.Range(0, count);
                if (idx == last) idx = (idx + 1) % count; // 최후 보정
            }
            return idx;
        }
    }
}