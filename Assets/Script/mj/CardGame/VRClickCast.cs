using UnityEngine;
using UnityEngine.InputSystem;

public class VRClickCast : MonoBehaviour
{
    [SerializeField] Transform rayOrigin;           // 비워두면 자동으로 this.transform 사용
    [SerializeField] float maxDistance = 5f;
    [SerializeField] LayerMask hitMask;            // Card 레이어 지정
    public InputActionProperty triggerAction;       // RightHand/Trigger

    void Awake()
    {
        if (!rayOrigin) rayOrigin = transform;     // 프리팹/씬 모두 안전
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
