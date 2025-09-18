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
            gm.StartLevel(gm.currentLevel, gm.pairCount, gm.remainingTime);
        }
    }

    public void OnNextLevel()
    {
        var gm = GameFlowManager.Instance;
        if (gm)
        {
            gameObject.SetActive(false);
            gm.StartLevel(gm.currentLevel + 1, gm.pairCount + 2, gm.remainingTime + 20f);
        }
    }

    public void OnExitToStart()
    {
        if (exitAction) exitAction.ExitToStart();
    }
}
