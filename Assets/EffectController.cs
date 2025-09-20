using UnityEngine;

public class EffectController : MonoBehaviour
{

    [Header("Effect Settings")]
    [SerializeField] private GameObject MainEffect;
    [SerializeField] private GameObject BreathEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MainEffect.SetActive(true);
        BreathEffect.SetActive(false);
    }

    public void ActivateMainEffect()
    {
        MainEffect.SetActive(true);
        BreathEffect.SetActive(false);
    }

    public void ActivateBreathEffect()
    {
        MainEffect.SetActive(false);
        BreathEffect.SetActive(true);
    }
}
