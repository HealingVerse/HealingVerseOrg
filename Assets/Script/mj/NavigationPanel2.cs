using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Threading.Tasks;

public class NavigationPanel2 : MonoBehaviour
{
    // ===== 연결 컴포넌트 =====
    public GameObject InventoryUI;                 // 설문 패널(전체 UI) 루트. 종료 시 숨김 처리
    public QuestionPanelController QuestionPanelController; // 질문 텍스트를 바꾸는 컨트롤러(Q1~Q15)
    public Button nextButton;                      // 다음 문항 버튼
    public Button backButton;                      // 이전 문항 버튼
    public Button endButton;                       // 종료/제출 버튼(모든 문항 응답 시에만 보이게)
    public PlayerDataTest playerData;              // 점수 전달 대상(EE/CY/PA 세트)

    // ===== Slider UI =====
    public Slider responseSlider;                  // 0~6 정수값을 선택하는 슬라이더(핸들 드래그)
    public TextMeshProUGUI leftLabel;              // 좌측 라벨(기본: "매우 그렇지 않다")
    public TextMeshProUGUI midLabel;               // 가운데 라벨("보통")
    public TextMeshProUGUI rightLabel;             // 우측 라벨(기본: "매우 그렇다")

    // ===== 내부 상태 =====
    private const int NumQuestions = 15;           // 총 문항 수
    private const int ReverseStartIndex = 9;       // 0-based 기준 Q10(=index 9)부터 역채점

    private int[] selectedPointArray;              // 각 문항의 "원시값" 저장(0~6). 미응답은 -1
    private int seperateSection;                   // 현재 문항(1~15). UI/사람 읽기용 번호

    // 도메인별 합계(EE: 1~5, CY: 6~9, PA: 10~15)
    private double EEPoint, CYPoint, PAPoint;

    // 라벨 고정 문자열(라벨은 문항 유형에 따라 좌/우가 바뀜. 저장 로직에는 영향 없음)
    private const string VeryDisagree = "매우 그렇지 않다";
    private const string Neutral = "보통";
    private const string VeryAgree = "매우 그렇다";

    private bool _started = false;   // Start가 끝났는지 플래그

    void Start()
    {
        // 제출 버튼은 초기에는 숨김(모든 문항 응답 완료 시에만 표시)
        endButton.gameObject.SetActive(false);

        // 점수 및 응답 배열 초기화
        EEPoint = CYPoint = PAPoint = 0;
        selectedPointArray = new int[NumQuestions];
        for (int i = 0; i < NumQuestions; i++) selectedPointArray[i] = -1;

        // 첫 문항부터 시작(1-based)
        seperateSection = 1;

        // 슬라이더 기본 세팅(에디터 설정과 무관하게 안전 재설정)
        responseSlider.minValue = 0;
        responseSlider.maxValue = 6;
        responseSlider.wholeNumbers = false; // true로 하면 1단위로 뚝뚝 끊겨서 이동함
        responseSlider.onValueChanged.AddListener(OnSliderChanged);

        // 현재 문항의 기존 응답 복원(처음엔 기본값 3으로 표시) + 라벨 텍스트 세팅
        RestoreSliderForCurrentQuestion();
        UpdateScaleLabels();

        // 버튼 이벤트 바인딩
        nextButton.onClick.AddListener(OnNextButtonClicked);
        backButton.onClick.AddListener(OnBackButtonClicked);
        endButton.onClick.AddListener(OnEndButtonClicked);

        // 맨 처음엔 Back 비활성/Next 활성 상태가 되도록
        UpdateNavButtonInteractable();

        _started = true;             // <- Start 완료 표시
    }
    // 패널이 다시 켜질 때마다 초기화
    void OnEnable()
    {
        if (_started) ResetSurvey(); // Start 이전 호출 방지
    }

    // 설문 전체 초기화
    private void ResetSurvey()
    {
        // 점수/응답 초기화
        EEPoint = CYPoint = PAPoint = 0;

        if (selectedPointArray == null || selectedPointArray.Length != NumQuestions)
            selectedPointArray = new int[NumQuestions];

        for (int i = 0; i < NumQuestions; i++) selectedPointArray[i] = -1;

        // 첫 문항으로
        seperateSection = 1;
        if (QuestionPanelController != null)
            QuestionPanelController.ResetToFirst();

        // 슬라이더/라벨/버튼 상태 초기화
        RestoreSliderForCurrentQuestion(); // 현재 네 코드에서는 -1이면 배열에도 3 저장됨
        UpdateScaleLabels();
        UpdateNavButtonInteractable();
        endButton.gameObject.SetActive(AllQuestionsAnswered());
    }

    // 슬라이더 값이 바뀔 때마다 현재 문항의 "원시값(0~6)"을 저장
    // 주의: 저장은 항상 덮어쓰기이므로 중간 변경이 누적되지 않음
    private void OnSliderChanged(float value)
    {
        selectedPointArray[CurrentIndex()] = Mathf.RoundToInt(value);
        endButton.gameObject.SetActive(AllQuestionsAnswered()); // 모든 문항에 답했는지 체크
    }

    // 다음 문항으로 이동
    public void OnNextButtonClicked()
    {
        if (seperateSection >= NumQuestions) return; // 마지막 문항이면 무시

        // 질문 텍스트 다음으로 전환
        QuestionPanelController.setText(true);
        seperateSection++;

        // 새 문항의 기존 응답 복원(없으면 3으로 표시), 라벨 좌/우 갱신
        RestoreSliderForCurrentQuestion();
        UpdateScaleLabels();

        // 제출 버튼 표시 여부 갱신 + 내비 버튼 활성/비활성 갱신
        endButton.gameObject.SetActive(AllQuestionsAnswered());
        UpdateNavButtonInteractable();
    }

