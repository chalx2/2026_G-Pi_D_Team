using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 게임의 큰 상태 흐름(인트로 -> 정원 자유이동 -> 게임 시작)을 관리하는 싱글톤.
/// 정문(InteractableDoor)의 onOpened 이벤트에 StartGame()을 연결해서 사용.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Intro, Garden, Playing }
    public GameState CurrentState { get; private set; } = GameState.Intro;

    [Header("게임 시작 시 실행할 이벤트")]
    public UnityEvent onGameStart; // 예: 몬스터 AI 활성화, 퍼즐 시스템 시작, BGM 전환 등

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // Garden -> Interior 씬 전환에도 유지
    }

    /// <summary>인트로(철창 컷씬)가 끝나고 정원에서 자유 이동이 시작될 때 호출</summary>
    public void EnterGarden()
    {
        CurrentState = GameState.Garden;
    }

    /// <summary>정문을 열어서 실제 게임(공포 방탈출)이 시작될 때 호출</summary>
    public void StartGame()
    {
        if (CurrentState == GameState.Playing) return;

        CurrentState = GameState.Playing;
        onGameStart?.Invoke();
    }
}
