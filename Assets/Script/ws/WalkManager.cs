using UnityEngine;

public class WalkManager : MonoBehaviour
{
    public static WalkManager Instance;
    public GameObject walkMap;
    public GameObject walkUI;
    void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void StartWalk()
    {
        walkMap.SetActive(true);
        walkUI.SetActive(true);
    }

    public void EndWalk()
    {
        walkMap.SetActive(false);
        walkUI.SetActive(false);
    }
}
