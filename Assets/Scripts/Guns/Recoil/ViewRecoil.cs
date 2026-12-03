using UnityEngine;

/// <summary>
/// 발사할 때마다 시점(RecoilPivot)을 위로 튀게 하고 다시 원래대로 돌아오게 한다.
/// 이 컴포넌트는 반동만 담당하며, 마우스 시점은 다른 카메라 스크립트가 맡는다.
/// 계층: CameraRoot > RecoilPivot(이 컴포넌트) > Camera > WeaponHolder > Gun
/// </summary>
public class ViewRecoil : MonoBehaviour
{
    [Header("Kick (발당 각도, degree)")]
    [SerializeField, Min(0f)] private float verticalKick = 1.2f;
    [SerializeField, Min(0f)] private float horizontalKick = 0.35f;
    [Tooltip("반동이 누적될 수 있는 최대 위쪽 각도")]
    [SerializeField, Min(0f)] private float maxVerticalRecoil = 12f;

    [Header("Response")]
    [Tooltip("클수록 반동이 즉각적으로 튄다")]
    [SerializeField, Min(0.1f)] private float snappiness = 18f;
    [Tooltip("클수록 빨리 원래 시점으로 돌아온다")]
    [SerializeField, Min(0.1f)] private float returnSpeed = 8f;

    [Header("Aim")]
    [Tooltip("정조준 중 반동 배율. 0.6이면 정조준 시 반동이 60%")]
    [SerializeField, Range(0f, 1f)] private float aimRecoilMultiplier = 0.6f;

    private IShotSource shotSource;
    private IAimState aimState;

    private Vector3 targetEuler;
    private Vector3 currentEuler;

    private void Awake()
    {
        shotSource = GetComponentInChildren<IShotSource>(true);
        aimState = GetComponentInChildren<IAimState>(true);

        if (shotSource == null)
            Debug.LogError($"{nameof(ViewRecoil)}: 하위 오브젝트에서 IShotSource(Gun)를 찾지 못했습니다.", this);
    }

    private void OnEnable()
    {
        if (shotSource != null) shotSource.ShotFired += OnShotFired;
    }

    private void OnDisable()
    {
        if (shotSource != null) shotSource.ShotFired -= OnShotFired;
    }

    private void OnShotFired(BallisticResult _)
    {
        float multiplier = aimState != null
            ? Mathf.Lerp(1f, aimRecoilMultiplier, aimState.AimAmount)
            : 1f;

        targetEuler += new Vector3(-verticalKick, Random.Range(-horizontalKick, horizontalKick), 0f) * multiplier;
        targetEuler.x = Mathf.Max(targetEuler.x, -maxVerticalRecoil);
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        // 목표 반동은 서서히 0으로 돌아가고, 실제 시점은 목표를 빠르게 따라간다.
        targetEuler = Vector3.Lerp(targetEuler, Vector3.zero, 1f - Mathf.Exp(-returnSpeed * dt));
        currentEuler = Vector3.Lerp(currentEuler, targetEuler, 1f - Mathf.Exp(-snappiness * dt));

        transform.localRotation = Quaternion.Euler(currentEuler);
    }
}