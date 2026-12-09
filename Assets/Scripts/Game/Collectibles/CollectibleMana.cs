using UnityEngine;

public class CollectibleMana : Collectible
{
    [Header("Item Data")] 
    [SerializeField] private int manaValue = 10;
    [SerializeField] private IntGameEvent manaCollectedEvent;
    
    public void SetManaValue(int value)
    {
        manaValue = value;
    }

    protected override void RaiseCollectEvent()
    {
        if (manaCollectedEvent != null)
        {
            manaCollectedEvent.Raise(manaValue);
        }
    }
}