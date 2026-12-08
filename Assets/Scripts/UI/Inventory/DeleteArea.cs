using UnityEngine;
using UnityEngine.EventSystems;

public class DeleteArea : MonoBehaviour, IDropHandler
{
    private InventoryInteractionManager _interactionManager;

    private void Awake()
    {
        _interactionManager = GetComponentInParent<InventoryInteractionManager>(true);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (_interactionManager == null)
            _interactionManager = GetComponentInParent<InventoryInteractionManager>(true);

        _interactionManager?.HandleDropOnDelete(eventData);
    }
}