using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 정조준 입력만 담당(우클릭 누르는 동안 정조준).
/// (구 Input Manager라면 Input.GetMouseButton(1)로 바꾸면 된다.)
/// </summary>
public class AimInput : MonoBehaviour
{
    private IAimable aimable;

    private void Awake()
    {
        aimable = GetComponent<IAimable>();

        if (aimable == null)
            Debug.LogError($"{nameof(AimInput)}: 같은 오브젝트에 IAimable 구현체가 필요합니다.", this);
    }

    private void Update()
    {
        if (aimable == null || Mouse.current == null) return;

        aimable.SetAiming(Mouse.current.rightButton.isPressed);
    }
}