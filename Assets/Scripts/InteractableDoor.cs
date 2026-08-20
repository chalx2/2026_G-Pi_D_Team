using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 플레이어가 E키 등으로 직접 열어야 하는 문.
/// 정문(저택 입구)처럼 "플레이어 행동으로 게임을 시작시키는" 문에 사용.
///
/// 사용법:
/// - 문 오브젝트(Collider 포함, IsTrigger 아님 - 실제 부딪히는 문)에 이 스크립트 부착
/// - doorAnimator에 문의 Animator 연결, Animator Controller에 "Open" Trigger 파라미터 필요
/// - onOpened 이벤트에 GameManager.StartGame() 같은 함수를 인스펙터에서 연결
/// </summary>
public class InteractableDoor : MonoBehaviour, IInteractable
{
    [Header("문 설정")]
    public Animator doorAnimator;
    public string promptText = "E : 문 열기";
    public bool startsLocked = false;

    [Header("문이 열렸을 때 실행할 이벤트")]
    public UnityEvent onOpened;

    [Header("씬 전환 (정문처럼 다른 씬으로 넘어갈 때만 체크)")]
    public bool loadsNewScene = false;
    public string targetSceneName;                      // 예: "Interior"
    public string targetSpawnPointName = "PlayerSpawnPoint"; // 새 씬에 미리 만들어둔 스폰 지점 이름
    public float sceneTransitionDelay = 1.0f;            // 문 여는 애니메이션 보여줄 시간

    private bool isOpened = false;
    private bool isLocked;

    private void Awake()
    {
        isLocked = startsLocked;
    }

    public bool CanInteract()
    {
        return !isOpened && !isLocked;
    }

    public string GetPrompt()
    {
        return isLocked ? "잠겨 있음" : promptText;
    }

    public void Interact(GameObject player)
    {
        if (!CanInteract()) return;

        isOpened = true;

        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger("Open");
        }

        onOpened?.Invoke();

        if (loadsNewScene)
        {
            StartCoroutine(TransitionAfterDelay());
        }
    }

    private System.Collections.IEnumerator TransitionAfterDelay()
    {
        // 문 여는 애니메이션을 잠깐 보여준 뒤 씬 전환(페이드)을 시작함
        yield return new WaitForSeconds(sceneTransitionDelay);

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(targetSceneName, targetSpawnPointName);
        }
        else
        {
            Debug.LogWarning("[InteractableDoor] SceneTransitionManager가 씬에 없습니다.");
        }
    }

    /// <summary>다른 스크립트(퍼즐 등)에서 잠금을 해제할 때 호출</summary>
    public void Unlock()
    {
        isLocked = false;
    }

    public void Lock()
    {
        isLocked = true;
    }
}
