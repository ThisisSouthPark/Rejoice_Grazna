using UnityEngine;
using UnityEngine.InputSystem;

namespace GridInventorySystem
{
    /// <summary>입력(Input System) 연결만 담당. 회전 키를 바꿔도 드래그 로직은 건드리지 않는다.</summary>
    public sealed class DragRotateInput : MonoBehaviour
    {
        [SerializeField] private InputActionReference rotateAction; // 예: R 키
        [SerializeField] private InventoryDragController dragController;

        private void OnEnable()
        {
            rotateAction.action.performed += OnRotate;
            rotateAction.action.Enable();
        }

        private void OnDisable()
        {
            rotateAction.action.performed -= OnRotate;
        }

        private void OnRotate(InputAction.CallbackContext _) => dragController.ToggleRotation();
    }
}
