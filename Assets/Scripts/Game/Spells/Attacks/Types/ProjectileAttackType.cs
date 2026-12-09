using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileAttackType", menuName = "Spells/Attack Types/Projectile")]
public class ProjectileAttackType : AttackType
{
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private LayerMask aimLayerMask = ~0;
    [SerializeField] private float maxAimDistance = 25f;
    [SerializeField] private float minAimDistance = 2f;

    public override void Execute(AttackSpell spell, AttackContext context)
    {
        // create projectile
        Vector3 dir = CalculateTarget(context);
        Projectile projectile = Instantiate(projectilePrefab, context.muzzle.position, Quaternion.LookRotation(dir));
    
        // TODO: Pass spell.damage into the projectile instead of hardcoding it inside TempBullet
        projectile.Initialize(spell.baseDamage, spell.element); 
    }

    private Vector3 CalculateTarget(AttackContext context)
    {
        Ray aimRay = context.aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 targetPoint = Physics.Raycast(aimRay, out RaycastHit hit, maxAimDistance, aimLayerMask, QueryTriggerInteraction.Ignore)
            ? (hit.distance < minAimDistance ? aimRay.GetPoint(minAimDistance) : hit.point)
            : aimRay.GetPoint(maxAimDistance);
        Vector3 dir = (targetPoint - context.muzzle.position).normalized;
        return dir;
    }
}
