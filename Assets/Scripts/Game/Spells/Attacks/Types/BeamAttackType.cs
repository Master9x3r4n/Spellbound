using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BeamAttackType", menuName = "Spells/Attack Types/Beam")]
public class BeamAttackType : TickMaskAttackType
{
    [Header("Beam Settings")]
    [SerializeField] private float maxDistance = 50f;
    [SerializeField] private float beamRadius = 0.4f;
    [SerializeField] private LayerMask obstacleLayerMask = ~0;

    protected override void PerformTick(AttackSpell spell, AttackContext context, int damagePerTick, HashSet<Entity> cacheHits)
    {
        Vector3 origin = context.muzzle != null ? context.muzzle.position : context.caster.position;
        Vector3 direction = context.aimCamera != null ? context.aimCamera.transform.forward : context.caster.forward;

        // obstacle check
        float effectiveDistance = maxDistance;
        if (Physics.Raycast(origin, direction, out RaycastHit obstacleHit, maxDistance, obstacleLayerMask, QueryTriggerInteraction.Ignore))
        {
            effectiveDistance = obstacleHit.distance;
        }

        // pierce enemies up to effective distance
        RaycastHit[] hits = Physics.SphereCastAll(origin, beamRadius, direction, effectiveDistance, targetLayerMask, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            TryApplyTickDamage(hit.collider, spell, damagePerTick, cacheHits);
        }
    }
}