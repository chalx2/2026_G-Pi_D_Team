using UnityEngine;

/// <summary>
/// 간단한 1인칭 이동(WASD) + 마우스 시점 회전 스크립트.
///
/// 사용법:
/// - 플레이어 루트 오브젝트(몸통)에 CharacterController 컴포넌트를 추가
/// - 그 오브젝트에 이 스크립트를 붙임
/// - cameraTransform에는 자식으로 있는 카메라(눈높이 위치) 오브젝트를 연결
///   (좌우 회전은 몸통 전체가, 상하 회전은 카메라만 하도록 분리되어 있음)
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 4f;
    public float gravity = -9.81f;

    [Header("시점 회전 설정")]
    public Transform cameraTransform;   // 눈높이 카메라
    public float mouseSensitivity = 2f;
    public float lookUpLimit = 80f;     // 위로 볼 수 있는 최대 각도
    public float lookDownLimit = 80f;   // 아래로 볼 수 있는 최대 각도

    private CharacterController controller;
    private float verticalVelocity;
    private float cameraPitch; // 카메라 상하 각도 누적값

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleMouseLook();
        HandleMovement();
    }

    private void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // 좌우 회전은 몸통(이 오브젝트) 전체를 회전
        transform.Rotate(Vector3.up * mouseX);

        // 상하 회전은 카메라만, 각도 제한을 걸어서 뒤로 안 넘어가게 함
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -lookUpLimit, lookDownLimit);

        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }
    }

    private void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal"); // A/D
        float v = Input.GetAxis("Vertical");   // W/S

        Vector3 move = transform.right * h + transform.forward * v;
        move = Vector3.ClampMagnitude(move, 1f) * moveSpeed;

        // 중력 처리 (바닥에 붙어있으면 살짝 눌러줘서 계단 등에서 안 뜨게 함)
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }
}
