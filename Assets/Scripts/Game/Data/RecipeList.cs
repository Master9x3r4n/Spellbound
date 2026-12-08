using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RecipeList", menuName = "Crafting/Recipe List")]
public class RecipeList : ScriptableObject
{
    [SerializeField] private List<CraftingRecipe> recipes = new List<CraftingRecipe>();

    public IReadOnlyList<CraftingRecipe> Recipes => recipes;

    public CraftingRecipe FindMatch(IReadOnlyList<InventoryItemSO> inputItems)
    {
        if (recipes == null) return null;

        foreach (CraftingRecipe recipe in recipes)
        {
            if (recipe != null && recipe.Matches(inputItems))
                return recipe;
        }

        return null;
    }
}