using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class LoginSurveyTransportManager : MonoBehaviour
{
    [Header("XR")]
    public TeleportationProvider teleportProvider;

    [Header("Destination")]
    [SerializeField] private Transform MainSpawn;
    [SerializeField] private Transform InventoryLoginSpawn;

    [Header("Buttons")]
    [SerializeField] private Button InventoryButton;
    [SerializeField] private Button InventoryEndButton;

    [Header("UI")]
    [SerializeField] private GameObject InventoryUI;
    [SerializeField] private GameObject LoginUI;

    private void Start()
    {
        if (InventoryButton != null)
            InventoryButton.onClick.AddListener(() => Transport("Inventory"));
        if (InventoryEndButton != null)
            InventoryEndButton.onClick.AddListener(() => Transport("Main"));
    }

    public void Transport(string destination)
    {
        if (teleportProvider == null) return;

        Transform target = null;
        string mapName = "";

        switch (destination.ToLower())   // 소문자로 변환해서 비교 (대소문자 무시)
        {
            case "main":
                target = MainSpawn;
                MapManager.instance.ActiveMap("MainSpawn");
                mapName = "MainSpawn";
                NPCManager.Instance.ShowNpc();
                break;
            case "inventory":
                target = InventoryLoginSpawn;
                MapManager.instance.ActiveMap("InventoryLogin");
                mapName = "InventoryLogin";
                NPCManager.Instance.HideNpc();
                InventoryUI.SetActive(true);
                LoginUI.SetActive(false);
                break;
            case "login":
                target = InventoryLoginSpawn;
                MapManager.instance.ActiveMap("InventoryLogin");
                mapName = "InventoryLogin";
                NPCManager.Instance.HideNpc();
                InventoryUI.SetActive(false);
                LoginUI.SetActive(true);
                break;
            default:
                Debug.LogWarning($"[LoginSurveyTransportManager] Unknown destination: {destination}");
                break;
        }

        if (target != null)
        {
            TeleportRequest request = new TeleportRequest()
            {
                destinationPosition = target.position,
                destinationRotation = target.rotation
            };
            teleportProvider.QueueTeleportRequest(request);
        }

        MapManager.instance.DestroyMap(mapName);
    
    }
}
