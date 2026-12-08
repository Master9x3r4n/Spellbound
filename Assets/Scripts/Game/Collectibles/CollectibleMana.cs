using UnityEngine;

public class CollectibleMana: Collectible
{
    [Header("Item Data")] 
    [SerializeField] private int manaValue = 0;
    [SerializeField] private IntGameEvent manaCollectedEvent;

    protected override void RaiseCollectEvent()
    {
        manaCollectedEvent.Raise(manaValue);
    }
}
