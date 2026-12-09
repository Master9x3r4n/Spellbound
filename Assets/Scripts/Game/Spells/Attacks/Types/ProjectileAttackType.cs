using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileAttackType", menuName = "Spells/Attack Types/Projectile")]
public class ProjectileAttackType : AttackType
{
    [SerializeField] private LayerMask aimLayerMask = ~0;
    [SerializeField] private float maxAimDistance = 25f;
    [SerializeField] private float minAimDistance = 2f;

    public override void Execute(AttackSpell spell, AttackContext context)
    {
        Vector3 spawnPos = context.muzzle != null ? context.muzzle.position : context.caster.position;
        Vector3 dir = CalculateTarget(context, spawnPos);
        GameObject projectileObj = Instantiate(spell.spellPrefab, spawnPos, Quaternion.LookRotation(dir));

        if (projectileObj.TryGetComponent<Projectile>(out Projectile projectile))
        {
            projectile.Initialize(spell.baseDamage, spell.element);
        }
    }

    private Vector3 CalculateTarget(AttackContext context, Vector3 spawnPos)
    {
        if (context.aimCamera == null)
            return context.caster != null ? context.caster.forward : Vector3.forward;

        Ray aimRay = context.aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 targetPoint = Physics.Raycast(aimRay, out RaycastHit hit, maxAimDistance, aimLayerMask, QueryTriggerInteraction.Ignore)
            ? (hit.distance < minAimDistance ? aimRay.GetPoint(minAimDistance) : hit.point)
            : aimRay.GetPoint(maxAimDistance);

        return (targetPoint - spawnPos).normalized;
    }
}