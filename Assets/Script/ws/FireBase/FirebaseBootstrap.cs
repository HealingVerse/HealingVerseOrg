using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;

public class FirebaseBootstrap : MonoBehaviour
{
    public static FirebaseAuth Auth { get; private set; }
    public static FirebaseFirestore DB { get; private set; }
    public static bool IsReady { get; private set; }

    // async - 해당 메서드가 비동기적으로 동작함을 명시
    // await - 다 끝날 때까지 기다려야 하는 작업 앞에 붙임 (예: 서버 응답, 파일 다운로드 등)
    async void Awake()
    {
        var status = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (status == DependencyStatus.Available)
        {
            Auth = FirebaseAuth.DefaultInstance;
            DB = FirebaseFirestore.DefaultInstance;
            IsReady = true;
            Debug.Log("[Firebase] Ready");
            if (Auth.CurrentUser != null)
            {
                Debug.Log("로그인 되어 있음");
                Auth.SignOut();
                Debug.Log("로그아웃을 진행합니다");
            }
            else Debug.Log("로그인 안되어 있음");
        }
        else
        {
            Debug.LogError($"[Firebase] Dependencies not available: {status}");
        }
    }
}