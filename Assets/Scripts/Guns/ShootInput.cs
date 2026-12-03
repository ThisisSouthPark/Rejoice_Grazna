using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 발사 입력만 담당. 입력을 읽어서 IFirearm.TryFire()를 호출할 뿐,
/// 연사 속도나 탄도는 모른다.
/// (구 Input Manager를 쓰는 프로젝트라면 Mouse.current 부분을
///  Input.GetMouseButton(0) / Input.GetMouseButtonDown(0)으로 바꾸면 된다.)
/// </summary>
public class ShootInput : MonoBehaviour
{
    private IFirearm firearm;

    private void Awake()
    {
        firearm = GetComponent<IFirearm>();

        if (firearm == null)
            Debug.LogError($"{nameof(ShootInput)}: 같은 오브젝트에 IFirearm 구현체가 필요합니다.", this);
    }

    private void Update()
    {
        if (firearm == null || Mouse.current == null) return;

        var fireButton = Mouse.current.leftButton;
        bool wantsToFire = firearm.IsAutomatic ? fireButton.isPressed : fireButton.wasPressedThisFrame;

        if (wantsToFire)
            firearm.TryFire();
    }
}