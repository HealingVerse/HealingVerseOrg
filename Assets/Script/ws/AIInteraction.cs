using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

public class AIInteraction : MonoBehaviour
{
    public GameObject startBtn;
    public GameObject endBtn;
    public GameObject startTalkBtn;
    public GameObject loadingImg;
    public Transform playerRig; // XR Origin
    public Transform aiFrontPosition; // AI 앞에 고정될 위치
    public ContinuousMoveProvider moveProvider;
    public NLPManager nlp;
    public PlayerDataTest playerDataTest;

    void Start()
    {
        startBtn.SetActive(true);
        loadingImg.SetActive(false);
        endBtn.SetActive(false);
        startTalkBtn.SetActive(false);
    }

    public void StartAiService()
    {
        startBtn.SetActive(false);
        // 1. 플레이어 위치 이동 (y축은 유지)
        Vector3 targetPos = new Vector3(aiFrontPosition.position.x, playerRig.position.y, aiFrontPosition.position.z);
        playerRig.position = targetPos;

        // 2. 플레이어 이동 비활성화
        if (moveProvider != null)
            moveProvider.enabled = false;
        loadingImg.SetActive(true);
        if (ControllAIAnimation.Instance != null)
            ControllAIAnimation.Instance.LoadingAnim();
        nlp.StartNlp();
        playerDataTest.CompleteContent("AI 상담");
    }

    public void EndAiService()
    {
        startBtn.SetActive(true);
        loadingImg.SetActive(false);
        endBtn.SetActive(false);
        startTalkBtn.SetActive(false);
        if (ControllAIAnimation.Instance != null)
            ControllAIAnimation.Instance.IdleAnim();
        // 플레이어 이동 활성화
        if (moveProvider != null)
            moveProvider.enabled = true;
    }
}