using System;
using System.Collections.Generic;

// yes this whole script is vibed

public enum InventoryGroupingMode
{
    CraftingScheme,
    LoadoutScheme
}

public class InventoryGroupRule
{
    public string GroupName { get; }
    public Func<InventoryItemSO, bool> Condition { get; }
    public List<InventoryGroupRule> SubCategories { get; }

    public InventoryGroupRule(
        string groupName,
        Func<InventoryItemSO, bool> condition,
        List<InventoryGroupRule> subCategories = null)
    {
        GroupName = groupName;
        Condition = condition;
        SubCategories = subCategories;
    }
}

public class InventoryGroupResult
{
    public string GroupName { get; }
    public List<InventoryItemSO> Items { get; }

    public InventoryGroupResult(string groupName, List<InventoryItemSO> items)
    {
        GroupName = groupName;
        Items = items;
    }
}

public static class InventoryGroupingSchemes
{
    private static readonly Dictionary<InventoryGroupingMode, List<InventoryGroupRule>> Schemes = new()
    {
        {
            InventoryGroupingMode.CraftingScheme,
            new List<InventoryGroupRule>
            {
                new InventoryGroupRule(
                    "Raw Materials",
                    item => item.itemType != InventoryItemType.Spell
                ),
                new InventoryGroupRule(
                    "Spells",
                    item => item.itemType == InventoryItemType.Spell
                )
            }
        },
        {
            InventoryGroupingMode.LoadoutScheme,
            new List<InventoryGroupRule>
            {
                new InventoryGroupRule(
                    "Spells",
                    item => item.itemType == InventoryItemType.Spell
                )
            }
        }
    };

    public static List<InventoryGroupResult> GroupItems(
        InventoryGroupingMode mode,
        IReadOnlyList<InventoryItemSO> items,
        bool includeEmptyGroups = true)
    {
        List<InventoryGroupResult> results = new List<InventoryGroupResult>();
        if (!Schemes.TryGetValue(mode, out List<InventoryGroupRule> rules))
        {
            return results;
        }

        List<InventoryItemSO> pool = new List<InventoryItemSO>();
        if (items != null)
        {
            foreach (InventoryItemSO item in items)
            {
                if (item != null) pool.Add(item);
            }
        }

        EvaluateRules(rules, pool, prefix: null, includeEmptyGroups, results);
        return results;
    }

    private static void EvaluateRules(
        List<InventoryGroupRule> rules,
        List<InventoryItemSO> remainingItems,
        string prefix,
        bool includeEmptyGroups,
        List<InventoryGroupResult> results)
    {
        foreach (InventoryGroupRule rule in rules)
        {
            string fullName = string.IsNullOrEmpty(prefix)
                ? rule.GroupName
                : $"{prefix} - {rule.GroupName}";

            List<InventoryItemSO> matched = new List<InventoryItemSO>();

            // First-match-wins at this level: pull matched items out of remainingItems
            for (int i = remainingItems.Count - 1; i >= 0; i--)
            {
                if (rule.Condition(remainingItems[i]))
                {
                    matched.Add(remainingItems[i]);
                    remainingItems.RemoveAt(i);
                }
            }
            matched.Reverse(); // preserve original inventory order

            if (rule.SubCategories != null && rule.SubCategories.Count > 0)
            {
                EvaluateRules(rule.SubCategories, matched, fullName, includeEmptyGroups, results);

                // Optional: if items matched parent but no subcategory
                if (matched.Count > 0)
                {
                    results.Add(new InventoryGroupResult($"{fullName} - Other", matched));
                }
            }
            else if (includeEmptyGroups || matched.Count > 0)
            {
                results.Add(new InventoryGroupResult(fullName, matched));
            }
        }
    }
}