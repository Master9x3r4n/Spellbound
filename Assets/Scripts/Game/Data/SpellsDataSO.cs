using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SpellsDataSO", menuName = "Player Data/Spells Data")]
public class SpellsDataSO : ScriptableObject
{
    [Header("Attack Spells")]
    [SerializeField] public AttackSpell primarySpell;
    [SerializeField] public AttackSpell secondarySpell;

    [Header("Passive Spells")]
    [SerializeField] public PassiveSpell passiveSpell1;
    [SerializeField] public PassiveSpell passiveSpell2;

    public event Action OnSpellsChanged;

    public void NotifySpellsChanged()
    {
        OnSpellsChanged?.Invoke();
    }

    public void ResetLoadout(AttackSpell defaultPrimary = null, AttackSpell defaultSecondary = null, PassiveSpell defaultPassive1 = null, PassiveSpell defaultPassive2 = null)
    {
        primarySpell = defaultPrimary;
        secondarySpell = defaultSecondary;
        passiveSpell1 = defaultPassive1;
        passiveSpell2 = defaultPassive2;
        OnSpellsChanged?.Invoke();
    }
}