using UnityEngine;

[CreateAssetMenu(fileName = "AttackSpell", menuName = "Spells/AttackSpell")]
public class AttackSpell : ScriptableObject
{
    [SerializeField] public string spellName;
    
    [Header("Spell Stats")]
    [SerializeField] public int baseDamage;
    [SerializeField] public WeaknessType damageType;
    [SerializeField] public float cooldown = 0.5f;
    [SerializeField] public float manaCost = 10;

    [Header("Spell Type")] 
    [SerializeField] private AttackType attackType;
    
    public void Cast(AttackContext context)
    {
        if (attackType != null)
        {
            attackType.Execute(this, context);
        }
    }
}
