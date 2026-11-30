using UnityEngine;
using UnityEngine.InputSystem;

namespace Rejoice_Grazna
{
    /// <summary>
    /// 마우스 시점 회전만 담당하는 1인칭 카메라 컨트롤러.
    /// yawRoot(플레이어 몸통)는 좌우, pitchPivot(카메라)은 상하로 회전한다.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerCameraController : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("좌우 회전 대상. 비워두면 이 오브젝트")]
        [SerializeField] private Transform yawRoot;
        [Tooltip("상하 회전 대상. 비워두면 자식 카메라")]
        [SerializeField] private Transform pitchPivot;

        [Header("Look")]
        [SerializeField, Min(0f)] private float sensitivity = 0.1f;
        [SerializeField] private Vector2 pitchLimits = new(-80f, 80f);
        [SerializeField] private bool invertY;

        [Header("Cursor")]
        [SerializeField] private bool lockCursor = true;

        private float _yaw;
        private float _pitch;

        public float Yaw => _yaw;
        public float Pitch => _pitch;

        private void Awake()
        {
            Debug.Log("Camera Awake");
            if (yawRoot == null) yawRoot = transform;

            if (pitchPivot == null)
            {
                var cam = GetComponentInChildren<Camera>();
                if (cam != null) pitchPivot = cam.transform;
            }

            _yaw = yawRoot.localEulerAngles.y;
            _pitch = pitchPivot != null ? NormalizeAngle(pitchPivot.localEulerAngles.x) : 0f;
        }

        private void OnEnable()
        {
            if (!lockCursor) return;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            if (!lockCursor) return;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void LateUpdate()
        {
            if (Mouse.current == null) return;

            // 마우스 델타는 이미 프레임당 이동량이므로 deltaTime을 곱하지 않는다.
            Vector2 delta = Mouse.current.delta.ReadValue();
            float ySign = invertY ? -1f : 1f;

            _yaw += delta.x * sensitivity;
            _pitch = Mathf.Clamp(_pitch - delta.y * sensitivity * ySign, pitchLimits.x, pitchLimits.y);

            ApplyRotation();
        }

        /// <summary>시점을 도 단위로 가산한다. (예: 반동 등 외부 시스템용)</summary>
        public void AddLookOffset(Vector2 degrees)
        {
            _yaw += degrees.x;
            _pitch = Mathf.Clamp(_pitch - degrees.y, pitchLimits.x, pitchLimits.y);
            ApplyRotation();
        }

        private void ApplyRotation()
        {
            yawRoot.localRotation = Quaternion.Euler(0f, _yaw, 0f);
            if (pitchPivot != null) pitchPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private static float NormalizeAngle(float angle) => angle > 180f ? angle - 360f : angle;
    }
}