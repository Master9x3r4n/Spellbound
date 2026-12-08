using UnityEngine;

public class PlayerStatsSO: EntityStatsSO
{
    [Header("Base Stats")]
    [SerializeField] private int baseHealth;
    [SerializeField] private int baseDefense;
    [SerializeField] private int baseMana;
    
    [Header("Max Stats")]
    [SerializeField] private int maxHealth;
    [SerializeField] private int maxDefense;
    [SerializeField] private int maxMana;

    private int _health;
    private int _defense;
    private int _mana;
    
    public void ResetHealth()
    {
        maxHealth = baseHealth;
        _health = maxHealth;
    }

    public void ResetDefense()
    {
        maxDefense = baseDefense;
        _defense = maxDefense;
    }

    public void ResetMana()
    {
        maxMana = baseMana;
        _mana = maxMana;
    }
}
