using UnityEngine;

public class ClearPanelUI : MonoBehaviour
{
    public ExitToStartAction exitAction;
    public void OnRestart()
    {
        var gm = GameFlowManager.Instance;
        if (gm)
        {
            gameObject.SetActive(false);
            gm.StartLevel(gm.currentLevel);
        }
    }

    public void OnNextLevel()
    {
        var gm = GameFlowManager.Instance;
        if (gm)
        {
            gameObject.SetActive(false);
            gm.StartLevel(gm.currentLevel + 1);
        }
    }

    public void OnExitToStart()
    {
        if (exitAction) exitAction.ExitToStart();
    }
}
