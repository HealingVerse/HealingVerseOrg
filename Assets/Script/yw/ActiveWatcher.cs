using UnityEngine;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

public class ActiveWatcher : MonoBehaviour
{
    private void OnEnable()
    {
        Debug.Log($"[ActiveWatcher] {name} 활성화됨");
    }

    private void OnDisable()
    {
        // StackTrace를 찍어서 누가 끄는지 추적
        var trace = new StackTrace();
        Debug.LogWarning($"[ActiveWatcher] {name} 비활성화됨\n{trace}");
    }
}
