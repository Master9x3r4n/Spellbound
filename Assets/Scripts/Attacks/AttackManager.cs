using UnityEngine;

public class AttackManager : MonoBehaviour
{
    [Header("Equipped Spells")]
    [SerializeField] private AttackSpell primarySpell;
    [SerializeField] private AttackSpell secondarySpell;

    [Header("Scene References")]
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Camera playerCamera;

    private float _nextAttackTime;
    private AttackSpell currentSpell;
    private bool _isPrimarySelected = true;

    private void Start()
    {
        _isPrimarySelected = true;
        EquipSpell(primarySpell);
    }

    private void OnEnable()
    {
        PlayerInputHandler.OnAttackPressInput += TryAttack;
        PlayerInputHandler.OnSwapAttackInput += SwapAttack;
    }

    private void OnDisable()
    {
        PlayerInputHandler.OnAttackPressInput -= TryAttack;
        PlayerInputHandler.OnSwapAttackInput -= SwapAttack;
    }

    public void EquipSpell(AttackSpell newSpell)
    {
        currentSpell = newSpell;
    }

    private void TryAttack()
    {
        if (currentSpell == null || Time.time < _nextAttackTime) return;
        // TODO: Check & deduct currentSpell.manaCost from your player mana component here

        _nextAttackTime = Time.time + currentSpell.cooldown;

        AttackContext context = new AttackContext
        {
            caster = transform,
            muzzle = muzzlePoint,
            aimCamera = playerCamera,
            coroutineRunner = this
        };

        currentSpell.Cast(context);
    }

    private void SwapAttack()
    {
        _isPrimarySelected = !_isPrimarySelected;
        EquipSpell((_isPrimarySelected) ? primarySpell : secondarySpell);
        Debug.Log($"Currently Equipped: {currentSpell.name}");
    }
}
