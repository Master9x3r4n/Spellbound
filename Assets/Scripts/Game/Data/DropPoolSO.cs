using System.Collections.Generic;
using UnityEngine;

public enum DropType
{
    Item,
    Mana
}

[System.Serializable]
public struct DropEntry
{
    public DropType type;
    public InventoryItemSO item;
    public int manaAmount;
}

[CreateAssetMenu(fileName = "NewDropPool", menuName = "Entity/Drop Pool")]
public class DropPoolSO : ScriptableObject
{
    [Header("Base Pickups (Generic Prefabs)")]
    [SerializeField] private CollectibleItem genericItemPickupPrefab;
    [SerializeField] private CollectibleMana genericManaPickupPrefab;

    [Header("Rarity Tiers")]
    [SerializeField] private List<DropEntry> guaranteedDrops = new List<DropEntry>();
    [SerializeField] private List<DropEntry> commonDrops = new List<DropEntry>();
    [SerializeField] private List<DropEntry> uncommonDrops = new List<DropEntry>();
    [SerializeField] private List<DropEntry> rareDrops = new List<DropEntry>();

    [Header("Spawning Settings")]
    [SerializeField] private float spreadRadius = 1.2f;
    
    private float commonChance = 50f;
    private float uncommonChance = 25f;
    private float rareChance = 12.5f;

    public void SpawnDrops(Vector3 origin)
    {
        // 1. Guaranteed Tier (100%)
        if (guaranteedDrops != null)
        {
            foreach (DropEntry entry in guaranteedDrops)
            {
                SpawnEntry(entry, origin);
            }
        }

        // 2. Common Tier (50%)
        TryRollTier(commonDrops, commonChance, origin);

        // 3. Uncommon Tier (25%)
        TryRollTier(uncommonDrops, uncommonChance, origin);

        // 4. Rare Tier (12.5%)
        TryRollTier(rareDrops, rareChance, origin);
    }

    private void TryRollTier(List<DropEntry> pool, float chancePercent, Vector3 origin)
    {
        if (pool == null || pool.Count == 0) return;

        float roll = Random.Range(0f, 100f);
        if (roll > chancePercent) return;
        
        int randomIndex = Random.Range(0, pool.Count);
        DropEntry chosen = pool[randomIndex];

        SpawnEntry(chosen, origin);
    }

    private void SpawnEntry(DropEntry entry, Vector3 origin)
    {
        Vector2 randomOffset = Random.insideUnitCircle * spreadRadius;
        Vector3 spawnPos = origin + new Vector3(randomOffset.x, 0.2f, randomOffset.y);

        if (entry.type == DropType.Item)
        {
            if (genericItemPickupPrefab == null || entry.item == null) return;

            CollectibleItem pickup = Instantiate(genericItemPickupPrefab, spawnPos, Quaternion.identity);
            pickup.SetItem(entry.item);
        }
        else if (entry.type == DropType.Mana)
        {
            if (genericManaPickupPrefab == null || entry.manaAmount <= 0) return;

            CollectibleMana pickup = Instantiate(genericManaPickupPrefab, spawnPos, Quaternion.identity);
            pickup.SetManaValue(entry.manaAmount);
        }
    }
}