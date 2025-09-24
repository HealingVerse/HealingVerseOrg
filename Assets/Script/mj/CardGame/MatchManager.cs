using System.Collections;
using UnityEngine;

public class MatchManager : MonoBehaviour
{
    public static MatchManager Instance;
    public void SetInputLock(bool v) { InputLocked = v; }

    [Header("설정")]
    public float mismatchFlipDelay = 0.5f; // 틀렸을 때 다시 뒤집는 지연
    public int scorePerMatch = 100;        // 한 쌍당 점수
    public int streakBonus = 30;            // 연속 보너스 점수

    [Header("상태")]
    public bool InputLocked { get; private set; } = false;
    CardController first;
    CardController second;

    int matchedPairs = 0;
    int currentStreak = 0;

    void Awake() { Instance = this; }

    // 카드가 '앞면'이 된 순간 호출됨
    public void Select(CardController card)
    {
        if (InputLocked || card.IsMatched) return;

        // 같은 카드를 두 번 연속 선택 방지
        if (first == card) return;

        if (first == null)
        {
            first = card;
            return;
        }

        if (second == null)
        {
            second = card;
            StartCoroutine(Evaluate());
        }
    }

    IEnumerator Evaluate()
    {
        InputLocked = true;

        if (first.pairId == second.pairId)
        {
            first.LockMatched();
            second.LockMatched();
            matchedPairs++;
            currentStreak++;

            // 연속 보너스는 두 번째 매치부터
            int add = scorePerMatch;
            if (currentStreak >= 2)
                add += (currentStreak - 1) * streakBonus;

            // 점수 반영
            if (GameFlowManager.Instance && GameFlowManager.Instance.hud)
            {
                GameFlowManager.Instance.hud.AddScore(add);
                GameFlowManager.Instance.hud.SetStreak(currentStreak);
            }

            // 모든 쌍 완료 → 클리어 처리
            if (matchedPairs >= GameFlowManager.Instance.pairCount)
            {
                GameFlowManager.Instance.LevelClear();
            }
            yield return null;
        }
        else
        {
            // 매치 실패 → 스트릭 초기화
            currentStreak = 0;

            // 플레이어가 내리지 못하므로 매니저가 내려줌
            yield return new WaitForSeconds(mismatchFlipDelay);
            first.ForceFlipDown();
            second.ForceFlipDown();

            if (GameFlowManager.Instance && GameFlowManager.Instance.hud)
                GameFlowManager.Instance.hud.SetStreak(0);
        }

        first = null;
        second = null;
        InputLocked = false;
    }

    public void ResetForNewLevel()
    {
        InputLocked = false;
        first = null;
        second = null;
        matchedPairs = 0;
        currentStreak = 0;
    }
}
