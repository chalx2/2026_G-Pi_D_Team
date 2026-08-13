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
    public float sprintSpeed = 7f;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public float gravity = -9.81f;

    [Header("시점 회전 설정")]
    public Transform cameraTransform;   // 눈높이 카메라
    public float mouseSensitivity = 2f;
    public float lookUpLimit = 80f;     // 위로 볼 수 있는 최대 각도
    public float lookDownLimit = 80f;   // 아래로 볼 수 있는 최대 각도

    [Header("애니메이션 연동 (선택)")]
    public Animator animator;                 // 캐릭터 모델의 Animator
    public string speedParamName = "Speed";    // Animator에 만든 Float 파라미터 이름
    public float animationSmoothTime = 0.1f;   // 속도 값이 급격히 안 바뀌고 부드럽게 전환되게

    [Header("디버그용 3인칭 전환 (선택)")]
    [Tooltip("이 키를 누르면 카메라가 캐릭터 뒤로 빠져서 애니메이션이 잘 보이는 3인칭 시점이 됩니다. 확인용이라 나중에 지워도 됩니다.")]
    public KeyCode thirdPersonToggleKey = KeyCode.Tab;
    public Vector3 thirdPersonOffset = new Vector3(0f, 1.6f, -3.5f);

    private bool isThirdPerson;
    private Vector3 firstPersonLocalPos;

    private float currentAnimSpeed;
    private float animSpeedVelocity;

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

        if (cameraTransform != null)
        {
            firstPersonLocalPos = cameraTransform.localPosition;
        }
    }

    private void Update()
    {
        HandleMouseLook();
        HandleMovement();
        HandleThirdPersonToggle();
    }

    private void HandleThirdPersonToggle()
    {
        if (cameraTransform == null) return;

        if (Input.GetKeyDown(thirdPersonToggleKey))
        {
            isThirdPerson = !isThirdPerson;
            cameraTransform.localPosition = isThirdPerson ? thirdPersonOffset : firstPersonLocalPos;
        }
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

        // 뒤로 걸을 때나 옆으로만 이동할 때는 뛰기를 막고 싶으면 v > 0.1f 조건을 추가해도 됨
        bool isSprinting = Input.GetKey(sprintKey) && v > 0.1f;
        float currentMoveSpeed = isSprinting ? sprintSpeed : moveSpeed;

        Vector3 move = transform.right * h + transform.forward * v;
        move = Vector3.ClampMagnitude(move, 1f) * currentMoveSpeed;

        // 중력 처리 (바닥에 붙어있으면 살짝 눌러줘서 계단 등에서 안 뜨게 함)
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);

        UpdateAnimator(new Vector2(h, v).magnitude * currentMoveSpeed);
    }

    private void UpdateAnimator(float targetSpeed)
    {
        if (animator == null) return;

        // 값이 뚝뚝 끊기지 않고 부드럽게 Blend Tree를 오가도록 스무딩 처리
        currentAnimSpeed = Mathf.SmoothDamp(currentAnimSpeed, targetSpeed, ref animSpeedVelocity, animationSmoothTime);
        animator.SetFloat(speedParamName, currentAnimSpeed);
    }
}