using UnityEngine;
using Firebase;
using Firebase.Firestore;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

public class AuthService : MonoBehaviour
{
    public static AuthService Instance;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 회원가입
    public async Task<string> Register(string email, string password, string nickname)
    {
        try
        {
            var result = await FirebaseBootstrap.Auth.CreateUserWithEmailAndPasswordAsync(email, password);
            string uid = result.User.UserId;

            var userDoc = FirebaseBootstrap.DB.Collection("users").Document(uid);
            var userData = new Dictionary<string, object>
            {
                { "email", email },
                { "nickname", nickname },
                { "gameLevel", 1 },
                { "totalScore", 0 },
                { "lastSelfDiagnosisAt", null },
                { "createdAt", Timestamp.GetCurrentTimestamp() }
            };

            await userDoc.SetAsync(userData);
            return null; // 성공
        }
        catch (Exception e)
        {
            return AuthErrorMapper.FromException(e, "register");
        }
    }

    // 로그인
    public async Task<string> LogIn(string email, string password)
    {
        try
        {
            var result = await FirebaseBootstrap.Auth.SignInWithEmailAndPasswordAsync(email, password);
            Debug.Log($"로그인 성공: {result.User.UserId}");
            return null;
        }
        catch (Exception e)
        {
            return AuthErrorMapper.FromException(e, "login");
        }
    }

    // 로그아웃
    public void LogOut()
    {
        FirebaseBootstrap.Auth.SignOut();
        Debug.Log("로그아웃 완료");
    }

    // 현재 유저 ID
    public string GetCurrentUserId()
    {
        return FirebaseBootstrap.Auth.CurrentUser?.UserId;
    }

    // 로그인 상태 확인
    public bool IsLoggedIn()
    {
        return FirebaseBootstrap.Auth.CurrentUser != null;
    }
}