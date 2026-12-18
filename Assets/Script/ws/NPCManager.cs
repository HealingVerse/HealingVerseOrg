using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public static NPCManager Instance;
    public GameObject npc;
    void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowNpc()
    {
        npc.SetActive(true);
    }

    public void HideNpc()
    {
        npc.SetActive(false);
    }
}
