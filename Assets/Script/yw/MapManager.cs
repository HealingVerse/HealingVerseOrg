using UnityEngine;
using System.Collections.Generic;

public class MapManager : MonoBehaviour
{
    public static MapManager instance;

    [Header("Maps")]
    [SerializeField] private GameObject[] maps;

    // SpawnPoint 이름 → Map index 매핑
    private Dictionary<string, int> mapLookup = new Dictionary<string, int>();

    void Awake()
    {
        if (instance == null) instance = this;
        else { Destroy(gameObject); return; }

        // 이름 매핑 초기화
        // 순서: 0=로비, 1=AI, 2=Meditation, 3=Game 4=InventoryLogin(프로젝트 맞게 수정 가능)
        mapLookup["MainSpawn"] = 0;
        mapLookup["SpawnAI"] = 1;
        mapLookup["SpawnMeditation"] = 2;
        mapLookup["SpawnGame"] = 3;
        mapLookup["InventoryLogin"] = 4;
    }

    void Start()
    {
        // 첫 맵만 켜고 나머지는 끔
        if (maps != null && maps.Length > 0)
        {
            maps[4].SetActive(true);
            for (int i = 0; i < maps.Length-1; i++)
                maps[i].SetActive(false);
        }
    }

    /// <summary>
    /// 목적지 맵만 활성화(텔레포트 직전)
    /// </summary>
    public void ActiveMap(string spawnPointName)
    {
        if (!mapLookup.ContainsKey(spawnPointName))
        {
            Debug.LogError($"[MapManager] Unknown SpawnPoint: {spawnPointName}");
            return;
        }

        int idx = mapLookup[spawnPointName];
        if (maps[idx] != null)
            maps[idx].SetActive(true);
    }

    /// <summary>
    /// 목적지 제외 나머지 비활성화(텔레포트 완료 후)
    /// </summary>
    public void DestroyMap(string spawnPointName)
    {
        if (!mapLookup.ContainsKey(spawnPointName))
        {
            Debug.LogError($"[MapManager] Unknown SpawnPoint: {spawnPointName}");
            return;
        }

        int target = mapLookup[spawnPointName];

        for (int i = 0; i < maps.Length; i++)
        {
            bool on = (i == target);
            Debug.Log($"[MapManager] {(maps[i] ? maps[i].name : $"maps[{i}] null")} -> {(on ? "ON" : "OFF")}");
            if (maps[i] != null) maps[i].SetActive(on);
        }
    }
}
