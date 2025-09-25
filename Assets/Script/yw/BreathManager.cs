using UnityEngine;
using UnityEngine.UI;

public class BreathManager : MonoBehaviour
{
    [Header("Breath UI Elements")]
    [SerializeField] private Button BreathButton;

    [Header("Breath Object")]
    [SerializeField] private GameObject BreathObject;
    [SerializeField] private GameObject MainObject;

    private bool isBreathing = false;   // 숨쉬기 활성 여부
    private float elapsed = 0f;         // 시간 누적
    private float cycleTime = 10f;      // 한 번 들이마시고 내쉬는 데 걸리는 시간

    // 추가: 외부에서 읽기만 가능
    public bool IsBreathing => isBreathing;

    private void Awake()
    {
        BreathButton.onClick.AddListener(OnBreathButtonClick);
    }

    private void Start()
    {
        BreathObject.SetActive(false);
    }

    private void Update()
    {
        if (!isBreathing) return;

        elapsed += Time.deltaTime;

        // 0 ~ 1 ~ 0 순환하는 파형 (Mathf.Sin을 0~1로 변환)
        float t = (Mathf.Sin((elapsed / cycleTime) * Mathf.PI * 2f) + 1f) / 2f;

        // 최소 0.3배 ~ 최대 1.2배
        float scale = Mathf.Lerp(0.3f, 1.2f, t);

        BreathObject.transform.localScale = new Vector3(scale, scale, scale);
    }

    public void OnBreathButtonClick()
    {
        isBreathing = !isBreathing;

        if (isBreathing)
        {
            BreathObject.SetActive(true);
            if (MainObject) MainObject.SetActive(false);
            GuideManager.Instance.setText("이펙트에 맞춰 호흡해보세요.");
            elapsed = 0f; // 시간 리셋
        }
        else
        {
            BreathObject.transform.localScale = Vector3.one; // 초기 크기
            BreathObject.SetActive(false);
            if (MainObject) MainObject.SetActive(true);
            GuideManager.Instance.setText("");
        }
    }

    public void SwitchEffect()
    {
        isBreathing = false;
        BreathObject.transform.localScale = Vector3.one; // 초기 크기
        BreathObject.SetActive(false);
        if (MainObject) MainObject.SetActive(true);
        GuideManager.Instance.setText("");
    }
}
