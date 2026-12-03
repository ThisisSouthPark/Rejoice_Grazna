using UnityEngine;

/// <summary>탄도 계산에 필요한 입력값. 발사 위치, 방향, 초기 속도(m/s).</summary>
public readonly struct BallisticRequest
{
    public readonly Vector3 Origin;
    public readonly Vector3 Direction;
    public readonly float Speed;

    public BallisticRequest(Vector3 origin, Vector3 direction, float speed)
    {
        Origin = origin;
        Direction = direction;
        Speed = speed;
    }
}

/// <summary>탄도 계산 결과. 맞았는지, 맞은 정보, 탄이 도착한 지점, 비행 시간.</summary>
public readonly struct BallisticResult
{
    public readonly bool DidHit;
    public readonly RaycastHit Hit;
    /// <summary>맞았으면 충돌 지점, 빗나갔으면 궤적이 끝난 지점.</summary>
    public readonly Vector3 EndPoint;
    public readonly float FlightTime;

    public BallisticResult(bool didHit, RaycastHit hit, Vector3 endPoint, float flightTime)
    {
        DidHit = didHit;
        Hit = hit;
        EndPoint = endPoint;
        FlightTime = flightTime;
    }
}

/// <summary>
/// 탄도 계산 추상화. 총은 이 인터페이스에만 의존하므로
/// 나중에 항력, 바람, 관통 등 다른 구현으로 교체해도 총 코드는 바뀌지 않는다.
/// </summary>
public interface IBallistics
{
    BallisticResult Trace(in BallisticRequest request);
}