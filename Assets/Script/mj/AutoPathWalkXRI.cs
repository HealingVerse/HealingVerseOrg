using UnityEngine;

using Unity.XR.CoreUtils;

[RequireComponent(typeof(CharacterController))]
public class AutoPathWalkXRI : UnityEngine.XR.Interaction.Toolkit.Locomotion.LocomotionProvider
{
    [Header("Rig")]
    public XROrigin xrOrigin;                     // XR Origin(VR)
    public CharacterController characterController;

    [Header("Path")]
    public Transform pathRoot;                    // WalkPath
    public Transform[] waypoints;                 // 비워두면 pathRoot 자식 자동 수집
    public bool loop = false;
    public float dwellAtPoint = 0f;               // 각 포인트에서 잠시 머무는 시간(초)

    [Header("Motion")]
    public float moveSpeed = 1.2f;                // m/s
    public float turnSpeedDeg = 180f;             // 도/초(Yaw만 회전)
    public bool projectToGround = true;           // 지면에 붙이기
    public float groundRayHeight = 2.0f;          // 레이 시작 높이
    public float groundOffset = 0.0f;             // 지면에서 띄우기
    public LayerMask groundMask = ~0;

    [Header("During Auto Walk, disable these")]
    public Behaviour[] disableDuringWalk;         // MoveProvider/SnapTurn/Teleport 등

    [Header("Control")]
    public bool playOnStart = false;
    public float startDelay = 10f;   // ← 추가: 시작 지연(초)

    private Vector3[] pts;                        // 경로 점(수평화된 좌표)
    private int segIndex = 0;                     // 현재 구간: pts[i] -> pts[i+1]
    private bool walking = false;
    private float dwellTimer = 0f;

    [Header("Collision")]
    public bool ignoreCollisionsDuringWalk = true;

    private bool prevDetectCollisions = true;
    private float baseY; // 시작 Y 고정용

    // 가속 램프 & 첫 프레임 Y 클램프
    float _speedT = 0f;
    bool _justStarted = false;

    // Y 보정 클램프 (프레임당 최대 상승/하강 높이, m)
    public float maxYStepPerFrame = 0.2f; // 20cm 권장


    protected override void Awake()
    {
        base.Awake();
        if (!xrOrigin) xrOrigin = GetComponent<XROrigin>();
        if (!characterController) characterController = GetComponent<CharacterController>();
    }

    System.Collections.IEnumerator DelayedStart()
    {
        // 처음 한 번만 대기 후 출발
        yield return new WaitForSeconds(startDelay);
        StartWalk();
    }

    void Start()
    {
        BuildPath();
        if (playOnStart)
            StartCoroutine(DelayedStart());  // ← 지연 시작
    }
    void BuildPath()
    {
        // waypoints가 비었으면 pathRoot 자식으로 채움
        if ((waypoints == null || waypoints.Length == 0) && pathRoot)
        {
            int n = pathRoot.childCount;
            waypoints = new Transform[n];
            for (int i = 0; i < n; i++)
                waypoints[i] = pathRoot.GetChild(i);
        }

        if (waypoints == null || waypoints.Length < 2)
        {
            pts = null;
            return;
        }

        // 수평 이동 전용: 현재 리그의 바닥 높이를 기준으로 y 맞춤
        baseY = characterController.transform.position.y;
        pts = new Vector3[waypoints.Length];
        for (int i = 0; i < waypoints.Length; i++)
        {
            Vector3 p = waypoints[i].position;
            pts[i] = new Vector3(p.x, baseY, p.z);
        }
        segIndex = 0;
        dwellTimer = dwellAtPoint;

        
    }

    public void StartWalk()
    {
        if (pts == null || pts.Length < 2) BuildPath();
        if (pts == null || pts.Length < 2 || walking) return;

        walking = true;
        segIndex = 0;
        dwellTimer = dwellAtPoint;
        _speedT = 0f;
        _justStarted = true;

        SetProvidersEnabled(false);

        // 통과 모드
        if (ignoreCollisionsDuringWalk)
        {
            prevDetectCollisions = characterController.detectCollisions;
            characterController.detectCollisions = false;
        }
    }

    public void StopWalk()
    {
        if (!walking) return;
        walking = false;
        SetProvidersEnabled(true);

        // 복구
        if (ignoreCollisionsDuringWalk)
            characterController.detectCollisions = prevDetectCollisions;

        TryEndLocomotion();
    }

    void SetProvidersEnabled(bool on)
    {
        if (disableDuringWalk == null) return;
        foreach (var b in disableDuringWalk)
            if (b) b.enabled = on;
    }

    void Update()
    {
        if (!walking || pts == null) return;

        // 모든 구간 완료
        if (segIndex >= pts.Length - 1)
        {
            if (loop)
            {
                segIndex = 0;
                dwellTimer = dwellAtPoint;
            }
            else
            {
                StopWalk();
                return;
            }
        }

        // 현재 구간의 타겟
        Vector3 cur = characterController.transform.position;
        Vector3 a = pts[segIndex];
        Vector3 b = pts[segIndex + 1];

        // 포인트에서 잠시 머물기
        if ((cur - a).sqrMagnitude < 0.05f * 0.05f && dwellTimer > 0f)
        {
            dwellTimer -= Time.deltaTime;
            // 회전만 목표 방향으로 맞춤
            YawToward(b - a);
            return;
        }

        // 진행 방향(Yaw 회전)
        Vector3 dir = (b - a);
        YawToward(dir);

        // 목표까지의 수평 이동
        Vector3 toTarget = new Vector3(b.x - cur.x, 0f, b.z - cur.z);

        _speedT = Mathf.MoveTowards(_speedT, 1f, Time.deltaTime * 2f);
        float step = (moveSpeed * _speedT) * Time.deltaTime;

        Vector3 move;
        if (toTarget.magnitude <= step)
        {
            move = toTarget;
            segIndex++;
            dwellTimer = dwellAtPoint;
        }
        else
        {
            move = toTarget.normalized * step;
        }

        // Y 보정: 시작 프레임엔 0, 이후엔 클램프
        float rawDy = baseY - cur.y;
        float clamp = _justStarted ? 0f : maxYStepPerFrame;
        float dy = Mathf.Clamp(rawDy, -clamp, clamp);

        // Locomotion 경로로 이동
        if (TryPrepareLocomotion())
        {
            characterController.Move(new Vector3(move.x, dy, move.z));
            TryEndLocomotion();
        }

        // 첫 프레임 처리 끝
        _justStarted = false;

    }

    void YawToward(Vector3 worldDir)
    {
        Vector3 flat = Vector3.ProjectOnPlane(worldDir, Vector3.up);
        if (flat.sqrMagnitude < 1e-6f) return;

        Quaternion desired = Quaternion.LookRotation(flat, Vector3.up);
        characterController.transform.rotation =
            Quaternion.RotateTowards(characterController.transform.rotation, desired, turnSpeedDeg * Time.deltaTime);
    }
}
