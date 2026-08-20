using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 바닥에 놓인 아이템(손전등, 드라이버 등)을 E키로 줍는 스크립트.
/// 주우면 Inventory에 기록되고, 이 오브젝트는 사라짐.
///
/// 사용법:
/// - 아이템 오브젝트(Collider 포함)에 이 스크립트 부착
/// - itemId를 이 아이템만의 고유한 이름으로 지정 (예: "flashlight", "screwdriver")
/// - onPickedUp 이벤트에 특수 동작(예: 손전등이면 FlashlightController 활성화)을 연결할 수 있음
/// </summary>
public class PickupItem : MonoBehaviour, IInteractable
{
    [Header("아이템 설정")]
    public string itemId = "item_id";
    public string promptText = "E : 줍기";

    [Header("주웠을 때 실행할 이벤트 (선택)")]
    public UnityEvent onPickedUp;

    public bool CanInteract() => true;

    public string GetPrompt() => promptText;

    public void Interact(GameObject player)
    {
        bool added = Inventory.Instance != null && Inventory.Instance.AddItem(itemId);

        if (!added)
        {
            // 인벤토리가 꽉 찼으면 줍지 못하고 그대로 바닥에 남음
            return;
        }

        onPickedUp?.Invoke();

        // 주운 아이템 오브젝트는 씬에서 제거 (필요하면 SetActive(false)로 바꿔도 됨)
        gameObject.SetActive(false);
    }
}
