using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnleashAttackType", menuName = "Spells/Attack Types/Unleash")]
public class UnleashAttackType : TickMaskAttackType
{
    [Header("Unleash Settings")]
    [SerializeField] private float radius = 6f;

    protected override void PerformTick(AttackSpell spell, AttackContext context, int damagePerTick, HashSet<Entity> cacheHits)
    {
        Vector3 origin = context.caster.position;
        Collider[] colliders = Physics.OverlapSphere(origin, radius, targetLayerMask, QueryTriggerInteraction.Ignore);

        foreach (Collider collider in colliders)
        {
            TryApplyTickDamage(collider, spell, damagePerTick, cacheHits);
        }
    }

    protected override GameObject SpawnVfx(AttackContext context)
    {
        if (vfxPrefab == null) return null;
        return Instantiate(vfxPrefab, context.caster.position, Quaternion.identity, context.caster);
    }
}