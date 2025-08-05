using UnityEngine;

public class PlayerMoveTest : MonoBehaviour
{
    public float moveSpeed = 2.0f;
    public float rotationSpeed = 100f;
    public float mouseSensitivity = 3.0f;
    public Transform cameraTransform;

    private float cameraPitch = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        HandleCameraRotation();
        HandleMovement();
    }

    void HandleCameraRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // 상하 회전만 카메라에 적용
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -80f, 80f);
        cameraTransform.localEulerAngles = new Vector3(cameraPitch, cameraTransform.localEulerAngles.y + mouseX, 0f);
    }

    void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal"); // A/D
        float v = Input.GetAxis("Vertical");   // W/S

        // 전진/후진만 이동
        Vector3 moveDir = transform.forward * v;
        moveDir.Normalize();
        transform.position += moveDir * moveSpeed * Time.deltaTime;

        // 좌우 회전
        transform.Rotate(Vector3.up * h * rotationSpeed * Time.deltaTime);
    }
}