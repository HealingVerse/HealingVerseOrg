// ��� using ����

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class ButtonTeleport : MonoBehaviour
{
    [Header("XR")]
    public TeleportationProvider teleportProvider;

    [Header("Destination")]
    public Transform spawnPoint;
    public MeditationWorld targetWorld = MeditationWorld.Base;

    [Header("UI")]
    public Button teleportButton;
    [Header("Data")]
    public PlayerDataTest player;

    private bool isBusy = false;

    void Start()
    {
        if (teleportButton != null)
            teleportButton.onClick.AddListener(OnClickTeleportButton);
    }

    public void OnClickTeleportButton()
    {
        if (isBusy) return;
        if (teleportProvider == null || spawnPoint == null || MeditationMapManager.Instance == null)
        {
            Debug.LogError("[ButtonTeleport] Missing refs (teleportProvider/spawnPoint/Manager).");
            return;
        }

        isBusy = true;
        if (teleportButton) teleportButton.interactable = false;

        // 1) ������ �� �̸� �ѵα�
        MeditationMapManager.Instance.PreActivate(targetWorld);

        // 2) �ڷ���Ʈ ��û
        TeleportRequest request = new TeleportRequest
        {
            destinationPosition = spawnPoint.position,
            destinationRotation = spawnPoint.rotation
        };
        teleportProvider.QueueTeleportRequest(request);
        player.CompleteContent("명상");

        // 3) �Ϸ� �� ����
        AfterTeleportFinalize();
    }

    private void AfterTeleportFinalize()
    {
        MeditationMapManager.Instance.FinalizeSwitch(targetWorld);
        GuideMoveManager.Instance.MoveGuideTo(targetWorld, spawnPoint);
        isBusy = false;
        if (teleportButton) teleportButton.interactable = true;
        if(targetWorld == MeditationWorld.Base)
        {
            SessionManager.Instance.End();
            PlayerMoveLogic.Instance.CanMove();
        }
        else
        {
            PlayerMoveLogic.Instance.StopMove();
        }
    }
}
