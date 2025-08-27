using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;

public class ControllAIAnimation : MonoBehaviour
{
    public static ControllAIAnimation Instance;
    private Animator anim;
    void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        anim = GetComponent<Animator>();

    }

    public void IdleAnim()
    {
        anim.SetBool("Loading", false);
        anim.SetBool("Talking1", false);
        anim.SetBool("Talking2", false);
    }
    public void LoadingAnim()
    {
        anim.SetBool("Loading", true);
        anim.SetBool("Talking1", false);
        anim.SetBool("Talking2", false);
    }
    public void Talking1Anim()
    {
        anim.SetBool("Loading", false);
        anim.SetBool("Talking1", true);
        anim.SetBool("Talking2", false);
    }
    public void Talking2Anim()
    {
        anim.SetBool("Loading", false);
        anim.SetBool("Talking1", false);
        anim.SetBool("Talking2", true);
    }
}