using UnityEngine;

/// <summary>
/// 중력 낙차만 적용한 레이캐스트 탄도 계산.
/// 포물선 궤적 P(t) = O + V*t + 0.5*g*t^2 을 짧은 시간 간격으로 잘라
/// 각 구간마다 Physics.Raycast로 충돌을 검사한다.
/// 이 클래스의 책임은 "탄이 어디에 맞는가" 계산 하나뿐이다.
/// </summary>
public class RaycastBallistics : MonoBehaviour, IBallistics
{
    [Header("Collision")]
    [SerializeField] private LayerMask hitMask = ~0;

    [Header("Simulation")]
    [Tooltip("궤적을 나누는 시간 간격(초). 작을수록 정확하지만 레이캐스트가 늘어난다.")]
    [SerializeField, Min(0.001f)] private float stepTime = 0.02f;
    [SerializeField, Min(0.1f)] private float maxFlightTime = 3f;
    [SerializeField] private float gravityScale = 1f;

    [Header("Debug")]
    [SerializeField] private bool drawDebugPath;
    [SerializeField, Min(0f)] private float debugDuration = 2f;

    public BallisticResult Trace(in BallisticRequest request)
    {
        Vector3 velocity = request.Direction.normalized * request.Speed;
        Vector3 gravity = Physics.gravity * gravityScale;

        int stepCount = Mathf.CeilToInt(maxFlightTime / stepTime);
        Vector3 prevPoint = request.Origin;
        float prevTime = 0f;

        for (int i = 1; i <= stepCount; i++)
        {
            float time = i * stepTime;
            Vector3 nextPoint = PositionAt(request.Origin, velocity, gravity, time);

            Vector3 segment = nextPoint - prevPoint;
            float length = segment.magnitude;

            if (length > Mathf.Epsilon &&
                Physics.Raycast(prevPoint, segment / length, out RaycastHit hit, length,
                                hitMask, QueryTriggerInteraction.Ignore))
            {
                if (drawDebugPath)
                    Debug.DrawLine(prevPoint, hit.point, Color.red, debugDuration);

                float flightTime = prevTime + stepTime * (hit.distance / length);
                return new BallisticResult(true, hit, hit.point, flightTime);
            }

            if (drawDebugPath)
                Debug.DrawLine(prevPoint, nextPoint, Color.yellow, debugDuration);

            prevPoint = nextPoint;
            prevTime = time;
        }

        return new BallisticResult(false, default, prevPoint, maxFlightTime);
    }

    private static Vector3 PositionAt(Vector3 origin, Vector3 velocity, Vector3 gravity, float time)
    {
        return origin + velocity * time + 0.5f * time * time * gravity;
    }
}