using UnityEngine;

public class Prop : Entity
{
    protected override bool ReduceToughness(Damage damage)
    {
        if (IsWeakToDamage(damage)) 
            toughness -= 1;
        
        return toughness <= 0;
    }

    protected override void OnDeath()
    {
        SpawnDrops();
        Destroy(gameObject);
    }
}