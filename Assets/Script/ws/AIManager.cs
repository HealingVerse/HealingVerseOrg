using UnityEngine;

public class AIManager : MonoBehaviour
{
    public static AIManager Instance;
    public GameObject ai;
    void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowAi()
    {
        ai.SetActive(true);
    }
    public void HideAi()
    {
        ai.SetActive(false);
    }
}
