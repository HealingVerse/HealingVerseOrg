using UnityEngine;

public class LoginNoticeManager : MonoBehaviour
{
    public void show()
    {
        gameObject.SetActive(true);
    }
    
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
