using UnityEngine;

public abstract class Entity: MonoBehaviour
{
    protected EntityStatsSO Stats;
    protected float reductionMultiplier;

    public int TakeDamage(Damage damage)
    {
        var damageTaken = Mathf.RoundToInt(damage.ComputedTotal);
        if (!ReduceToughness(damage)) damageTaken = Mathf.RoundToInt(damageTaken * reductionMultiplier);
        
        Stats.Health -= damageTaken;
        if (Stats.Health <= 0)
            OnDeath();
        
        return damageTaken;
    }
    
    protected abstract bool ReduceToughness(Damage damage);
    protected abstract void OnDeath();
}