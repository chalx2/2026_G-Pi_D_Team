using System.Collections;
using UnityEngine;

/// <summary>
/// 씬이 시작되자마자 자동으로 재생되는 인트로 컷씬.
/// 철창이 열리고 -> 화면이 암전되고 -> 플레이어가 정원 스폰 지점으로 옮겨지고
/// -> 화면이 다시 밝아지며 정원에서 자유 이동이 시작됨.
///
/// 사용법:
/// - 빈 오브젝트(예: "IntroSequence")를 만들고 이 스크립트를 부착
/// - outerGateAnimator에 철창 Animator 연결 (Open Trigger 파라미터 필요)
/// - gardenSpawnPoint에 정원 시작 위치 연결
/// - playerObject에 플레이어 루트 오브젝트 연결
/// - playerMovementScript에 실제 사용 중인 FirstPersonController 컴포넌트를 연결
///   (인스펙터에서 드래그하면 자동으로 MonoBehaviour로 잡힘)
/// </summary>
public class IntroSequence : MonoBehaviour
{
    [Header("연출 대상")]
    public Animator outerGateAnimator;
    public Transform gardenSpawnPoint;
    public GameObject playerObject;
    public MonoBehaviour playerMovementScript; // FirstPersonController 등, 조작을 잠글 스크립트
    public MonoBehaviour mouseLookScript;      // 시점 회전 스크립트 (없으면 비워둬도 됨)

    [Header("타이밍 설정")]
    public float delayBeforeFade = 1.2f;   // 철창 열리는 애니메이션을 보여줄 시간
    public float fadeOutDuration = 1.0f;
    public float delayInDark = 0.5f;
    public float fadeInDuration = 1.0f;

    private CharacterController characterController;

    private void Start()
    {
        // 씬 로드 직후 자동 실행
        characterController = playerObject != null ? playerObject.GetComponent<CharacterController>() : null;
        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        // 인트로 동안 조작 잠금
        SetPlayerControlEnabled(false);

        // 철창 열림 애니메이션 재생
        if (outerGateAnimator != null)
        {
            outerGateAnimator.SetTrigger("Open");
        }

        yield return new WaitForSeconds(delayBeforeFade);

        // 화면 암전
        yield return StartCoroutine(ScreenFader.Instance.FadeOut(fadeOutDuration));

        yield return new WaitForSeconds(delayInDark);

        // 정원 스폰 지점으로 이동
        TeleportPlayerToGarden();

        // 화면 다시 밝아짐
        yield return StartCoroutine(ScreenFader.Instance.FadeIn(fadeInDuration));

        // 조작 복구 -> 이제부터 정원에서 자유 이동 가능
        SetPlayerControlEnabled(true);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.EnterGarden();
        }
    }

    private void TeleportPlayerToGarden()
    {
        if (gardenSpawnPoint == null || playerObject == null) return;

        if (characterController != null) characterController.enabled = false;

        playerObject.transform.position = gardenSpawnPoint.position;
        playerObject.transform.rotation = gardenSpawnPoint.rotation;

        if (characterController != null) characterController.enabled = true;
    }

    private void SetPlayerControlEnabled(bool enabled)
    {
        if (playerMovementScript != null) playerMovementScript.enabled = enabled;
        if (mouseLookScript != null) mouseLookScript.enabled = enabled;
    }
}
