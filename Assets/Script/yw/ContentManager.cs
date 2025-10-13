using UnityEngine;

public class ContentManager : MonoBehaviour
{
    public enum Option { Main, Sound, Controller }

    [SerializeField] private GameObject optionMain;
    [SerializeField] private GameObject optionSound;
    [SerializeField] private GameObject optionController;

    void Awake() => Show(Option.Main);

    public void Show(Option opt)
    {
        optionMain?.SetActive(opt == Option.Main);
        optionSound?.SetActive(opt == Option.Sound);
        optionController?.SetActive(opt == Option.Controller);
    }

    // ��ư �ν����Ϳ��� int�� �ѱ�� ���� �� ���
    public void ShowByIndex(int i) => Show((Option)i);
}
