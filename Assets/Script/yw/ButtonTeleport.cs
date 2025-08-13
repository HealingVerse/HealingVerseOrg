using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class ButtonTeleport : MonoBehaviour
{
    public TeleportationProvider teleportProvider;
    public Transform spawnPoint;
    public Button teleportButton;
    public TriggerVR triggerVR;
    
    void Start()
    {
        teleportButton.onClick.AddListener(OnClickteleportButton);
    }

    public void OnClickteleportButton()
    {
        TeleportRequest request = new TeleportRequest
        {
            destinationPosition = spawnPoint.position,
            destinationRotation = spawnPoint.rotation
        };
        teleportProvider.QueueTeleportRequest(request);
        triggerVR.GoLobby();
        gameObject.SetActive(false);
    }
}
