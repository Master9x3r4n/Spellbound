using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    [Header("Gameplay Components")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private AttackManager attackManager;

    public static event Action<Vector2> OnMoveInput;
    public static event Action<Vector2> OnLookInput;
    public static event Action OnJumpInput;
    public static event Action OnTogglePlayerMenu;
    public static event Action OnTogglePauseMenu;
    public static event Action OnSwapAttackInput;
    public static event Action OnAttackPressInput;

    private void OnEnable()
    {
        UISceneManager.OnMenuStateChanged += SetMenuState;
    }

    private void OnDisable()
    {
        UISceneManager.OnMenuStateChanged -= SetMenuState;
    }

    private void SetMenuState(bool isMenuOpen)
    {
        playerController.enabled = !isMenuOpen;
        attackManager.enabled = !isMenuOpen;
    }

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

    public void TogglePauseMenu(InputAction.CallbackContext context)
    {
        if (context.started) OnTogglePauseMenu?.Invoke();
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