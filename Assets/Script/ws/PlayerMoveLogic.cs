using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

public class PlayerMoveLogic : MonoBehaviour
{

    private static PlayerMoveLogic Instance;
    public ContinuousMoveProvider moveProvider;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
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