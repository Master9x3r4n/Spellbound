
using System;
using System.Linq;
using System.Collections.Generic;

public class Damage
{
    private int _baseDmg = 0;
    private readonly Dictionary<WeaknessType, float> _bonusDmg = 
        Enum.GetValues(typeof(WeaknessType))
            .Cast<WeaknessType>()
            .ToDictionary(e => e, e => 0.0f);
    
    private float BonusMult => 1 + _bonusDmg.Values.Sum();
    public float ComputedTotal => _baseDmg * BonusMult;

    public Damage(int baseDmg)
    {
        _baseDmg = baseDmg;
    }

    public float AddBonusDmg(WeaknessType type, float dmg)
    {
        _bonusDmg[type] += dmg;
        return dmg;
    }
    
    
}