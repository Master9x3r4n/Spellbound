using UnityEngine;

[CreateAssetMenu(fileName = "Inventory Item", menuName = "Spells/Craftable Item")]
public class InventoryItemSO: ScriptableObject
{
    [SerializeField] public string itemName;
    [SerializeField] public string description;
    [SerializeField] public InventoryItemType itemType;
}