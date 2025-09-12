using UnityEngine;
using System.Collections.Generic;

public enum MeditationWorld
{
    Base = 0,
    Night = 1,
    Forest = 2,
    Space = 3
}

public class MeditationMapManager : MonoBehaviour
{
    public static MeditationMapManager Instance;

    [Header("Meditation Maps (0=Base,1=Night,2=Forest,3=Space)")]
    [SerializeField] private GameObject[] meditationMaps;

    private Dictionary<MeditationWorld, int> lookup = new Dictionary<MeditationWorld, int>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        lookup[MeditationWorld.Base] = 0;
        lookup[MeditationWorld.Night] = 1;
        lookup[MeditationWorld.Forest] = 2;
        lookup[MeditationWorld.Space] = 3;
    }

    void Start()
    {
        if (meditationMaps == null || meditationMaps.Length == 0) return;

        // 기본은 Base만 켬
        for (int i = 0; i < meditationMaps.Length; i++)
            if (meditationMaps[i] != null) meditationMaps[i].SetActive(i == 0);
    }

    // 텔레포트 직전: 목적지 맵만 "미리 켜 두기"
    public void PreActivate(MeditationWorld world)
    {
        if (!lookup.TryGetValue(world, out int idx)) return;
        if (meditationMaps[idx] != null) meditationMaps[idx].SetActive(true);
    }

    // 텔레포트 완료 후: 목적지 제외 전부 끄기
    public void FinalizeSwitch(MeditationWorld world)
    {
        if (!lookup.TryGetValue(world, out int target)) return;

        for (int i = 0; i < meditationMaps.Length; i++)
        {
            bool on = (i == target);
            if (meditationMaps[i] != null) meditationMaps[i].SetActive(on);
        }
    }
}