    // 이전 문항으로 이동
    public void OnBackButtonClicked()
    {
        if (seperateSection <= 1) return; // 첫 문항이면 무시

        // 질문 텍스트 이전으로 전환
        QuestionPanelController.setText(false);
        seperateSection--;

        // 이전 문항의 기존 응답 복원, 라벨 좌/우 갱신
        RestoreSliderForCurrentQuestion();
        UpdateScaleLabels();

        // 제출 버튼 표시 여부 갱신 + 내비 버튼 활성/비활성 갱신
        endButton.gameObject.SetActive(AllQuestionsAnswered());
        UpdateNavButtonInteractable();
    }

    public async void OnEndButtonClicked()
    {
        await EndServey();   // 계산/저장 완료까지 기다림
        ResetSurvey();       // 다음 사용을 위해 내부 상태 미리 초기화
    }
    public async Task EndServey()
    {
        // 설문 패널 숨김
        InventoryUI.SetActive(false);

        // 합계 재설정(누적 방지) 후 루프 합산
        EEPoint = CYPoint = PAPoint = 0;

        for (int i = 0; i < NumQuestions; i++)
        {
            // 안전장치: 혹시나 비정상 값이 들어와도 0~6으로 클램프
            int raw = Mathf.Clamp(selectedPointArray[i], 0, 6);

            // 역채점 문항(Q10~Q15)만 6-raw로 변환. 저장은 원시값 그대로 유지.
            int score = IsReverse(i) ? (6 - raw) : raw;

            // 도메인별 합산: i=0..4(EE), 5..8(CY), 9..14(PA)
            if (i <= 4) EEPoint += score;        // Q1~Q5
            else if (i <= 8) CYPoint += score;   // Q6~Q9
            else PAPoint += score;               // Q10~Q15
        }

        // 디버그 로그
        Debug.Log($"EE Point : {EEPoint}");
        Debug.Log($"CY Point : {CYPoint}");
        Debug.Log($"PA Point : {PAPoint}");

        // 외부 시스템에 점수 전달 + UI 전환/플레이어 이동 허용
        double scoreEE = Math.Round(EEPoint / 5, 2, MidpointRounding.AwayFromZero);
        double scoreCY = Math.Round(CYPoint / 4, 2, MidpointRounding.AwayFromZero);
        double scorePA = Math.Round(PAPoint / 6, 2, MidpointRounding.AwayFromZero);
        playerData.SetUserScore(scoreEE, scoreCY, scorePA);
        //SettingsUIManager.Instance.AppearSettings();
        //PlayerMoveLogic.Instance.CanMove();
        // DB에 점수 저장
        bool result = await UserDataLoader.Instance.SaveSurveyScore(scoreEE, scoreCY, scorePA);
    }

    // ===== 헬퍼 =====

    // 현재 문항의 0-based 인덱스(배열 접근용)
    private int CurrentIndex() => seperateSection - 1;

    // 역채점 여부: Q10~Q15(=index 9~14)만 true
    private bool IsReverse(int zeroBasedIndex)
    {
        return zeroBasedIndex >= ReverseStartIndex;
    }

    // 현재 문항의 저장된 값을 슬라이더에 복원
    // 저장된 값이 없으면 UI표기는 3(보통)으로만 보여주고, 실제 저장 배열은 -1 그대로 유지됨
    private void RestoreSliderForCurrentQuestion()
    {
        int idx = CurrentIndex();
        int saved = selectedPointArray[idx];

        if (saved == -1)
        {
            // 최초 방문 시 '보통(3)'을 실제 응답으로도 기록
            selectedPointArray[idx] = 3;
            responseSlider.SetValueWithoutNotify(3);   // 이벤트 없이 표시만
        }
        else
        {
            responseSlider.SetValueWithoutNotify(saved);
        }
    }

    // 문항 이동 시 라벨 자동 교체
    // 일반 문항:   [좌: 매우 그렇지 않다] [중: 보통] [우: 매우 그렇다]
    // 역채점 문항: [좌: 매우 그렇다]     [중: 보통] [우: 매우 그렇지 않다]
    private void UpdateScaleLabels()
    {
        // 라벨이 연결되지 않았으면 아무 것도 하지 않음(옵션)
        if (leftLabel == null || midLabel == null || rightLabel == null) return;

        bool reverse = IsReverse(CurrentIndex());
        if (!reverse)
        {
            leftLabel.text = VeryDisagree;
            midLabel.text = Neutral;
            rightLabel.text = VeryAgree;
        }
        else
        {
            leftLabel.text = VeryAgree;
            midLabel.text = Neutral;
            rightLabel.text = VeryDisagree;
        }
    }

    // 모든 문항이 응답되었는지 검사(= -1이 남아있지 않은가)
    private bool AllQuestionsAnswered()
    {
        for (int i = 0; i < NumQuestions; i++)
            if (selectedPointArray[i] == -1) return false;
        return true;
    }

    // 이전/다음 버튼의 활성 상태를 현재 위치에 맞게 갱신
    private void UpdateNavButtonInteractable()
    {
        backButton.interactable = seperateSection > 1;
        nextButton.interactable = seperateSection < NumQuestions;
    }
}