using UnityEngine;

public class AttackManager : MonoBehaviour
{
    [Header("Spells Equipped")]
    [SerializeField] private SpellsDataSO equippedSpells;

    [Header("Scene References")]
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Camera playerCamera;

    private float _nextAttackTime;
    private bool _isPrimarySelected = true;

    private AttackSpell CurrentSpell => equippedSpells == null
        ? null
        : (_isPrimarySelected ? equippedSpells.primarySpell : equippedSpells.secondarySpell);

    private void Start()
    {
        _isPrimarySelected = true;
        LogCurrentSpell();
    }

    private void OnEnable()
    {
        PlayerInputHandler.OnAttackPressInput += TryAttack;
        PlayerInputHandler.OnSwapAttackInput += SwapAttack;
        equippedSpells.OnSpellsChanged += LogCurrentSpell;

        LogCurrentSpell();
    }

    private void OnDisable()
    {
        PlayerInputHandler.OnAttackPressInput -= TryAttack;
        PlayerInputHandler.OnSwapAttackInput -= SwapAttack;
        equippedSpells.OnSpellsChanged -= LogCurrentSpell;
    }

    public void EquipSpell(AttackSpell newSpell)
    {
        if (equippedSpells == null) return;

        if (_isPrimarySelected)
            equippedSpells.primarySpell = newSpell;
        else
            equippedSpells.secondarySpell = newSpell;

        equippedSpells.NotifySpellsChanged();
    }

    private void LogCurrentSpell()
    {
        AttackSpell active = CurrentSpell;
        Debug.Log($"Currently Equipped ({(_isPrimarySelected ? "Primary" : "Secondary")}): {(active != null ? active.name : "None")}");
    }

    private void TryAttack()
    {
        AttackSpell spell = CurrentSpell;
        if (spell == null || Time.time < _nextAttackTime) return;
        // TODO: Check & deduct spell.manaCost from your player mana component here

        _nextAttackTime = Time.time + spell.cooldown;

        AttackContext context = new AttackContext
        {
            caster = transform,
            muzzle = muzzlePoint,
            aimCamera = playerCamera,
            coroutineRunner = this
        };

        spell.Cast(context);
    }

    private void SwapAttack()
    {
        _isPrimarySelected = !_isPrimarySelected;
        LogCurrentSpell();
    }
    
    private void OnDrawGizmosSelected()
    {
        // Draw Unleash / Wave test sphere around the player
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, 10f); // replace with your radius to preview
    }
}