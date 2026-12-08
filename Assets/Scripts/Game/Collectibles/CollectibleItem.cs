using UnityEngine;

public class CollectibleItem: Collectible
{
    [Header("Item Data")] 
    [SerializeField] public InventoryItemSO item;
    [SerializeField] private ItemGameEvent itemCollectedEvent;

    protected override void RaiseCollectEvent()
    {
        itemCollectedEvent.Raise(item);
    }
}
