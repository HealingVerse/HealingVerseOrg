using UnityEngine;

public class TestMusicChange : MonoBehaviour
{
    public int num = 0;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            if (BGMManager.Instance != null)
            {
                ++num;
                if (num >= BGMManager.Instance.bgmClips.Length) { num = 0; }
                BGMManager.Instance.ChangeBGM(num);
            }
        }
    }
}