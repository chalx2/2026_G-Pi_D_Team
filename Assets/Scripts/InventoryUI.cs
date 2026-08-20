using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 화면 하단의 4칸 슬롯 UI. 매 프레임 Inventory 상태를 직접 확인해서 갱신하는 방식
/// (이벤트 구독 타이밍 문제를 피하기 위해 폴링 방식으로 단순화함).
///
/// 사용법은 이전과 동일:
/// 1. Slot_1~4 (Image, 테두리) 밑에 Icon_1~4 (Image, 아이템 그림) 자식으로 배치
/// 2. 이 스크립트를 Canvas나 빈 오브젝트에 부착
/// 3. slotIcons / slotBackgrounds 배열에 4개씩 순서대로 연결
/// 4. itemIcons 리스트에서 itemId별 아이콘/색상 지정
/// </summary>
public class InventoryUI : MonoBehaviour
{
    [System.Serializable]
    public class ItemIconInfo
    {
        public string itemId;
        public Sprite icon;
        public Color placeholderColor = Color.white;
    }

    [Header("슬롯 UI 연결 (4칸, Inventory.slotCount와 개수 맞추기)")]
    public Image[] slotIcons;
    public Image[] slotBackgrounds;

    [Header("아이템 ID -> 아이콘 매핑")]
    public List<ItemIconInfo> itemIcons = new List<ItemIconInfo>();

    [Header("선택 슬롯 강조 색상 (테두리는 항상 보이고 색만 바뀜)")]
    public Color normalColor = new Color(1f, 1f, 1f, 0.6f);
    public Color selectedColor = new Color(1f, 0.85f, 0.2f, 1f);

    // 매 프레임 비교해서 "바뀐 게 있을 때만" 갱신하려고 캐시해둠 (성능/디버깅 편의용)
    private string[] lastSlotState;
    private int lastSelectedIndex = -1;

    private void Update()
    {
        if (Inventory.Instance == null) return;

        RefreshIconsIfChanged();
        RefreshHighlightIfChanged();
    }

    private void RefreshIconsIfChanged()
    {
        if (lastSlotState == null || lastSlotState.Length != slotIcons.Length)
        {
            lastSlotState = new string[slotIcons.Length];
        }

        for (int i = 0; i < slotIcons.Length; i++)
        {
            string currentItem = Inventory.Instance.GetItemAt(i);

            if (currentItem == lastSlotState[i]) continue; // 안 바뀌었으면 스킵

            lastSlotState[i] = currentItem;

            if (slotIcons[i] == null) continue;

            if (string.IsNullOrEmpty(currentItem))
            {
                slotIcons[i].enabled = false;
                continue;
            }

            ItemIconInfo info = GetIconInfo(currentItem);
            slotIcons[i].sprite = info?.icon;
            slotIcons[i].color = info != null ? info.placeholderColor : Color.white;
            slotIcons[i].enabled = true;
        }
    }

    private void RefreshHighlightIfChanged()
    {
        int selected = Inventory.Instance.SelectedIndex;
        if (selected == lastSelectedIndex) return; // 선택 안 바뀌었으면 스킵

        lastSelectedIndex = selected;

        for (int i = 0; i < slotBackgrounds.Length; i++)
        {
            if (slotBackgrounds[i] == null) continue;

            // 테두리 자체(Image)는 항상 켜져 있어야 하므로 enabled는 절대 안 건드리고,
            // 색상만 선택 여부에 따라 바꿈
            slotBackgrounds[i].enabled = true;
            slotBackgrounds[i].color = (i == selected) ? selectedColor : normalColor;
        }
    }

    private ItemIconInfo GetIconInfo(string itemId)
    {
        foreach (var info in itemIcons)
        {
            if (info.itemId == itemId) return info;
        }
        return null;
    }
}