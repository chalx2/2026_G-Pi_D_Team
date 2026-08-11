using UnityEngine;

/// <summary>
/// 플레이어 카메라(1인칭)에 붙이는 스크립트.
/// 화면 정중앙 방향으로 Raycast를 쏴서 IInteractable을 가진 오브젝트를 감지하고,
/// 상호작용 키(기본 E)를 누르면 Interact()를 호출함.
///
/// 사용법: 1인칭 카메라 오브젝트(Main Camera)에 이 스크립트를 붙이세요.
/// </summary>
public class PlayerInteractor : MonoBehaviour
{
    [Header("감지 설정")]
    public float interactDistance = 3f;
    public LayerMask interactableLayer = ~0; // 기본값: 모든 레이어 감지
    public KeyCode interactKey = KeyCode.E;

    [Header("UI 연동 (선택)")]
    public GameObject promptUI;                    // "E : 문 열기" 같은 안내 UI 오브젝트
    public UnityEngine.UI.Text promptText;         // 기본 UI Text 사용. TextMeshPro를 쓰신다면
                                                     // 타입만 TMPro.TMP_Text로 바꿔주세요.

    private IInteractable currentTarget;

    private void Update()
    {
        DetectInteractable();

        if (currentTarget != null && currentTarget.CanInteract() && Input.GetKeyDown(interactKey))
        {
            currentTarget.Interact(gameObject);
        }
    }

    private void DetectInteractable()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance, interactableLayer))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null && interactable.CanInteract())
            {
                currentTarget = interactable;
                ShowPrompt(interactable.GetPrompt());
                return;
            }
        }

        currentTarget = null;
        HidePrompt();
    }

    private void ShowPrompt(string text)
    {
        if (promptUI != null) promptUI.SetActive(true);
        if (promptText != null) promptText.text = text;
    }

    private void HidePrompt()
    {
        if (promptUI != null) promptUI.SetActive(false);
    }
}
