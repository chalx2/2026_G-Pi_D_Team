using System.Collections;
using UnityEngine;

/// <summary>
/// 화면 전체를 검은색으로 페이드 인/아웃 시키는 스크립트.
/// 씬에 Canvas(Screen Space - Overlay) 하나 만들고,
/// 그 안에 화면 전체를 덮는 검은색 Image를 추가한 뒤
/// 그 Image가 붙어있는 오브젝트에 CanvasGroup을 추가하고 이 스크립트를 붙이세요.
/// CanvasGroup의 alpha를 0으로 시작(투명, 안 보임) 상태로 두면 됩니다.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        // 이미 다른 씬에서 넘어온 ScreenFader가 있다면 이번에 새로 생긴 건 파괴
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 씬 어디서든 ScreenFader.Instance로 접근할 수 있도록 싱글톤 처리
        Instance = this;
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;

        transform.root.gameObject.SetActive(true);
        DontDestroyOnLoad(transform.root.gameObject); // Garden -> Interior 씬 전환에도 유지
    }

    /// <summary>화면을 검게 만듦 (0 -> 1)</summary>
    public IEnumerator FadeOut(float duration)
    {
        canvasGroup.blocksRaycasts = true;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    /// <summary>검은 화면을 다시 밝게 (1 -> 0)</summary>
    public IEnumerator FadeIn(float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(t / duration);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }
}
