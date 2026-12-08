using UnityEngine;
using UnityEngine.InputSystem;

namespace GridInventorySystem
{
    /// <summary>
    /// 키 입력으로 인벤토리 패널을 열고 닫는 것만 담당.
    /// 항상 활성 상태인 오브젝트에 붙일 것 (패널 자신에게 붙이면 꺼질 때 입력도 같이 죽는다).
    /// </summary>
    public sealed class InventoryToggleInput : MonoBehaviour
    {
        [SerializeField] private InputActionReference toggleAction; // 예: Tab
        [SerializeField] private GameObject panelRoot;              // 켜고 끌 인벤토리 패널

        private void OnEnable()
        {
            toggleAction.action.performed += OnToggle;
            toggleAction.action.Enable();
        }

        private void OnDisable()
        {
            toggleAction.action.performed -= OnToggle;
        }

        private void OnToggle(InputAction.CallbackContext _)
        {
            bool open = !panelRoot.activeSelf;
            panelRoot.SetActive(open);

            // 1인칭 게임 기준: 열면 커서 해제, 닫으면 다시 잠금
            Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = open;
        }
    }
}
