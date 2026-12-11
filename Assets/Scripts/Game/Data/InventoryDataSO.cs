using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InventoryDataSO", menuName = "Player Data/Inventory")]
public class InventoryDataSO : ScriptableObject
{
    [SerializeField] private List<InventoryItemSO> items = new List<InventoryItemSO>();

    public IReadOnlyList<InventoryItemSO> Items => items;
    public event Action OnInventoryChanged;

    public void ClearInventory()
    {
        //items.Clear();
        OnInventoryChanged?.Invoke();
    }

    public void AddItem(InventoryItemSO item)
    {
        if (item == null) return;
        items.Add(item);
        OnInventoryChanged?.Invoke();
    }

    public bool RemoveItem(InventoryItemSO item)
    {
        if (item == null) return false;
        bool removed = items.Remove(item);
        if (removed)
        {
            OnInventoryChanged?.Invoke();
        }
        return removed;
    }
}