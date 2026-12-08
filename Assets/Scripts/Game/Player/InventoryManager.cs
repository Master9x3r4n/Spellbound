using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private InventoryDataSO inventoryData;
    [SerializeField] private bool resetInventoryOnStart = true;

    void Start()
    {
        if (resetInventoryOnStart) inventoryData.ClearInventory();
    }

    public void ItemCollected(InventoryItemSO item)
    {
        Debug.Log($"Item collected: {item.name}");
        inventoryData.AddItem(item);
    }
}
