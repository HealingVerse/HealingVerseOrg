using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

public class PlayerMoveLogic : MonoBehaviour
{
    public static PlayerMoveLogic Instance;
    public ContinuousMoveProvider moveProvider;
    public GameObject inventoryUI;

    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        if (inventoryUI.activeSelf)
            StopMove();
    }

    public void CanMove()
    {
        // 플레이어 이동 활성화
        if (moveProvider != null)
        {
            moveProvider.enabled = true;
            Debug.Log("Player Can Move");
        }
    }
    public void StopMove()
    {
        // 플레이어 이동 비활성화
        if (moveProvider != null)
        {
            moveProvider.enabled = false;
            Debug.Log("Player Can't Move");
        }
    }
}