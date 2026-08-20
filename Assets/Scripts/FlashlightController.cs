using UnityEngine;

/// <summary>
/// 플레이어 카메라에 붙이는 손전등 스크립트.
/// 손전등 아이템을 줍기 전까지는 켤 수 없고, 주운 뒤에만 F키로 켜고 끌 수 있음.
/// 줍는 순간 자동으로 켜지도록 Inventory의 아이템 획득 이벤트를 직접 구독함
/// (씬이 달라서 인스펙터로 직접 연결이 안 되는 경우를 위한 방식).
///
/// 사용법:
/// - 플레이어 카메라(또는 카메라 자식)에 Spot Light 컴포넌트를 추가하고 이 스크립트 부착
/// - flashlightItemId를 PickupItem의 itemId와 동일하게 맞추기 (기본값 "flashlight")
/// - PickupItem 쪽에는 On Picked Up 이벤트를 따로 연결하지 않아도 됨 (자동으로 켜짐)
/// </summary>
[RequireComponent(typeof(Light))]
public class FlashlightController : MonoBehaviour
{
    public string flashlightItemId = "flashlight";
    public KeyCode toggleKey = KeyCode.F;

    private Light spotLight;

    private void Awake()
    {
        spotLight = GetComponent<Light>();
        spotLight.enabled = false; // 처음엔 꺼진 상태로 시작
    }

    private void OnEnable()
    {
        TrySubscribe();
    }

    private void OnDisable()
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnInventoryChanged -= HandleInventoryChanged;
        }
    }

    private void Update()
    {
        // Inventory가 이 오브젝트보다 늦게 생성될 수도 있어서, 매 프레임 구독 시도
        // (이미 구독되어 있으면 아무 일도 안 일어나도록 TrySubscribe 내부에서 방지)
        if (Inventory.Instance != null)
        {
            TrySubscribe();
        }

        bool hasFlashlight = Inventory.Instance != null && Inventory.Instance.HasItem(flashlightItemId);

        if (hasFlashlight && Input.GetKeyDown(toggleKey))
        {
            spotLight.enabled = !spotLight.enabled;
        }
    }

    private bool subscribed = false;

    private void TrySubscribe()
    {
        if (subscribed || Inventory.Instance == null) return;
        Inventory.Instance.OnInventoryChanged += HandleInventoryChanged;
        subscribed = true;
    }

    private void HandleInventoryChanged()
    {
        // 손전등을 처음 획득한 순간 자동으로 켜줌
        if (Inventory.Instance.HasItem(flashlightItemId) && !spotLight.enabled)
        {
            spotLight.enabled = true;
        }
    }
}