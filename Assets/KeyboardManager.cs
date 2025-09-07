using UnityEngine;

public class KeyboardManager : MonoBehaviour
{

    [Header("Keyboard Settings")]
    [SerializeField] public GameObject VRKeyboard;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VRKeyboard.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
