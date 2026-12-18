using UnityEngine;
using UnityEngine.EventSystems;

public class Test : MonoBehaviour
{
    void Start()
    {
        var systems = FindObjectsOfType<EventSystem>(true); // 비활성 포함 검색
        Debug.Log("현재 EventSystem 개수: " + systems.Length);
        foreach (var es in systems)
        {
            Debug.Log("EventSystem 이름: " + es.name + " / 활성화 상태: " + es.isActiveAndEnabled);
        }
    }
}
