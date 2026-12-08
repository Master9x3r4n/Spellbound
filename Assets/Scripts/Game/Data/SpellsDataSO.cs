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
}