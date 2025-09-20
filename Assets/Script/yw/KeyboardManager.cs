using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeyboardManager : MonoBehaviour
{
    [Header("Keyboard Root")]
    [SerializeField] private GameObject vrKeyboard;          // 카메라 자식으로 이미 배치된 루트

    [Header("Top Row (Q~P) Buttons in Order")]
    [SerializeField] private List<Button> topRowButtons;     // Q,W,E,R,T,Y,U,I,O,P (좌→우)

    [Header("Special Keys (자동 배선)")]
    [SerializeField] private Button spaceButton;             // Space
    [SerializeField] private Button backspaceButton;         // Backspace
    [SerializeField] private Button toggle123EngButton;      // 123↔Eng 토글
    [SerializeField] private TMP_Text numberToggleLabel;     // "123" ↔ "Eng" 라벨(선택)

    [Header("Optional Submit")]
    [SerializeField] private Button submitButtonOptional;    // (선택) Enter 동작 시 눌러줄 버튼(예: 로그인)

    private TMP_InputField _current;                         // 현재 타겟
    private bool _numberMode = false;

    private static readonly char[] Letters = "QWERTYUIOP".ToCharArray();
    private static readonly char[] Numbers = "1234567890".ToCharArray();

    private void Awake()
    {
        if (vrKeyboard) vrKeyboard.SetActive(false);         // 시작은 숨김
        ApplyTopRowLabels();                                 // 초기 라벨: 영문

        // === 특수키 자동 배선 (Enter 없음) ===
        if (spaceButton) { spaceButton.onClick.RemoveAllListeners(); spaceButton.onClick.AddListener(Space); }
        if (backspaceButton) { backspaceButton.onClick.RemoveAllListeners(); backspaceButton.onClick.AddListener(Backspace); }
        if (toggle123EngButton)
        {
            toggle123EngButton.onClick.RemoveAllListeners();
            toggle123EngButton.onClick.AddListener(ToggleTopRowMode);

            if (!numberToggleLabel)
                numberToggleLabel = toggle123EngButton.GetComponentInChildren<TMP_Text>(true);
        }
    }

    // ===== 필드 클릭 시(바인더에서 호출) =====
    public void ToggleFor(TMP_InputField target)
    {
        if (target == null) return;

        // 같은 필드 재클릭 시 닫기
        if (vrKeyboard.activeSelf && _current == target)
        {
            HideKeyboard();
            return;
        }

        // 새 타겟으로 전환 + 표시
        ShowFor(target);
    }

    public void ShowFor(TMP_InputField target)
    {
        _current = target;
        _current.ActivateInputField();
        MoveCaretToEnd();

        // ?? 열 때 항상 QWERTY로 초기화
        ResetToEnglishLayout();

        if (!vrKeyboard.activeSelf) vrKeyboard.SetActive(true);
    }

    public void HideKeyboard()
    {
        if (vrKeyboard) vrKeyboard.SetActive(false);
        _current = null;
    }

    // ===== 키 입력 =====
    public void InputChar(string s)
    {
        if (!IsReady() || string.IsNullOrEmpty(s)) return;

        string text = _current.text ?? string.Empty;
        (int start, int len) = GetSelection();

        if (len > 0)
        {
            _current.text = text.Remove(start, len).Insert(start, s);
            SetCaret(start + s.Length);
        }
        else
        {
            int caret = Mathf.Clamp(_current.stringPosition, 0, text.Length);
            _current.text = text.Insert(caret, s);
            SetCaret(caret + s.Length);
        }

        _current.ForceLabelUpdate();
    }

    public void Space() => InputChar(" ");

    public void Backspace()
    {
        if (!IsReady()) return;

        string text = _current.text ?? string.Empty;
        (int start, int len) = GetSelection();

        if (len > 0)
        {
            _current.text = text.Remove(start, len);
            SetCaret(start);
        }
        else
        {
            int caret = Mathf.Clamp(_current.stringPosition, 0, text.Length);
            if (caret == 0) return;

            // 서로게이트(이모지) 최소 대응
            int remove = (caret >= 2 && char.IsSurrogatePair(text, caret - 2)) ? 2 : 1;
            int idx = Mathf.Max(0, caret - remove);
            _current.text = text.Remove(idx, remove);
            SetCaret(idx);
        }

        _current.ForceLabelUpdate();
    }

    // (선택) Enter 동작이 필요할 때 외부 버튼/이벤트에 연결해서 사용
    public void Enter()
    {
        if (!IsReady()) return;

        // 1) TMP의 Submit 이벤트 호출
        _current.onSubmit?.Invoke(_current.text);
        _current.onEndEdit?.Invoke(_current.text);

        // 2) 선택: 연결돼 있으면 특정 버튼을 눌러주기(예: 로그인 버튼)
        submitButtonOptional?.onClick?.Invoke();

        HideKeyboard();
    }

    // ===== 123 ↔ Eng 토글 & 상단행 라벨/입력 =====
    public void ToggleTopRowMode()
    {
        _numberMode = !_numberMode;
        ApplyTopRowLabels();
    }

    private void ApplyTopRowLabels()
    {
        // 상단 10개(Q~P) 자동 라벨 및 클릭 페이로드 세팅
        for (int i = 0; i < topRowButtons.Count; i++)
        {
            if (!topRowButtons[i]) continue;

            var label = topRowButtons[i].GetComponentInChildren<TMP_Text>(true);
            if (!label) continue;

            char c = _numberMode ? Numbers[i] : Letters[i];
            label.text = c.ToString();

            // 현재 라벨로 입력되도록 클릭 리스너 갱신
            topRowButtons[i].onClick.RemoveAllListeners();
            string payload = c.ToString();
            topRowButtons[i].onClick.AddListener(() => InputChar(payload));
        }

        if (numberToggleLabel)
            numberToggleLabel.text = _numberMode ? "Eng" : "123";
    }

    // ===== 유틸 =====
    private bool IsReady() => vrKeyboard && vrKeyboard.activeSelf && _current;

    private void MoveCaretToEnd() => SetCaret(_current.text?.Length ?? 0);

    private (int start, int length) GetSelection()
    {
        int a = _current.selectionStringAnchorPosition;
        int b = _current.selectionStringFocusPosition;
        int start = Mathf.Min(a, b);
        int len = Mathf.Abs(a - b);
        return (start, len);
    }

    private void SetCaret(int pos)
    {
        _current.stringPosition = pos;
        _current.caretPosition = pos; // 시각적 캐럿 동기
        _current.selectionStringAnchorPosition = pos; // 선택 해제
        _current.selectionStringFocusPosition = pos; // 선택 해제
    }

    // ===== 추가: 항상 QWERTY로 초기화 =====
    private void ResetToEnglishLayout()
    {
        _numberMode = false;  // 숫자 모드 해제
        ApplyTopRowLabels();  // QWERTY 라벨/리스너로 재세팅
    }
}
