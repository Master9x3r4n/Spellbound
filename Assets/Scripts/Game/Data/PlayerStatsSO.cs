using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatsSO", menuName = "Player Data/Stats")]
public class PlayerStatsSO: ScriptableObject
{
    [Header("Base Stats")]
    [SerializeField] public int baseHealth;
    [SerializeField] public int baseDefense;
    [SerializeField] public int baseMana;
    
    public int maxHealth { private set; get; }
    public int maxDefense { private set; get; }
    public int maxMana { private set; get; }

    public int health { private set; get; }
    public int defense { private set; get; }
    public int mana { private set; get; }
    
    public void ResetHealth()
    {
        maxHealth = baseHealth;
        health = maxHealth;
    }

    public void ResetDefense()
    {
        maxDefense = baseDefense;
        defense = maxDefense;
    }

    public void ResetMana()
    {
        maxMana = baseMana;
        mana = maxMana;
    }
}
