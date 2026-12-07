using UnityEngine;

[CreateAssetMenu(fileName = "WaveAttackType", menuName = "Spells/Attack Types/Wave")]
public class WaveAttackType : AttackType
{
    [SerializeField] private float duration = 2f;
    [SerializeField] private float tickRate = 0.25f;
    [SerializeField] private float radius = 5f;

    public override void Execute(AttackSpell spell, AttackContext context)
    {
        context.coroutineRunner.StartCoroutine(WaveRoutine(spell, context));
    }

    private System.Collections.IEnumerator WaveRoutine(AttackSpell spell, AttackContext context)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            // TODO: Perform OverlapSphere / cone check around context.caster and apply spell.damage
            yield return new WaitForSeconds(tickRate);
            elapsed += tickRate;
        }
    }
}