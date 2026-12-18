using TMPro;
using UnityEngine;

public class GuideManager : MonoBehaviour
{
    public static GuideManager Instance;

    private GuideManagerInterface narration;
    private GuideManagerInterface breathManager;

    private bool isBreath;
    private bool isNarration;

    [Header("text")]
    [SerializeField] private TextMeshProUGUI textObject;

    //이펙트 끈 상태 이펙트 키고 끄는 로직은 Breath와 Narraion에서

    void Awake()
    {

        isBreath = false;
        isNarration = false;

        if (Instance == null) Instance = this;
        
        else
        {
            Destroy(gameObject);
        }

        narration = GetComponent<NarrationManager>();
        breathManager = GetComponent<BreathManager>();
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void EndSession()
    {
        narration?.Stop();
        breathManager?.Stop();
        setText("세션이 종료되었습니다.");
    }

    public void StartNarrationExclusive()
    {
        if (isBreath) breathManager?.Stop();
    }

    public void StartBreathExclusive()
    {
        if (isNarration) narration?.Stop();
    }


    public void SwitchToNarration(bool stopCurrent = true)
    {
        if (stopCurrent && isBreath) breathManager?.Stop();
        narration?.Play();
    }

    public void SwitchToBreath(bool stopCurrent = true)
    {
        if (stopCurrent && isNarration) narration?.Stop();
        breathManager?.Play();
    }

    // ========= (3) 상태 확인 =========
    public void NarrationCondition()
    {
        isNarration = !isNarration;
    }

    public void BreathCondition()
    {
        isBreath = !isBreath;
    }
    // 메소드 추가 및 수정    

    public void setText(string str)
    {
        if (textObject != null)
        {
            textObject.text = str;
        }
    }

    public void EnableGuide()
    {
        gameObject.SetActive(true);
    }

    public void DisableGuide()
    {
        gameObject.SetActive(false);
    }
}
