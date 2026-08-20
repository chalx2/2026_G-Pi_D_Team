using UnityEngine;

/// <summary>
/// 차단기 박스 안에 있는 개별 스위치 하나.
/// E키로 올리고/내리고 토글 가능하며, 정답 상태(올림/내림)와 비교해 정답 여부를 판단함.
///
/// 사용법:
/// - 스위치 오브젝트(레버 모양 등)에 부착
/// - correctStateUp에 "이 스위치는 결국 올라가 있어야 하는지(true) 내려가 있어야 하는지(false)" 지정
/// - parentBox에 이 스위치가 속한 BreakerBox 연결
/// - switchAnimator에 레버 애니메이션 연결 (Up/Down 트리거 또는 bool 파라미터 사용 가능)
/// </summary>
public class BreakerSwitch : MonoBehaviour, IInteractable
{
    [Header("정답 설정")]
    public bool correctStateUp = true;

    [Header("연동")]
    public BreakerBox parentBox;
    public Animator switchAnimator;

    private bool isUp = false; // 시작은 전부 내려간 상태로 가정
    private bool interactable = false; // 박스가 열리기 전엔 상호작용 불가

    public bool CanInteract() => interactable;

    public string GetPrompt() => isUp ? "E : 스위치 내리기" : "E : 스위치 올리기";

    public void Interact(GameObject player)
    {
        if (!interactable) return;

        isUp = !isUp;

        if (switchAnimator != null)
        {
            switchAnimator.SetBool("IsUp", isUp);
        }

        parentBox?.CheckSwitches();
    }

    public bool IsCorrect() => isUp == correctStateUp;

    /// <summary>BreakerBox가 열릴 때 호출해서 상호작용을 켜줌</summary>
    public void SetInteractable(bool value)
    {
        interactable = value;
    }
}
