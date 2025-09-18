using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CardController : MonoBehaviour
{
    public GameObject front;
    public GameObject back;
    public int pairId;  // 같은 숫자면 한 쌍으로 취급
    public bool IsFaceUp { get; private set; } = false;
    public bool IsMatched { get; private set; } = false;

    public void SetFrontSprite(Sprite s)
    {
        if (!front) return;
        var r = front.GetComponent<SpriteRenderer>();
        if (r) r.sprite = s;
    }
    public void SetBackSprite(Sprite s)
    {
        if (!back) return;
        var r = back.GetComponent<SpriteRenderer>();
        if (r) r.sprite = s;
    }
    void Awake()
    {
        // 시작 상태: 뒷면 보이기
        ShowBack();
    }

    public void RevealInstant()   // 프리뷰용: 즉시 앞면
    {
        if (IsMatched) return;
        IsFaceUp = true;
        ShowFront();
    }

    public void HideInstant()     // 프리뷰용: 즉시 뒷면
    {
        if (IsMatched) return;
        IsFaceUp = false;
        ShowBack();
    }
   
    public void PlayerFlipUp()
    {
        if (IsMatched) return;
        if (MatchManager.Instance && MatchManager.Instance.InputLocked) return;
        if (IsFaceUp) return;                 // 이미 앞면이면 무시 (토글 금지)

        // 앞면으로
        IsFaceUp = true;
        ShowFront();

        // 선택 통지 → 두 장 되면 매칭 판정
        if (MatchManager.Instance) MatchManager.Instance.Select(this);
    }

    public void ForceFlipDown()
    {
        if (IsMatched) return; // 매치된 카드는 그대로 유지
        IsFaceUp = false;
        ShowBack();
    }

    public void LockMatched()
    {
        IsMatched = true;
        ShowFront();
    }

    void ShowFront()
    {
        if (front) front.SetActive(true);
        if (back) back.SetActive(false);
    }

    void ShowBack()
    {
        if (front) front.SetActive(false);
        if (back) back.SetActive(true);
    }
    void OnMouseDown()
    {
        // PC 테스트용: 마우스 클릭으로도 Flip
        PlayerFlipUp(); // MatchManager의 InputLocked/IsMatched 체크는 Flip()에서 이미 처리
    }

}
