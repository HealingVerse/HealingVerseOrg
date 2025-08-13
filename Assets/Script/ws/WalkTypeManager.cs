using UnityEngine;

public class WalkTypeManager : MonoBehaviour
{
    public GameObject walkUI;
    public PlayerDataTest playerData;
    public void StartActive()
    {
        walkUI.SetActive(false);
        // 움직임 활성화
        PlayerMoveLogic.Instance.CanMove();
        playerData.CompleteContent("자연 산책");
    }
    
    public void StartPassive()
    {
        walkUI.SetActive(false);
        // 애니메이션 시작 메서드 호출
        playerData.CompleteContent("자연 산책");
    }
}