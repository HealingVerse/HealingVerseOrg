using UnityEngine;

public class ContentManager : MonoBehaviour
{
    public enum Option { Main, Login, Sound, Inventory }

    [SerializeField] private GameObject optionMain;
    [SerializeField] private GameObject optionSound;

    void Awake() => Show(Option.Main);

    public void Show(Option opt)
    {
        optionMain?.SetActive(opt == Option.Main);
        optionSound?.SetActive(opt == Option.Sound);
    }

    // 버튼 인스펙터에서 int로 넘기고 싶을 때 사용
    public void ShowByIndex(int i) => Show((Option)i);
}
