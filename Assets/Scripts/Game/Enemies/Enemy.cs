using System;
using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] private bool isImmortal = false;

    public event Action OnEnemyDeath;
    public event Action OnEnemyReset;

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
            OnEnemyReset?.Invoke();
            Debug.Log($"Reset stats; hp: {health}, toughness: {toughness}");
        }
        else
        {
            SpawnDrops(); 
            OnEnemyDeath?.Invoke();
            Destroy(gameObject);
        }
    }
}