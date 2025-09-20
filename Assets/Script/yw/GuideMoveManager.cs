using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GuideMoveManager : MonoBehaviour
{
    public static GuideMoveManager Instance;

    [Header("Targets")]
    [SerializeField] private Transform guideRoot;

    [Header("Spawns (index = Base/Night/Forest/Space)")]
    [SerializeField] private Transform[] guideSpawns;
    [SerializeField] private Transform[] playerSpawns;

    [Header("Move/Rotate Options")]
    [SerializeField] private float moveDuration = 0.25f;
    [SerializeField] private float heightOffset = 2.0f;
    [SerializeField] private bool yawOnly = true;

    [Header("Child Rotation Fix")]
    [SerializeField] private Transform effectRoot;
    [SerializeField] private Transform guideUIRoot;

    private Quaternion _effectInitLocal, _uiInitLocal;

    private readonly Dictionary<MeditationWorld, int> lookup = new();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        lookup[MeditationWorld.Base] = 0;
        lookup[MeditationWorld.Night] = 1;
        lookup[MeditationWorld.Forest] = 2;
        lookup[MeditationWorld.Space] = 3;

        if (effectRoot) _effectInitLocal = effectRoot.localRotation;
        if (guideUIRoot) _uiInitLocal = guideUIRoot.localRotation;
    }

    public void MoveGuideTo(MeditationWorld world, Transform playerSpawnFallback = null)
    {
        if (!guideRoot) return;
        if (!lookup.TryGetValue(world, out int idx)) return;

        Transform gSpawn = (guideSpawns != null && idx < guideSpawns.Length) ? guideSpawns[idx] : null;
        if (!gSpawn) return;

        Transform pSpawn = (playerSpawns != null && idx < playerSpawns.Length) ? playerSpawns[idx] : null;
        if (!pSpawn) pSpawn = playerSpawnFallback;

        Vector3 dstPos = gSpawn.position + Vector3.up * heightOffset;
        Quaternion dstRot = ComputeLookRotation(dstPos, pSpawn ? pSpawn.position : (gSpawn.position + gSpawn.forward));

        // Base 보정 회전 제거됨

        StartCoroutine(SetImmediate(dstPos, dstRot, world));
    }

    Quaternion ComputeLookRotation(Vector3 selfPos, Vector3 targetPos)
    {
        Vector3 dir = (targetPos - selfPos);
        if (yawOnly) dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) dir = transform.forward;
        return Quaternion.LookRotation(dir.normalized, Vector3.up);
    }

    IEnumerator SetImmediate(Vector3 dstPos, Quaternion dstRot, MeditationWorld world)
    {
        guideRoot.SetPositionAndRotation(dstPos, dstRot);
        ApplyFirstMoveChildFix(world);
        yield return null;
    }

    // Base에서는 자식 로컬 회전을 초기값으로 "원복"만 하고,
    // 그 외(Map: Night/Forest/Space)에서는 아무 것도 하지 않음.
    void ApplyFirstMoveChildFix(MeditationWorld world)
    {
        if (world == MeditationWorld.Base)
        {
            if (effectRoot) effectRoot.localRotation = _effectInitLocal;
            if (guideUIRoot) guideUIRoot.localRotation = _uiInitLocal;
        }
        // else: no-op (추가 회전 적용하지 않음)
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (guideSpawns != null && guideSpawns.Length != 4)
            Debug.LogWarning($"[GuideMoveManager] guideSpawns length={guideSpawns.Length} (expected 4)");
        if (playerSpawns != null && playerSpawns.Length != 4)
            Debug.LogWarning($"[GuideMoveManager] playerSpawns length={playerSpawns.Length} (expected 4)");
    }
#endif
}
