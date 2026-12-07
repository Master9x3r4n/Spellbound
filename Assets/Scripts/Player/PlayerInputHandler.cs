using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public static event Action<Vector2> OnMoveInput;
    public static event Action<Vector2> OnLookInput;
    public static event Action OnJumpInput;
    public static event Action OnTogglePlayerMenu;
    public static event Action OnSwapAttackInput;
    public static event Action OnAttackPressInput;

    public void MoveInput(InputAction.CallbackContext context)
    {
        OnMoveInput?.Invoke(context.ReadValue<Vector2>());
    }

    public void LookInput(InputAction.CallbackContext context)
    {
        OnLookInput?.Invoke(context.ReadValue<Vector2>());
    }

    public void JumpInput(InputAction.CallbackContext context)
    {
        if (context.started) OnJumpInput?.Invoke();
    }
    
    public void TogglePlayerMenu(InputAction.CallbackContext context)
    {
        if (context.performed) OnTogglePlayerMenu?.Invoke();
    }

    public void SwapAttackInput(InputAction.CallbackContext context)
    {
        if (context.performed) OnSwapAttackInput?.Invoke();
    }

    public void AttackPressInput(InputAction.CallbackContext context)
    {
        if (context.performed) OnAttackPressInput?.Invoke();
    }
}
