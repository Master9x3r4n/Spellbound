using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private InventoryItemSO _item;
    private Image _iconImage;
    private Color _defaultColor = Color.white;
    private bool _isDragging;
    private InventoryInteractionManager _interactionManager;

    private void Awake()
    {
        _iconImage = GetComponent<Image>();
        if (_iconImage != null)
            _defaultColor = _iconImage.color;

        ResolveInteractionManager();
    }

    private void OnDisable()
    {
        if (!_isDragging) return;

        _isDragging = false;
        if (_iconImage != null)
            _iconImage.color = _defaultColor;
    }

    private void ResolveInteractionManager()
    {
        if (_interactionManager != null) return;

        _interactionManager = GetComponentInParent<InventoryInteractionManager>(true);
        if (_interactionManager == null)
            _interactionManager = FindFirstObjectByType<InventoryInteractionManager>(FindObjectsInactive.Include);
    }

    public void Initialize(InventoryItemSO item)
    {
        _item = item;
        ResolveInteractionManager();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging || eventData.button != PointerEventData.InputButton.Left) return;
        if (_item == null) return;

        ResolveInteractionManager();
        _interactionManager?.SelectItem(_item);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || _item == null) return;

        ResolveInteractionManager();
        _isDragging = true;

        if (_iconImage != null)
            _iconImage.color = new Color(_defaultColor.r, _defaultColor.g, _defaultColor.b, 0.5f);

        _interactionManager?.BeginDragFromInventory(_item, eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_isDragging) return;
        _interactionManager?.UpdateDrag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_isDragging) return;

        _isDragging = false;

        if (_iconImage != null)
            _iconImage.color = _defaultColor;

        _interactionManager?.EndDrag(eventData);
    }
}