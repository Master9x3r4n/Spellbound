using UnityEngine;

public abstract class AttackType : ScriptableObject
{
    public abstract void Execute(AttackSpell spell, AttackContext context);
}