using UnityEngine;

public class SimpleMove : MonoBehaviour
{
    [Header("이동 속도 설정")]
    [SerializeField] private float moveSpeed = 8f;

    void Update()
    {
        // 입력 받기 (WASD + 방향키 둘 다 대응)
        float h = Input.GetAxis("Horizontal"); // A/D 또는 좌/우 화살표
        float v = Input.GetAxis("Vertical");   // W/S 또는 상/하 화살표

        // 이동 벡터 (로컬 forward/right 기준)
        Vector3 move = new Vector3(h, 0f, v);

        // 정규화해서 대각선 속도 일정하게
        if (move.magnitude > 1f)
            move.Normalize();

        // 월드 좌표 변환 (플레이어가 바라보는 방향 기준으로 이동)
        Vector3 worldMove = transform.TransformDirection(move);

        // 프레임 독립적으로 이동
        transform.position += worldMove * moveSpeed * Time.deltaTime;
    }
}
