using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InventoryDataSO", menuName = "Inventory")]
public class InventoryDataSO : ScriptableObject
{
    [SerializeField] private List<InventoryItemSO> items = new List<InventoryItemSO>();

    public void ClearInventory()
    {
        items.Clear();
    }

    public void AddItem(InventoryItemSO item)
    {
        items.Add(item);
    }
}
