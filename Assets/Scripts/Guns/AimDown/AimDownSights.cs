using UnityEngine;

/// <summary>입력 쪽이 정조준에 요구하는 최소 기능.</summary>
public interface IAimable
{
    void SetAiming(bool aiming);
}

/// <summary>정조준 진행도(0 = 지향사격, 1 = 완전 정조준). 반동 등이 참고한다.</summary>
public interface IAimState
{
    float AimAmount { get; }
}

/// <summary>
/// 정조준 담당. 무기 홀더를 가늠자가 화면 중앙에 오는 위치로 옮기고 카메라 FOV를 좁힌다.
/// 입력은 읽지 않는다(AimInput이 SetAiming을 호출).
/// WeaponHolder(카메라의 자식)에 붙인다.
/// </summary>
public class AimDownSights : MonoBehaviour, IAimable, IAimState
{
    [Header("Sight")]
    [Tooltip("가늠자/조준경 중심에 둔 빈 오브젝트. 정조준 시 이 점이 화면 중앙에 맞춰진다.")]
    [SerializeField] private Transform sightPoint;
    /*[Tooltip("sightPoint가 없을 때 쓰는 수동 이동량(홀더 로컬 좌표)")]
    [SerializeField] private Vector3 manualAdsOffset = new Vector3(-0.1f, 0.05f, 0f);*/

    [Header("Camera")]
    [SerializeField, Min(1f)] private float adsFov = 45f;

    [Header("Speed")]
    [Tooltip("정조준 전환에 걸리는 시간(초)")]
    [SerializeField, Min(0.01f)] private float aimTime = 0.15f;

    private Camera targetCamera;
    private Vector3 hipLocalPosition;
    private Vector3 adsLocalPosition;
    private float hipFov;
    private float progress; // 0~1 선형 진행도
    private bool aiming;

    public float AimAmount => Mathf.SmoothStep(0f, 1f, progress);

    private void Awake()
    {
        targetCamera = GetComponentInParent<Camera>();

        if (targetCamera == null)
        {
            Debug.LogError($"{nameof(AimDownSights)}: 부모 중에 Camera가 필요합니다.", this);
            enabled = false;
            return;
        }

        // Awake 시점의 자세를 지향사격(hip) 자세로 기록한다.
        hipFov = targetCamera.fieldOfView;
        hipLocalPosition = transform.localPosition;
        adsLocalPosition = hipLocalPosition + CalculateAdsOffset();
    }

    public void SetAiming(bool value) => aiming = value;

    private void Update()
    {
        progress = Mathf.MoveTowards(progress, aiming ? 1f : 0f, Time.deltaTime / aimTime);

        float t = AimAmount;
        transform.localPosition = Vector3.Lerp(hipLocalPosition, adsLocalPosition, t);
        targetCamera.fieldOfView = Mathf.Lerp(hipFov, adsFov, t);
    }

    /// <summary>sightPoint가 카메라 정중앙(깊이는 유지)에 오도록 하는 홀더 이동량.</summary>
    private Vector3 CalculateAdsOffset()
    {
        //if (sightPoint == null) return manualAdsOffset;

        Transform cam = targetCamera.transform;
        Vector3 sightInCamera = cam.InverseTransformPoint(sightPoint.position);
        Vector3 centeredWorld = cam.TransformPoint(new Vector3(0f, 180f, sightInCamera.z));
        Vector3 worldDelta = centeredWorld - sightPoint.position;

        return transform.parent != null
            ? transform.parent.InverseTransformVector(worldDelta)
            : worldDelta;
    }
}