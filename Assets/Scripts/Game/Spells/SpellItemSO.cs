using UnityEngine;

[System.Serializable]
public enum SpellType
{
    Attack,
    Passive,
}

public abstract class SpellItemSO: InventoryItemSO
{
    [Header("Spell Information")]
    [SerializeField] public WeaknessType element;
    [SerializeField] public SpellType spellType;
}