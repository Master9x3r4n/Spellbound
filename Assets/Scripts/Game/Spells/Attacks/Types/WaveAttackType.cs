using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveAttackType", menuName = "Spells/Attack Types/Wave")]
public class WaveAttackType : TickMaskAttackType
{
    [Header("Wave Settings")]
    [SerializeField] private float radius = 8f;
    [Range(10f, 180f)] [SerializeField] private float coneAngle = 60f;
    [SerializeField] private LayerMask obstacleLayerMask = ~0;

    protected override void PerformTick(AttackSpell spell, AttackContext context, int damagePerTick, HashSet<Entity> cacheHits)
    {
        Vector3 origin = context.muzzle != null ? context.muzzle.position : context.caster.position;
        Vector3 forward = context.aimCamera != null ? context.aimCamera.transform.forward : context.caster.forward;

        Collider[] colliders = Physics.OverlapSphere(origin, radius, targetLayerMask, QueryTriggerInteraction.Ignore);
        foreach (Collider collider in colliders)
        {
            // aim at the collider center to avoid raycasting into the floor
            Vector3 targetCenter = collider.bounds.center;
            Vector3 dirToTarget = targetCenter - origin;
            float distanceToTarget = dirToTarget.magnitude;

            if (distanceToTarget > radius) continue;

            // cone angle check
            if (Vector3.Angle(forward, dirToTarget) > coneAngle * 0.5f) continue;

            // obstacle line-of-sight check
            if (Physics.Raycast(origin, dirToTarget.normalized, distanceToTarget, obstacleLayerMask, QueryTriggerInteraction.Ignore))
            {
                continue;
            }

            TryApplyTickDamage(collider, spell, damagePerTick, cacheHits);
        }
    }
}