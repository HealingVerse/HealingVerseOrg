using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class LoginSurveyTransportManager : MonoBehaviour
{
    public static LoginSurveyTransportManager Instance;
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
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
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

        switch (destination.ToLower())   // �ҹ��ڷ� ��ȯ�ؼ� �� (��ҹ��� ����)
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
                MeditationMapManager.Instance.ApplySkybox(0);
                InventoryUI.SetActive(true);
                LoginUI.SetActive(false);
                BGMManager.Instance.ChangeBGM(0);
                OptionManager.Instance.HideOption();
                break;
            case "login":
                target = InventoryLoginSpawn;
                MapManager.instance.ActiveMap("InventoryLogin");
                mapName = "InventoryLogin";
                NPCManager.Instance.HideNpc();
                MeditationMapManager.Instance.ApplySkybox(0);
                InventoryUI.SetActive(false);
                LoginUI.SetActive(true);
                BGMManager.Instance.ChangeBGM(0);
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
