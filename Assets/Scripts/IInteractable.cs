/// <summary>
/// 플레이어가 상호작용(E키 등)할 수 있는 모든 오브젝트가 구현하는 인터페이스.
/// 문, 스위치, 아이템 등에 공통으로 사용.
/// </summary>
public interface IInteractable
{
    /// <summary>플레이어가 상호작용 키를 눌렀을 때 호출됨</summary>
    void Interact(UnityEngine.GameObject player);

    /// <summary>화면에 표시할 안내 문구 (예: "E : 문 열기")</summary>
    string GetPrompt();

    /// <summary>현재 상호작용이 가능한 상태인지 (잠김 등으로 막을 때 false)</summary>
    bool CanInteract();
}
