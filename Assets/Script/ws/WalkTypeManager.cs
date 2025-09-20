using UnityEngine;

public class WalkTypeManager : MonoBehaviour
{
    public GameObject walkUI;
    public PlayerDataTest playerData;
    public AutoPathWalkXRI autoPathWalk;
    public void StartActive()
    {
        walkUI.SetActive(false);
        // 움직임 활성화
        //PlayerMoveLogic.Instance.CanMove();
        playerData.CompleteContent("자연 산책");
    }
    
    public void StartPassive()
    {
        walkUI.SetActive(false);
        //PlayerMoveLogic.Instance.CanMove();
        // 산책 애니메이션 시작
        if (autoPathWalk != null)
        {
            autoPathWalk.StartWalk();
        }
        playerData.CompleteContent("자연 산책");
    }
}