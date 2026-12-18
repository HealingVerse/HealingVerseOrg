using UnityEngine;

public class CardController : MonoBehaviour
{
    [Header("Parts")]
    public GameObject front;
    public GameObject back;

    [Header("Game State")]
    public int pairId;
    public bool IsFaceUp { get; private set; } = false;
    public bool IsMatched { get; private set; } = false;

    [Header("Visual (optional)")]
    public int frontOrderInLayer = 10;
    public int backOrderInLayer = 0;
    public float frontZOffset = -0.001f;  // 카메라쪽(-), 뒤(+)
    public float backZOffset = 0.001f;

    SpriteRenderer fr, br;

    // --- 에디터에서 자동 배선 ---
    void Reset() => AutoAssign();
    void OnValidate() => AutoAssign();
    void AutoAssign()
    {
        if (!front) front = transform.Find("Front")?.gameObject;
        if (!back) back = transform.Find("Back")?.gameObject;
    }

    void Awake()
    {
        AutoAssign();

        if (front) { fr = front.GetComponent<SpriteRenderer>(); front.transform.localPosition = new Vector3(0, 0, frontZOffset); }
        if (back) { br = back.GetComponent<SpriteRenderer>(); back.transform.localPosition = new Vector3(0, 0, backZOffset); }

        if (fr) fr.sortingOrder = frontOrderInLayer;
        if (br) br.sortingOrder = backOrderInLayer;

        ShowBack(); // 시작은 뒷면
    }

    // ----- 외부(보드 스포너)에서 호출 -----
    public void SetFrontSprite(Sprite s) { if (fr) fr.sprite = s; }
    public void SetBackSprite(Sprite s) { if (br) br.sprite = s; }

    // ----- 입력 진입점 -----
    public void PlayerFlipUp()
    {
        if (IsMatched) return;
        if (MatchManager.Instance && MatchManager.Instance.InputLocked) return;
        if (IsFaceUp) return;

        IsFaceUp = true;
        ShowFront();

        // 선택 전달(판정은 MatchManager가 수행)
        MatchManager.Instance?.Select(this);
    }

#if UNITY_EDITOR
    // PC 테스트용 클릭
    void OnMouseDown() => PlayerFlipUp();
#endif

    // ----- 상태 제어 -----
    public void ForceFlipDown()
    {
        if (IsMatched) return;
        IsFaceUp = false;
        ShowBack();
    }

    public void LockMatched()
    {
        IsMatched = true;
        ShowFront();
    }

    public void RevealInstant() { if (!IsMatched) { IsFaceUp = true; ShowFront(); } }
    public void HideInstant() { if (!IsMatched) { IsFaceUp = false; ShowBack(); } }

    // ----- 표시 스위치 -----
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
}
