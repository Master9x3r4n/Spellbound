using UnityEngine;

public class CollectibleItem : Collectible
{
    [Header("Item Data")] 
    [SerializeField] public InventoryItemSO item;
    [SerializeField] private ItemGameEvent itemCollectedEvent;

    [Header("Visuals")]
    [SerializeField] private SpriteRenderer iconRenderer;

    private void Awake()
    {
        UpdateVisual();
    }
    
    public void SetItem(InventoryItemSO newItem)
    {
        item = newItem;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        iconRenderer.sprite = item.itemIcon;
    }

    protected override void RaiseCollectEvent()
    {
        itemCollectedEvent.Raise(item);
    }
}