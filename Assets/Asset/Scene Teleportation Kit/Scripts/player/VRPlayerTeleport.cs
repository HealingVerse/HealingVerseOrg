using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class VRPlayerTeleport : MonoBehaviour
{
    private CharacterController cc;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    public void TeleportTo(Transform destination)
    {
        Debug.Log("[VRPlayerTeleport] Teleporting to " + destination.position);
        if (cc != null)
            cc.enabled = false;

        transform.position = destination.position;
        transform.rotation = destination.rotation;

        if (cc != null)
            cc.enabled = true;
    }
}