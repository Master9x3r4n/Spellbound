using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatsSO", menuName = "Player Data/Stats")]
public class PlayerStatsSO : ScriptableObject
{
    [Header("Base Stats")]
    [SerializeField] public int baseHealth = 100;
    [SerializeField] public int baseDefense = 50;
    [SerializeField] public int baseMana = 100;
    
    public int maxHealth { get; private set; }
    public int maxDefense { get; private set; }
    public int maxMana { get; private set; }

    public int health { get; private set; }
    public int defense { get; private set; }
    public int mana { get; private set; }

    public event Action OnStatsChanged;
    public GameEvent PlayerHasDied;

    public void ResetAll()
    {
        maxHealth = baseHealth;
        health = maxHealth;

        maxDefense = baseDefense;
        defense = maxDefense;

        maxMana = baseMana;
        mana = maxMana;

        OnStatsChanged?.Invoke();
    }
    
    public void FullHealAndRestoreDefense()
    {
        health = maxHealth;
        defense = maxDefense;
        OnStatsChanged?.Invoke();
    }
    
    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;

        int remainingDamage = damage;

        if (defense > 0)
        {
            if (defense >= remainingDamage)
            {
                defense -= remainingDamage;
                remainingDamage = 0;
            }
            else
            {
                remainingDamage -= defense;
                defense = 0;
            }
        }

        if (remainingDamage > 0)
        {
            health = Mathf.Max(0, health - remainingDamage);
        }

        OnStatsChanged?.Invoke();

        if (health <= 0)
        {
            PlayerHasDied.Raise();
        }
    }

    public bool HasEnoughMana(int amount)
    {
        return mana >= amount;
    }

    public bool ConsumeMana(int amount)
    {
        if (!HasEnoughMana(amount)) return false;

        mana = Mathf.Max(0, mana - amount);
        OnStatsChanged?.Invoke();
        return true;
    }

    public void AddMana(int amount)
    {
        if (amount <= 0) return;

        mana = Mathf.Min(maxMana, mana + amount);
        OnStatsChanged?.Invoke();
    }

    public void RegenDefense(int amount)
    {
        if (defense >= maxDefense) return;

        defense = Mathf.Min(maxDefense, defense + amount);
        OnStatsChanged?.Invoke();
    }
    
    public void ApplyPassiveBonuses(int bonusHealth, int bonusDefense, int bonusMana)
    {
        maxHealth = baseHealth + bonusHealth;
        maxDefense = baseDefense + bonusDefense;
        maxMana = baseMana + bonusMana;
        
        health = Mathf.Min(health, maxHealth);
        defense = Mathf.Min(defense, maxDefense);
        mana = Mathf.Min(mana, maxMana);

        OnStatsChanged?.Invoke();
    }
}