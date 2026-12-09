using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "AttackSpell", menuName = "Spells/AttackSpell")]
public class AttackSpell : SpellItemSO
{
    [Header("Attack Stats")]
    [SerializeField] public int baseDamage;
    [SerializeField] public float cooldown = 0.5f;
    [SerializeField] public float manaCost = 10;

    [Header("Spell Type")] 
    [SerializeField] private AttackType attackType;
    [SerializeField] public GameObject spellPrefab;
    
    public void Cast(AttackContext context)
    {
        if (attackType != null)
        {
            attackType.Execute(this, context);
        }
    }
}
