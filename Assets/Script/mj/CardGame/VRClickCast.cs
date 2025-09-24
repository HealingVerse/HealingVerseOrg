using UnityEngine;
using UnityEngine.InputSystem;

public class VRClickCast : MonoBehaviour
{
    [SerializeField] Transform rayOrigin;           // ����θ� �ڵ����� this.transform ���
    [SerializeField] float maxDistance = 5f;
    [SerializeField] LayerMask hitMask;            // Card ���̾� ����
    public InputActionProperty triggerAction;       // RightHand/Trigger

    void Awake()
    {
        if (!rayOrigin) rayOrigin = transform;     // ������/�� ��� ����
        if (hitMask.value == 0) hitMask = Physics.DefaultRaycastLayers;
    }

    void OnEnable() => triggerAction.action.Enable();
    void OnDisable() => triggerAction.action.Disable();

    void Update()
    {
        if (!triggerAction.action.WasPressedThisFrame()) return;

        if (Physics.Raycast(rayOrigin.position, rayOrigin.forward, out var hit, maxDistance, hitMask, QueryTriggerInteraction.Ignore))
        {
            var card = hit.collider.GetComponentInParent<CardController>();
            if (card != null) card.PlayerFlipUp();
        }
#if UNITY_EDITOR
        Debug.DrawRay(rayOrigin.position, rayOrigin.forward * maxDistance, Color.green, 0.1f);
#endif
    }
}
