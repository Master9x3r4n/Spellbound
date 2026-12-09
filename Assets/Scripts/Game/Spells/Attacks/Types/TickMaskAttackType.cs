using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TickMaskAttackType : AttackType
{
    [Header("Tick Settings")]
    [SerializeField] protected float duration = 1.5f;
    [SerializeField] protected float tickRate = 0.25f;

    [Header("Layers")]
    [SerializeField] protected LayerMask targetLayerMask = ~0;

    [Header("VFX")]
    [SerializeField] protected GameObject vfxPrefab;

    public override void Execute(AttackSpell spell, AttackContext context)
    {
        if (context.coroutineRunner != null)
        {
            context.coroutineRunner.StartCoroutine(TickRoutine(spell, context));
        }
    }

    private IEnumerator TickRoutine(AttackSpell spell, AttackContext context)
    {
        int totalTicks = Mathf.Max(1, Mathf.RoundToInt(duration / tickRate));
        int damagePerTick = Mathf.Max(1, Mathf.RoundToInt((float)spell.baseDamage / totalTicks));
        GameObject vfxInstance = SpawnVfx(context);

        float elapsed = 0f;
        WaitForSeconds wait = new WaitForSeconds(tickRate);
        HashSet<Entity> cacheHits = new HashSet<Entity>();

        // idk what gemini did here but it apparently fixes a critical bug 
        try
        {
            while (elapsed < duration)
            {
                cacheHits.Clear();
                PerformTick(spell, context, damagePerTick, cacheHits);

                yield return wait;
                elapsed += tickRate;
            }
        }
        finally
        {
            // Guaranteed cleanup even if coroutine is stopped early
            if (vfxInstance != null)
            {
                Destroy(vfxInstance);
            }
        }
    }

    protected abstract void PerformTick(AttackSpell spell, AttackContext context, int damagePerTick, HashSet<Entity> cacheHits);

    protected virtual GameObject SpawnVfx(AttackContext context)
    {
        if (vfxPrefab == null) return null;
        Transform parent = context.muzzle != null ? context.muzzle : context.caster;
        return Instantiate(vfxPrefab, parent.position, parent.rotation, parent);
    }
    
    protected virtual Entity ResolveEntity(Collider col)
    {
        return col != null ? col.GetComponentInParent<Entity>() : null;
    }

    protected void TryApplyTickDamage(Collider col, AttackSpell spell, int damagePerTick, HashSet<Entity> cacheHits)
    {
        Entity entity = ResolveEntity(col);
        if (entity == null || cacheHits.Contains(entity)) return;

        cacheHits.Add(entity);
        Damage dmg = new Damage(damagePerTick);
        dmg.AddBonusDmg(spell.element, 5f);
        entity.TakeDamage(dmg);
    }
}