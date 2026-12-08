using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CraftingRecipe", menuName = "Crafting/Recipe Item")]
public class CraftingRecipe : ScriptableObject
{
    [SerializeField] private List<InventoryItemSO> ingredients = new List<InventoryItemSO>(3);
    [SerializeField] private InventoryItemSO output;

    public IReadOnlyList<InventoryItemSO> Ingredients => ingredients;
    public InventoryItemSO Output => output;

    public bool Matches(IReadOnlyList<InventoryItemSO> inputItems)
    {
        if (output == null || ingredients == null || inputItems == null)
            return false;

        Dictionary<InventoryItemSO, int> requiredCounts = new Dictionary<InventoryItemSO, int>();
        int requiredTotal = 0;

        foreach (InventoryItemSO ingredient in ingredients)
        {
            if (ingredient == null) continue;
            requiredTotal++;
            requiredCounts.TryGetValue(ingredient, out int count);
            requiredCounts[ingredient] = count + 1;
        }

        if (requiredTotal == 0) return false;

        int inputTotal = 0;
        foreach (InventoryItemSO input in inputItems)
        {
            if (input == null) continue;
            inputTotal++;

            if (!requiredCounts.TryGetValue(input, out int remaining) || remaining <= 0)
                return false;

            requiredCounts[input] = remaining - 1;
        }

        return inputTotal == requiredTotal;
    }
}