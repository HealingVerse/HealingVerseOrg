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

    [Header("Skyboxes (0=Base,1=Night,2=Forest,3=Space)")]
    [Tooltip("각 맵 인덱스와 동일한 순서로 Skybox 머티리얼을 드래그하세요.")]
    [SerializeField] private Material[] skyboxes;

    // (선택) 기본 스카이박스 지정해 두면 누락 시 이걸로 대체
    [SerializeField] private Material fallbackSkybox;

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

        // 시작 시 Base 스카이박스 적용
        ApplySkybox(MeditationWorld.Base);
    }

    // 텔레포트 직전: 목적지 맵만 "미리 켜 두기"
    public void PreActivate(MeditationWorld world)
    {
        if (!lookup.TryGetValue(world, out int idx)) return;
        if (meditationMaps[idx] != null) meditationMaps[idx].SetActive(true);
    }

    // 텔레포트 완료 후: 목적지 제외 전부 끄기 + 스카이박스 교체
    public void FinalizeSwitch(MeditationWorld world)
    {
        if (!lookup.TryGetValue(world, out int target)) return;

        for (int i = 0; i < meditationMaps.Length; i++)
        {
            bool on = (i == target);
            if (meditationMaps[i] != null) meditationMaps[i].SetActive(on);
        }

        ApplySkybox(world);
    }

    // --- Skybox 적용 로직 ---
    private void ApplySkybox(MeditationWorld world)
    {
        if (!lookup.TryGetValue(world, out int idx)) return;

        Material mat = null;
        if (skyboxes != null && idx >= 0 && idx < skyboxes.Length)
            mat = skyboxes[idx];

        if (mat == null) mat = fallbackSkybox;

        if (mat != null)
        {
            RenderSettings.skybox = mat;
            // 리플렉션/환경광 즉시 갱신
            DynamicGI.UpdateEnvironment();
        }
        else
        {
            Debug.LogWarning($"[MeditationMapManager] Skybox material for {world} is not assigned.");
        }
    }

#if UNITY_EDITOR
    // 에디터에서 배열 길이 불일치 눈에 띄게 경고
    void OnValidate()
    {
        if (meditationMaps != null && skyboxes != null && meditationMaps.Length != skyboxes.Length)
        {
            Debug.LogWarning($"[MeditationMapManager] meditationMaps({meditationMaps.Length})와 skyboxes({skyboxes.Length}) 길이가 다릅니다. 인덱스 순서를 맞춰 주세요.");
        }
    }
#endif
}
