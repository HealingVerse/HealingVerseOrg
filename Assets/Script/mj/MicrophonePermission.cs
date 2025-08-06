using UnityEngine;

public class MicrophonePermission : MonoBehaviour
{
    void Start()
    {
        RequestPermission();
    }

    void RequestPermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
        {
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
        }
#endif
    }
}
