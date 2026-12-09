using UnityEngine;
using UnityEngine.UI;

public class CollectibleItem : Collectible
{
    [Header("Item Data")] 
    [SerializeField] public InventoryItemSO item;
    [SerializeField] private ItemGameEvent itemCollectedEvent;

    [Header("Visuals")]
    [SerializeField] private Image iconRenderer1;
    [SerializeField] private Image iconRenderer2;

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
        iconRenderer1.sprite = item.itemIcon;
        iconRenderer2.sprite = item.itemIcon;
    }

    protected override void RaiseCollectEvent()
    {
        itemCollectedEvent.Raise(item);
    }
}