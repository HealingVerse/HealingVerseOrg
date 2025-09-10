using UnityEngine;
using Firebase.Firestore;
using System.Threading.Tasks;
using System;

public class UserDataLoader : MonoBehaviour
{
    public static UserDataLoader Instance;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public async Task<string> LoadNickname()
    {
        if (!AuthService.Instance.IsLoggedIn()) return null;
        string uid = AuthService.Instance.GetCurrentUserId();
        if (uid == null)
        {
            Debug.LogError("로그인된 사용자가 없습니다.");
            return null;
        }

        DocumentReference userDoc = FirebaseBootstrap.DB
            .Collection("users")
            .Document(uid);

        try
        {
            DocumentSnapshot snapshot = await userDoc.GetSnapshotAsync();

            if (snapshot.Exists && snapshot.TryGetValue("nickname", out string nickname))
            {
                Debug.Log("닉네임: " + nickname);
                return nickname;
            }
            else
            {
                Debug.LogWarning("닉네임 필드가 없습니다.");
                return null;
            }
        }
        catch (Exception e)
        {
            Debug.LogError("닉네임 가져오기 실패: " + e.Message);
            return null;
        }
    }
}
