// ��� using ����

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class ButtonTeleport : MonoBehaviour
{
    [Header("XR")]
    public TeleportationProvider teleportProvider;
    public PlayerMoveLogic PlayerMoveLogic;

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
        StartCoroutine(AfterTeleportFinalize());
    }

    private IEnumerator AfterTeleportFinalize()
    {
        var system = teleportProvider.system;
        float t = 0f, timeout = 2f;

        while (system != null && system.busy && t < timeout)
        {
            t += Time.deltaTime;
            yield return null;
        }
        yield return null; // �� ������ ����

        // 4) ������ ���� ��� ����
        MeditationMapManager.Instance.FinalizeSwitch(targetWorld);

        if (spawnPoint.name == "SpawnMeditation")
        {
            PlayerMoveLogic.CanMove();
        }

        else
        {
            PlayerMoveLogic.StopMove();
        }

            // 5) ���̵带 ������ �������� �̵� (�÷��̾� ������ fallback���ε� ����)
            GuideMoveManager.Instance.MoveGuideTo(targetWorld, spawnPoint);
        GuideManager.Instance.setText("명상");
        

        isBusy = false;
        if (teleportButton) teleportButton.interactable = true;
    }
}
