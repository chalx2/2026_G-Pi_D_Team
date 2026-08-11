using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 씬 전환(Garden -> Interior 등)을 담당.
/// 페이드아웃 -> 새 씬 로드 -> 새 씬의 스폰 지점으로 플레이어 이동 -> 페이드인 순서로 처리.
///
/// 사용법:
/// - Player 오브젝트와 함께 DontDestroyOnLoad 처리된 오브젝트(예: GameManager)에 부착
/// - playerObject에 플레이어 루트 연결
/// - 이동할 씬에는 미리 "PlayerSpawnPoint" 같은 이름의 빈 오브젝트를 만들어 두어야 함
///   (이름은 InteractableDoor의 targetSpawnPointName과 일치해야 함)
/// </summary>
public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    public GameObject playerObject;

    private void Awake()
    {
        Instance = this;
    }

    public void TransitionToScene(string sceneName, string spawnPointName,
        float fadeOutDuration = 1f, float fadeInDuration = 1f)
    {
        StartCoroutine(DoTransition(sceneName, spawnPointName, fadeOutDuration, fadeInDuration));
    }

    private IEnumerator DoTransition(string sceneName, string spawnPointName,
        float fadeOutDuration, float fadeInDuration)
    {
        // 1. 화면 암전
        yield return StartCoroutine(ScreenFader.Instance.FadeOut(fadeOutDuration));

        // 2. 새 씬 로드 (Single 모드 = 기존 씬은 사라지고, DontDestroyOnLoad 오브젝트만 유지됨)
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        while (!op.isDone)
        {
            yield return null;
        }

        // 새 씬의 오브젝트들이 완전히 Awake/Start 되도록 한 프레임 대기
        yield return null;

        // 3. 새 씬의 스폰 지점으로 플레이어 이동
        MovePlayerToSpawnPoint(spawnPointName);

        // 4. 화면 다시 밝아짐
        yield return StartCoroutine(ScreenFader.Instance.FadeIn(fadeInDuration));

        // 씬 전환이 곧 "게임 시작"을 의미한다면 여기서 호출
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }

    private void MovePlayerToSpawnPoint(string spawnPointName)
    {
        if (playerObject == null) return;

        GameObject spawn = GameObject.Find(spawnPointName);
        if (spawn == null)
        {
            Debug.LogWarning($"[SceneTransitionManager] '{spawnPointName}' 이름의 스폰 지점을 새 씬에서 찾지 못했습니다.");
            return;
        }

        CharacterController cc = playerObject.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        playerObject.transform.position = spawn.transform.position;
        playerObject.transform.rotation = spawn.transform.rotation;

        if (cc != null) cc.enabled = true;
    }
}
