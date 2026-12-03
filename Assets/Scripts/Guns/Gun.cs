using System;
using UnityEngine;

/// <summary>입력 쪽이 총에 요구하는 최소 기능.</summary>
public interface IFirearm
{
    bool IsAutomatic { get; }
    bool TryFire();
}

/// <summary>발사 사실을 알려주는 쪽. 반동, 트레이서, 이펙트 등이 구독한다.</summary>
public interface IShotSource
{
    event Action<BallisticResult> ShotFired;
}

/// <summary>
/// 총 발사 담당. 연사 속도 관리 -> 탄도 계산 요청 -> 결과 이벤트 발행까지만 한다.
/// 입력 읽기, 데미지 처리, 이펙트, 탄약은 이 클래스의 일이 아니므로
/// 필요하면 각각 별도 컴포넌트가 ShotFired 이벤트를 구독해서 처리한다.
/// </summary>
public class Gun : MonoBehaviour, IFirearm, IShotSource
{
    [Header("Aim")]
    [Tooltip("탄이 출발할 기준. 보통 플레이어 카메라 Transform. 조준점과 탄착점을 맞추기 위해 총구 대신 카메라를 쓴다.")]
    [SerializeField] private Transform aimSource;

    [Header("Weapon Stats")]
    [Tooltip("총구 초속(m/s)")]
    [SerializeField, Min(1f)] private float muzzleVelocity = 800f;
    [SerializeField, Min(1f)] private float roundsPerMinute = 600f;
    [SerializeField] private bool isAutomatic = true;

    private IBallistics ballistics;
    private float nextFireTime;

    public bool IsAutomatic => isAutomatic;

    /// <summary>발사될 때마다 탄도 결과와 함께 호출된다.</summary>
    public event Action<BallisticResult> ShotFired;

    private void Awake()
    {
        ballistics = GetComponent<IBallistics>();

        if (ballistics == null)
            Debug.LogError($"{nameof(Gun)}: 같은 오브젝트에 IBallistics 구현체가 필요합니다.", this);
        if (aimSource == null)
            Debug.LogError($"{nameof(Gun)}: aimSource가 비어 있습니다.", this);
    }

    public bool TryFire()
    {
        if (ballistics == null || aimSource == null) return false;
        if (Time.time < nextFireTime) return false;

        nextFireTime = Time.time + 60f / roundsPerMinute;

        var request = new BallisticRequest(aimSource.position, aimSource.forward, muzzleVelocity);
        BallisticResult result = ballistics.Trace(request);

        ShotFired?.Invoke(result);
        return true;
    }
}