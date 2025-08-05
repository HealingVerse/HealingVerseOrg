using UnityEngine;
using TMPro;
using System.Collections;

public class NpcDialogueManagerFollowPlayer : MonoBehaviour
{
    public NpcInteractionFollowPlayer npc;
    public PlayerDataTest playerData;

    public GameObject npcDialogBox;
    private TextMeshProUGUI npcText;
    private Animator anim;

    private NpcDialogueData npcDialogueData = new NpcDialogueData();
    private int dialogueIndex = 0;
    private bool isDialogueActive = false;
    private bool hasShownRecommendations = false;
    private bool isEndingSoon = false;
    public int playCount = 1;
    private string animationName = "YourAnimationName";
    private bool isAnimating = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        if (npcDialogBox != null)
        {
            npcText = npcDialogBox.GetComponentInChildren<TextMeshProUGUI>();
            npcDialogBox.SetActive(false);
        }
        dialogueIndex = 0;
    }

    void Update()
    {
        if (!isDialogueActive) return;
        if (isAnimating) return;
        if (isEndingSoon) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            ShowNextSentence();
        }
        else if (npc.rightHandPrimaryButton.action.WasPressedThisFrame())
        {
            ShowNextSentence();
        }
    }

    public void StartDialogue()
    {
        if (playerData == null || npc == null) return;

        npc.StartTalk();
        isDialogueActive = true;
        hasShownRecommendations = false;
        isEndingSoon = false;

        npcDialogBox.SetActive(true);
    }

    public void EndDialogue()
    {
        npcDialogBox.SetActive(false);
        npc.EndTalk();
        isDialogueActive = false;
    }

    private void ShowNextSentence()
    {
        var completed = playerData.completedContents;
        isAnimating = true;
        // 아직 공감해야 할 콘텐츠가 남아 있다면
        if (dialogueIndex < completed.Count)
        {
            string content = completed[dialogueIndex];
            npcText.text = npcDialogueData.GetSupportMessageFor(content);
            PlayEmotionAnim(content);
            ++dialogueIndex;
        }
        // 공감 끝났고, 추천 아직 안했으면
        else if (!hasShownRecommendations)
        {
            NpcDialogueData.SpecialDialogueType type;
            npcText.text = npcDialogueData.GetRemainingRecommendationMessage(playerData, out type);
            hasShownRecommendations = true;
            switch (type)
            {
                case NpcDialogueData.SpecialDialogueType.ExpertRecommend:
                    anim.SetBool("Cry", true);
                    setEmotion(8);
                    StartCoroutine(WaitForAnimationToEnd("Cry"));
                    break;
                case NpcDialogueData.SpecialDialogueType.FinalThanks:
                    anim.SetBool("Win", true);
                    setEmotion(1);
                    StartCoroutine(WaitForAnimationToEnd("Win"));
                    break;
                default:
                    anim.SetBool("LookingFor", true);
                    setEmotion(4);
                    StartCoroutine(WaitForAnimationToEnd("LookingFor"));
                    break;
            }
        }
        // 그 외 → 랜덤 응원 메시지 반복 출력
        else
        {
            npcText.text = npcDialogueData.GetRandomEncouragement();
            isEndingSoon = true;
            // 2초 후 대화 종료
            Invoke(nameof(EndDialogue), 2f);
            animationName = "Dance0";
            npc.robotColorManager.isRainbowCycles = true;
            setEmotion(1);
            StartCoroutine(PlayAnimationMultipleTimes());
        }
    }
    private void PlayEmotionAnim(string type)
    {
        switch (type)
        {
            case "자연 산책":
                anim.SetBool("Laught", true);
                setEmotion(1);
                StartCoroutine(WaitForAnimationToEnd("Laught"));
                break;
            case "명상":
                anim.SetBool("Thumb", true);
                setEmotion(9);
                StartCoroutine(WaitForAnimationToEnd("ThumbsUp"));
                break;
            case "AI 상담":
                anim.SetBool("Thumb", true);
                setEmotion(9);
                StartCoroutine(WaitForAnimationToEnd("ThumbsUp"));
                break;
            case "성취감 게임":
                anim.SetBool("Win", true);
                setEmotion(1);
                StartCoroutine(WaitForAnimationToEnd("Win"));
                break;
            default:
                resetEmo();
                isAnimating = false;
                break;
        }
    }
    void resetEmo()
    {
        setEmotion(0);
        anim.SetBool("reset", true);
    }
    public void setEmotion(int emoNumber)
    {
        npc.robotColorManager.ChangeBodyColor(emoNumber);
        npc.emotionChanger.SetEmotionEyes(emoNumber);
        npc.emotionChanger.SetEmotionMouth(emoNumber);
    }
    IEnumerator PlayAnimationMultipleTimes()
    {
        for (int i = 0; i < playCount; i++)
        {
            anim.SetBool(animationName, true);
            yield return new WaitForSeconds(playCount);
        }
        anim.SetBool(animationName, false);
        npc.robotColorManager.isRainbowCycles = false;
        anim.SetBool("reset", true);
        resetEmo();
        isAnimating = false;
    }
    IEnumerator WaitForAnimationToEnd(string stateName)
    {
        isAnimating = true;

        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

        // 대기: 상태가 전환될 때까지
        while (!stateInfo.IsName(stateName))
        {
            yield return null;
            stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        }

        // 대기: 애니메이션이 끝날 때까지
        while (stateInfo.IsName(stateName) && stateInfo.normalizedTime < 1.0f)
        {
            yield return null;
            stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        }
        resetEmo();
        // 애니메이션 완료
        isAnimating = false;
    }
}
