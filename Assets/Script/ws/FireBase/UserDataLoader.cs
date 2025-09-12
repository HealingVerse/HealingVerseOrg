using UnityEngine;
using Firebase.Firestore;
using System.Threading.Tasks;
using System;
using Firebase;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

public class UserDataLoader : MonoBehaviour
{
    public static UserDataLoader Instance;
    static DocumentReference UserDoc(string uid) => FirebaseBootstrap.DB.Collection("users").Document(uid);
    static CollectionReference ScoresCol(string uid) => UserDoc(uid).Collection("scores");
    public SurveyScore currentSurveyScore;
    public List<SurveyScore> chartSurveyScore = new List<SurveyScore>();
    public class SurveyScore
    {
        public double ee;
        public double cy;
        public double pa;
        public Timestamp createdAt;
    }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 닉네임 불러오기
    public async Task<string> LoadNickname()
    {
        if (!AuthService.Instance.IsLoggedIn()) return null;
        string uid = AuthService.Instance.GetCurrentUserId();
        if (uid == null)
        {
            Debug.LogError("로그인된 사용자가 없습니다.");
            return null;
        }
        try
        {
            DocumentSnapshot snapshot = await UserDoc(uid).GetSnapshotAsync();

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

    // 설문지 점수 저장
    public async Task<bool> SaveSurveyScore(double ee, double cy, double pa)
    {
        if (!AuthService.Instance.IsLoggedIn()) return false;
        string uid = AuthService.Instance.GetCurrentUserId();
        if (uid == null)
        {
            Debug.LogError("로그인된 사용자가 없습니다.");
            return false;
        }
        try
        {
            var batch = FirebaseBootstrap.DB.StartBatch();
            var scoreRef = ScoresCol(uid).Document();
            batch.Set(scoreRef, new
            {
                ee,
                cy,
                pa,
                createdAt = FieldValue.ServerTimestamp
            });
            var updates = new Dictionary<string, object>
            {
                { "lastSelfDiagnosisAt", FieldValue.ServerTimestamp }
            };
            batch.Update(UserDoc(uid), updates);

            await batch.CommitAsync();
            return true;

        }
        catch (Exception e)
        {
            Debug.LogError("저장 실패 : " + e.Message);
            return false;
        }
    }

    // 최신 점수 가져오기
    public async Task<bool> GetRecentScore()
    {
        if (!AuthService.Instance.IsLoggedIn()) return false;
        string uid = AuthService.Instance.GetCurrentUserId();
        if (uid == null)
        {
            Debug.LogError("로그인된 사용자가 없습니다.");
            return false;
        }
        try
        {
            var snap = await ScoresCol(uid).OrderByDescending("createdAt").Limit(1).GetSnapshotAsync();
            if (snap.Count == 0)
            {
                Debug.LogError("snap = 0");
                return false;
            }
            var doc = snap.Documents.FirstOrDefault();
            if (doc == null)
            {
                Debug.LogError("doc = null");
                return false;
            }
            currentSurveyScore = new SurveyScore
            {
                ee = doc.GetValue<double>("ee"),
                cy = doc.GetValue<double>("cy"),
                pa = doc.GetValue<double>("pa"),
                createdAt = doc.ContainsField("createdAt") ? doc.GetValue<Timestamp>("createdAt") : Timestamp.FromDateTime(DateTime.UtcNow)
            };
            Debug.Log("ee : " + currentSurveyScore.ee + ", cy : " + currentSurveyScore.cy + ", pa : " + currentSurveyScore.pa + ", time : " + currentSurveyScore.createdAt);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("점수 로딩 실패 : " + e.Message);
            return false;
        }
    }

    // 설문지 수행할 시기인지 확인 (1번도 안했거나, 최근 진행된 설문지가 30일이 지났는지 확인)
    public async Task<bool> IsTimeToSurvey()
    {
        if (!AuthService.Instance.IsLoggedIn()) return false;
        string uid = AuthService.Instance.GetCurrentUserId();
        if (uid == null)
        {
            Debug.LogError("로그인된 사용자가 없습니다.");
            return false;
        }
        var user = await UserDoc(uid).GetSnapshotAsync();
        if (!user.ContainsField("lastSelfDiagnosisAt"))
        {
            Debug.LogError("lastSelfDiagnosisAt 필드가 없습니다.");
            return false;
        }
        if (user.GetValue<object>("lastSelfDiagnosisAt") == null)
        {
            Debug.Log("설문지를 진행한 적이 없습니다.");
            return true;
        }
        var last = user.GetValue<Timestamp>("lastSelfDiagnosisAt").ToDateTime();
        var days = (DateTime.UtcNow - last.ToUniversalTime()).TotalDays;
        return days >= 30.0;
    }

    // 차트 그리기용 점수 3개 가져오기 - 페이지 사용

    // 게임 레벨 저장하기
    public async Task SaveGameLevel(int level)
    {
        if (!AuthService.Instance.IsLoggedIn()) return;
        string uid = AuthService.Instance.GetCurrentUserId();
        if (uid == null)
        {
            Debug.LogError("로그인된 사용자가 없습니다.");
            return;
        }
        await UserDoc(uid).UpdateAsync(new Dictionary<string, object>
        {
            { "gameLevel", level }
        });
    }

    // 게임 레벨 가져오기
    public async Task<int?> LoadGameLevel()
    {
        if (!AuthService.Instance.IsLoggedIn()) return null;
        string uid = AuthService.Instance.GetCurrentUserId();
        if (uid == null)
        {
            Debug.LogError("로그인된 사용자가 없습니다.");
            return null;
        }
        var user = await UserDoc(uid).GetSnapshotAsync();
        if (!user.ContainsField("gameLevel"))
        {
            Debug.Log("gameLevel 필드가 없습니다.");
            return null;
        }
        return user.GetValue<int>("gameLevel");
    }

    // 게임 누적 점수 저장하기
    public async Task SaveGameTotalScore(int score)
    {
        if (!AuthService.Instance.IsLoggedIn()) return;
        string uid = AuthService.Instance.GetCurrentUserId();
        if (uid == null)
        {
            Debug.LogError("로그인된 사용자가 없습니다.");
            return;
        }
        await UserDoc(uid).UpdateAsync(new Dictionary<string, object>
        {
            { "totalScore", score }
        });
    }

    // 게임 누적 점수 가져오기
    public async Task<int?> LoadGameTotalScore()
    {
        if (!AuthService.Instance.IsLoggedIn()) return null;
        string uid = AuthService.Instance.GetCurrentUserId();
        if (uid == null)
        {
            Debug.LogError("로그인된 사용자가 없습니다.");
            return null;
        }
        var user = await UserDoc(uid).GetSnapshotAsync();
        if (!user.ContainsField("totalScore"))
        {
            Debug.Log("totalScore 필드가 없습니다.");
            return null;
        }
        return user.GetValue<int>("totalScore");
    }
}
