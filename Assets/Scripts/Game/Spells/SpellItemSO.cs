using UnityEngine;

public abstract class SpellItemSO: InventoryItemSO
{
    [Header("Spell Information")]
    [SerializeField] public WeaknessType element;
}