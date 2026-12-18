using UnityEngine;

public class FailPanelUI : MonoBehaviour
{
    public void OnRestart()
    {
        gameObject.SetActive(false);
        GameFlowManager.Instance?.RestartCurrentLevel();
    }

    public ExitToStartAction exitAction;

    public void OnExitToStart()
    {
        gameObject.SetActive(false);
        exitAction?.ExitToStart();
    }
}
