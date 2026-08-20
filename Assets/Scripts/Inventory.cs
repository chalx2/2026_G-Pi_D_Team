using UnityEngine;

/// <summary>
/// 4칸 고정 슬롯 기반 인벤토리 시스템.
/// - 숫자키 1~4 또는 마우스 스크롤로 선택 슬롯 변경
/// - G키로 현재 선택된 슬롯의 아이템 버리기
/// - 슬롯이 꽉 차면 더 이상 못 주움
///
/// 사용법:
/// - 씬에 빈 오브젝트 하나 만들어서 이 스크립트 붙이기
/// - PersistentObject도 같이 붙여서 씬 전환 시 유지되게 하기 (uniqueKey: "Inventory")
/// </summary>
public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    [Header("설정")]
    public int slotCount = 4;
    public KeyCode dropKey = KeyCode.G;

    /// <summary>슬롯 내용이 바뀔 때마다 호출됨 (UI 갱신용)</summary>
    public event System.Action OnInventoryChanged;

    /// <summary>선택된 슬롯이 바뀔 때마다 호출됨 (UI 갱신용)</summary>
    public event System.Action<int> OnSelectionChanged;

    private string[] slots;
    private int selectedIndex = 0;

    public int SelectedIndex => selectedIndex;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        slots = new string[slotCount];
    }

    private void Update()
    {
        HandleSlotSelectionInput();

        if (Input.GetKeyDown(dropKey))
        {
            DropSelectedItem();
        }
    }

    private void HandleSlotSelectionInput()
    {
        // 숫자키 1~4
        for (int i = 0; i < slotCount && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectSlot(i);
            }
        }

        // 마우스 스크롤
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            SelectSlot((selectedIndex - 1 + slotCount) % slotCount);
        }
        else if (scroll < 0f)
        {
            SelectSlot((selectedIndex + 1) % slotCount);
        }
    }

    public void SelectSlot(int index)
    {
        if (index < 0 || index >= slotCount) return;
        selectedIndex = index;
        OnSelectionChanged?.Invoke(selectedIndex);
    }

    /// <summary>
    /// 아이템 추가. 현재 선택된 슬롯이 비어있으면 그 슬롯에 우선 넣고,
    /// 이미 차있으면 다른 빈 슬롯을 찾아서 넣음. 다 차있으면 실패(false).
    /// </summary>
    public bool AddItem(string itemId)
    {
        // 1순위: 지금 선택 중인 슬롯이 비어있으면 거기에 넣기
        if (string.IsNullOrEmpty(slots[selectedIndex]))
        {
            slots[selectedIndex] = itemId;
            OnInventoryChanged?.Invoke();
            Debug.Log($"[Inventory] 아이템 획득: {itemId} (선택 슬롯 {selectedIndex + 1})");
            return true;
        }

        // 2순위: 선택 슬롯이 차있으면 다른 빈 슬롯 찾기
        for (int i = 0; i < slotCount; i++)
        {
            if (string.IsNullOrEmpty(slots[i]))
            {
                slots[i] = itemId;
                OnInventoryChanged?.Invoke();
                Debug.Log($"[Inventory] 아이템 획득: {itemId} (슬롯 {i + 1})");
                return true;
            }
        }

        Debug.Log("[Inventory] 인벤토리가 가득 찼습니다.");
        return false;
    }

    /// <summary>어느 슬롯이든 상관없이 해당 아이템을 보유 중인지 확인</summary>
    public bool HasItem(string itemId)
    {
        for (int i = 0; i < slotCount; i++)
        {
            if (slots[i] == itemId) return true;
        }
        return false;
    }

    public string GetItemAt(int index)
    {
        if (index < 0 || index >= slotCount) return null;
        return slots[index];
    }

    public string GetSelectedItem() => GetItemAt(selectedIndex);

    /// <summary>현재 선택된 슬롯의 아이템을 버림 (인벤토리에서 제거)</summary>
    public void DropSelectedItem()
    {
        if (string.IsNullOrEmpty(slots[selectedIndex])) return;

        Debug.Log($"[Inventory] 버림: {slots[selectedIndex]} (슬롯 {selectedIndex + 1})");
        slots[selectedIndex] = null;
        OnInventoryChanged?.Invoke();

        // 필요하다면 여기서 플레이어 앞쪽 바닥에 아이템을 다시 생성(Instantiate)하는 로직 추가 가능
    }

    /// <summary>특정 아이템을 슬롯 위치 상관없이 제거 (예: 퍼즐에서 아이템을 소모할 때)</summary>
    public void RemoveItem(string itemId)
    {
        for (int i = 0; i < slotCount; i++)
        {
            if (slots[i] == itemId)
            {
                slots[i] = null;
                OnInventoryChanged?.Invoke();
                return;
            }
        }
    }
}