using UnityEngine;

public class WalkTypeManager : MonoBehaviour
{
    public GameObject walkUI;
    public void StartActive()
    {
        walkUI.SetActive(false);
        // 움직임 활성화
        PlayerMoveLogic.Instance.CanMove();
    }
    
    public void StartPassive()
    {
        walkUI.SetActive(false);
        // 애니메이션 시작 메서드 호출
    }
}