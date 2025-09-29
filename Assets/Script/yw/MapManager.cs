using UnityEngine;
using System.Collections.Generic;

public class MapManager : MonoBehaviour
{
    public static MapManager instance;

    [Header("Maps")]
    [SerializeField] private GameObject[] maps;

    // SpawnPoint �̸� �� Map index ����
    private Dictionary<string, int> mapLookup = new Dictionary<string, int>();

    void Awake()
    {
        if (instance == null) instance = this;
        else { Destroy(gameObject); return; }

        // �̸� ���� �ʱ�ȭ
        // ����: 0=�κ�, 1=AI, 2=Meditation, 3=Game 4=InventoryLogin(������Ʈ �°� ���� ����)
        mapLookup["MainSpawn"] = 0;
        mapLookup["SpawnAI"] = 1;
        mapLookup["SpawnMeditation"] = 2;
        mapLookup["SpawnGame"] = 3;
        mapLookup["InventoryLogin"] = 4;
    }

    void Start()
    {
        // ù �ʸ� �Ѱ� �������� ��
        if (maps != null && maps.Length > 0)
        {
            maps[4].SetActive(true);
            for (int i = 0; i < maps.Length-1; i++)
                maps[i].SetActive(false);
        }
    }

    /// <summary>
    /// ������ �ʸ� Ȱ��ȭ(�ڷ���Ʈ ����)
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
    /// ������ ���� ������ ��Ȱ��ȭ(�ڷ���Ʈ �Ϸ� ��)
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
