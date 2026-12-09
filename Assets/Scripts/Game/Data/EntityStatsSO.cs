using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "EntityStats", menuName = "Entity/EntityStats")]
public class EntityStatsSO : ScriptableObject
{
    [Header("Stats")]
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private int maxToughness = 10;
    [SerializeField] private List<WeaknessType> weaknesses = new List<WeaknessType>();
    [SerializeField] public bool randomizeWeakness = false;
    
    [Header("Loot")]
    [SerializeField] private DropPoolSO dropPool;
    public DropPoolSO DropPool => dropPool;
    
    public int MaxHealth { get => maxHealth; private set => maxHealth = value; }
    public int MaxToughness { get => maxToughness; private set => maxToughness = value; }
    
    public List<WeaknessType> GetWeaknesses()
    {
        if (randomizeWeakness)
        {
            return RandomizeWeaknesses();
        }
        return new List<WeaknessType>(weaknesses);
    }

    public List<WeaknessType> RandomizeWeaknesses()
    {
        WeaknessType[] allTypes = (WeaknessType[])Enum.GetValues(typeof(WeaknessType));
        List<WeaknessType> pool = new List<WeaknessType>(allTypes);
        int count = Random.Range(0, pool.Count + 1);
        List<WeaknessType> result = new List<WeaknessType>(count);
        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(i, pool.Count);
            result.Add(pool[randomIndex]);
            pool[randomIndex] = pool[i];
        }

        return result;
    }

    public string ListWeaknesses()
    {
        string list =  "";
        foreach (WeaknessType weakness in weaknesses)
        {
            list += weakness.ToString() + ", ";
        }
        return list;
    }
}
