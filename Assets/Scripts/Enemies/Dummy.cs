using System.Collections.Generic;
using UnityEngine;

public class Dummy: Entity
{
    private List<WeaknessType> _weaknesses;

    protected override bool ReduceToughness(Damage damage)
    {
        int toughnessReduction = Mathf.RoundToInt(damage.ComputedTotal * (1 - reductionMultiplier));
        throw new System.NotImplementedException();
    }

    protected override void OnDeath()
    {
        Stats.ResetStats();
    }
}
