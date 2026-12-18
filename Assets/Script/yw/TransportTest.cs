using UnityEngine;
using UnityEngine.UI;

public class TransportTest : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button InventoryButton;
    [SerializeField] private Button InventoryEndButton;
    [SerializeField] private Button SigninButton;
    [SerializeField] private Button LogoutButton;

    public LoginSurveyTransportManager transportManager;

    private void Start()
    {
        if (InventoryButton != null)
            InventoryButton.onClick.AddListener(() => OnClickTransport("Inventory"));
        if (InventoryEndButton != null)
            InventoryEndButton.onClick.AddListener(() => OnClickTransport("Main"));
        if (SigninButton != null)
            SigninButton.onClick.AddListener(() => OnClickTransport("Main"));
        if (LogoutButton != null)
            LogoutButton.onClick.AddListener(() => OnClickTransport("Login"));
    }

    public void OnClickTransport(string destination)
    {
        if (transportManager != null)
        {
            transportManager.Transport(destination);
        }
        else
        {
            Debug.LogWarning("[TransportTest] transportManager reference is missing.");
        }
    }
}

