using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;


public class CardController : MonoBehaviour
{
    public GameObject front;
    public GameObject back;
    public int pairId;  // ���� ���ڸ� �� ������ ���
    public bool IsFaceUp { get; private set; } = false;
    public bool IsMatched { get; private set; } = false;

    XRBaseInteractable interactable;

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
        // ���� ����: �޸� ���̱�
        ShowBack();

        // XR ��ȣ�ۿ� ������Ʈ ��������
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();

        // XR ��Ʈ�ѷ��� Select �Է��� ���� ����
        interactable.selectEntered.AddListener(OnSelectEntered);
    }

    void OnSelectEntered(SelectEnterEventArgs args)
    {
        PlayerFlipUp();
    }

    public void RevealInstant()   // �������: ��� �ո�
    {
        if (IsMatched) return;
        IsFaceUp = true;
        ShowFront();
    }

    public void HideInstant()     // �������: ��� �޸�
    {
        if (IsMatched) return;
        IsFaceUp = false;
        ShowBack();
    }
   
    public void PlayerFlipUp()
    {
        if (IsMatched) return;
        if (MatchManager.Instance && MatchManager.Instance.InputLocked) return;
        if (IsFaceUp) return;                 // �̹� �ո��̸� ���� (��� ����)

        // �ո�����
        IsFaceUp = true;
        ShowFront();

        // ���� ���� �� �� �� �Ǹ� ��Ī ����
        if (MatchManager.Instance) MatchManager.Instance.Select(this);
    }

    public void ForceFlipDown()
    {
        if (IsMatched) return; // ��ġ�� ī��� �״�� ����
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
        // PC �׽�Ʈ��: ���콺 Ŭ�����ε� Flip
        PlayerFlipUp(); // MatchManager�� InputLocked/IsMatched üũ�� Flip()���� �̹� ó��
    }

}
