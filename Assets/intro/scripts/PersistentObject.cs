using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 씬이 전환되어도 파괴되지 않아야 하는 오브젝트에 붙이는 컴포넌트.
/// 플레이어, GameManager, ScreenFader(Canvas) 등에 사용.
///
/// uniqueKey는 겹치면 안 됨 (예: "Player", "GameManager", "ScreenFader").
/// 씬이 다시 로드될 때 같은 key를 가진 오브젝트가 이미 있으면
/// 새로 생긴 쪽을 파괴해서 중복 생성을 막음.
/// </summary>
public class PersistentObject : MonoBehaviour
{
    private static readonly HashSet<string> existingKeys = new HashSet<string>();

    public string uniqueKey = "Player";

    private void Awake()
    {
        if (existingKeys.Contains(uniqueKey))
        {
            Destroy(gameObject);
            return;
        }

        existingKeys.Add(uniqueKey);
        DontDestroyOnLoad(gameObject);
    }
}
