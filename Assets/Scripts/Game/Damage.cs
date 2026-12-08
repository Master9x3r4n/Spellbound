
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

/**
 * Writing comment here cause i forgor how this was calculated.
 * Inspired by HSR style computatation.
 * Total Damage = base damage * bonus multiplier
 * Bonus Multiplier = 1 + sum of all weakness-type bonuses
 */

public class Damage
{
    private int _baseDmg = 0;
    private readonly Dictionary<WeaknessType, float> _bonusDmg = 
        Enum.GetValues(typeof(WeaknessType))
            .Cast<WeaknessType>()
            .ToDictionary(e => e, e => 0.0f);
    
    private float BonusMult => 1 + _bonusDmg.Values.Sum();
    public int ComputedTotal => Mathf.RoundToInt(_baseDmg * BonusMult);

    public Damage(int baseDmg)
    {
        _baseDmg = baseDmg;
    }

    public float AddBonusDmg(WeaknessType type, float dmg)
    {
        _bonusDmg[type] += dmg;
        return dmg;
    }

    public bool CheckType(WeaknessType type)
    {
        return _bonusDmg[type] > 0;
    }
}