using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using System.Collections;

public class ButtonTeleport : MonoBehaviour
{
    [Header("XR")]
    public TeleportationProvider teleportProvider;

    [Header("Destination")]
    public Transform spawnPoint;
    public MeditationWorld targetWorld = MeditationWorld.Base;

    [Header("UI")]
    public Button teleportButton;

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

        // 1) 목적지 맵 미리 켜두기
        MeditationMapManager.Instance.PreActivate(targetWorld);

        // 2) 텔레포트 요청
        TeleportRequest request = new TeleportRequest
        {
            destinationPosition = spawnPoint.position,
            destinationRotation = spawnPoint.rotation
        };
        teleportProvider.QueueTeleportRequest(request);

        // 3) 완료 후 정리
        StartCoroutine(AfterTeleportFinalize());
    }

    private IEnumerator AfterTeleportFinalize()
    {
        var system = teleportProvider.system;
        float t = 0f, timeout = 2f;

        // 텔레포트 진행 대기
        while (system != null && system.busy && t < timeout)
        {
            t += Time.deltaTime;
            yield return null;
        }

        // 한 프레임 여유
        yield return null;

        // 4) 목적지 제외 모두 끄기
        MeditationMapManager.Instance.FinalizeSwitch(targetWorld);

        isBusy = false;
        if (teleportButton) teleportButton.interactable = true;
    }
}
