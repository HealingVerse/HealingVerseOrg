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

    // ��ư �ν����Ϳ��� int�� �ѱ�� ���� �� ���
    public void ShowByIndex(int i) => Show((Option)i);
}
