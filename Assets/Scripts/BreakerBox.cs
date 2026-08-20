using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 벽에 붙은 회색 차단기 박스.
/// 드라이버(screwdriver)를 가지고 있어야 열 수 있고,
/// 열리면 내부의 BreakerSwitch들이 상호작용 가능해짐.
/// 모든 스위치가 정답 상태로 맞춰지면 onPowerRestored 이벤트가 실행됨(전체 조명 ON 등).
///
/// 사용법:
/// - 차단기 박스 오브젝트에 이 스크립트 부착
/// - requiredItemId를 PickupItem의 드라이버 itemId와 동일하게 맞추기 (기본값 "screwdriver")
/// - boxAnimator에 문 열리는 애니메이션이 있으면 연결 (없으면 비워둬도 됨)
/// - switches 배열에 이 박스에 속한 BreakerSwitch들을 전부 연결
/// - onPowerRestored에 조명 켜는 함수(LightGroupController.TurnOn 등) 연결
/// </summary>
public class BreakerBox : MonoBehaviour, IInteractable
{
    [Header("설정")]
    public string requiredItemId = "screwdriver";
    public string lockedPrompt = "드라이버가 필요할 것 같다";
    public string openPrompt = "E : 차단기 열기";

    [Header("연동 오브젝트")]
    public Animator boxAnimator;     // 문 열리는 애니메이션 (선택)
    public BreakerSwitch[] switches; // 이 박스에 속한 스위치들

    [Header("전원 복구 시 실행할 이벤트")]
    public UnityEvent onPowerRestored;

    private bool isOpen = false;
    private bool powerRestored = false;

    public bool CanInteract()
    {
        // 이미 열려있으면 박스 자체에는 더 상호작용할 게 없음 (스위치들이 대신 상호작용을 받음)
        if (isOpen) return false;
        return Inventory.Instance != null && Inventory.Instance.HasItem(requiredItemId);
    }

    public string GetPrompt()
    {
        if (isOpen) return "";
        bool hasItem = Inventory.Instance != null && Inventory.Instance.HasItem(requiredItemId);
        return hasItem ? openPrompt : lockedPrompt;
    }

    public void Interact(GameObject player)
    {
        if (isOpen || !CanInteract()) return;

        isOpen = true;
        if (boxAnimator != null)
        {
            boxAnimator.SetTrigger("Open");
        }

        // 스위치들을 활성화 (박스가 닫혀있는 동안엔 스위치도 못 만지게 처리하고 싶다면
        // BreakerSwitch 쪽에서 이 박스의 isOpen을 참조하도록 확장 가능)
        foreach (var sw in switches)
        {
            if (sw != null) sw.SetInteractable(true);
        }
    }

    /// <summary>스위치가 토글될 때마다 호출되어, 전체 정답 여부를 체크함</summary>
    public void CheckSwitches()
    {
        if (powerRestored) return;

        foreach (var sw in switches)
        {
            if (sw == null || !sw.IsCorrect()) return;
        }

        // 모든 스위치가 정답 상태 -> 전원 복구
        powerRestored = true;
        onPowerRestored?.Invoke();
        Debug.Log("[BreakerBox] 모든 스위치 정답! 전원 복구됨.");
    }
}
