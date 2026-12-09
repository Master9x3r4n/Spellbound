using UnityEngine;

public enum PassiveType
{
    MaxHealth,
    MaxDefense,
    MaxMana,
    ExtraJumps
}

[CreateAssetMenu(fileName = "PassiveSpell", menuName = "Spells/PassiveSpell")]
public class PassiveSpell : SpellItemSO
{
    [Header("Passive Effect")]
    [SerializeField] private PassiveType passiveType;
    [SerializeField] private int effectValue = 20;

    public PassiveType Type => passiveType;
    public int Value => effectValue;
}