using System.Collections.Generic;
using UnityEngine;

public class Enemy: Entity
{
    [SerializeField] private bool isImmortal = false;

    protected override bool ReduceToughness(Damage damage)
    {
        if (IsWeakToDamage(damage)) toughness -= 1;
        return toughness <= 0;
    }

    protected override void OnDeath()
    {
        if (isImmortal)
        {
            ResetStats();
            Debug.Log($"Reset stats; hp: {health}, toughness: {toughness}");
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
