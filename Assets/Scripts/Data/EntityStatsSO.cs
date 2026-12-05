using UnityEngine;

[CreateAssetMenu(fileName = "EntityStats", menuName = "Entity/EntityStats")]
public class EntityStatsSO : ScriptableObject
{
    [SerializeField] private int maxHealth;
    [SerializeField] private int maxToughness;
    [SerializeField] private int health;    
    [SerializeField] private int toughness;

    public int MaxHealth { get => maxHealth; private set => maxHealth = value; }
    public int MaxToughness { get => maxToughness; private set => maxToughness = value; }
    public int Health { get => health; set => health = value; }
    public int Toughness { get => toughness; set => toughness = value; }

    public void ResetStats()
    {
        ResetToughness();
        ResetHealth();
    }
    
    public void ResetHealth()
    {
        health = maxHealth;
    }

    public void ResetToughness()
    {
        toughness = maxToughness;
    }
}
