using UnityEngine;

/// <summary>
/// 차단기 정답을 맞추면 이 방(또는 여러 방)의 조명들을 한 번에 켜주는 스크립트.
/// BreakerBox의 onPowerRestored 이벤트에 이 스크립트의 TurnOn()을 연결해서 사용.
/// </summary>
public class LightGroupController : MonoBehaviour
{
    public Light[] roomLights;
    public AudioSource powerOnSound; // 선택: "치직" 하고 불 켜지는 효과음

    public void TurnOn()
    {
        foreach (var light in roomLights)
        {
            if (light != null) light.enabled = true;
        }

        if (powerOnSound != null)
        {
            powerOnSound.Play();
        }
    }

    public void TurnOff()
    {
        foreach (var light in roomLights)
        {
            if (light != null) light.enabled = false;
        }
    }
}
