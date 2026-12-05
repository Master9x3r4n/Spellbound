using UnityEngine;

public class PlayerStatsSO: EntityStatsSO
{
    [SerializeField] private int maxMana;
    [SerializeField] private int mana;
    
    public int MaxMana { get => maxMana; private set => maxMana = value; }
    public int Mana { get => mana; set => mana = value; }
}
