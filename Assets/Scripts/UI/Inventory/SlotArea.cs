using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum SlotFilterMode
{
    Any,
    AttackSpell,
    PassiveSpell,
    CraftingOutput
}

[RequireComponent(typeof(Image))]
public class SlotArea : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [SerializeField] private SlotFilterMode filterMode = SlotFilterMode.Any;
    [SerializeField] private bool hideImageWhenEmpty = true;

    private Image _image;
    private Sprite _defaultSprite;
    private Color _defaultColor;
    private bool _initialized;
    private bool _isDragging;
    private InventoryInteractionManager _interactionManager;

    public InventoryItemSO CurrentItem { get; private set; }
    public bool IsEmpty => CurrentItem == null;
    public bool IsOutputSlot => filterMode == SlotFilterMode.CraftingOutput;
    public event Action<SlotArea> OnSlotChanged;

    private void Awake()
    {
        EnsureInitialized();
        RefreshVisual();
    }

    private void OnDisable()
    {
        if (!_isDragging) return;

        _isDragging = false;
        RefreshVisual();
    }

    private void EnsureInitialized()
    {
        if (_initialized) return;

        _image = GetComponent<Image>();
        _defaultSprite = _image.sprite;
        _defaultColor = _image.color;
        ResolveInteractionManager();
        _initialized = true;
    }

    private void ResolveInteractionManager()
    {
        if (_interactionManager != null) return;

        _interactionManager = GetComponentInParent<InventoryInteractionManager>(true);
        if (_interactionManager == null)
            _interactionManager = FindFirstObjectByType<InventoryInteractionManager>(FindObjectsInactive.Include);
    }

    public void Configure(SlotFilterMode mode)
    {
        EnsureInitialized();
        filterMode = mode;
    }

    public bool CanAccept(InventoryItemSO item)
    {
        if (item == null || IsOutputSlot) return false;

        switch (filterMode)
        {
            case SlotFilterMode.Any:
                return true;

            case SlotFilterMode.AttackSpell:
                return item is AttackSpell || (item is SpellItemSO attackSpell && attackSpell.spellType == SpellType.Attack);

            case SlotFilterMode.PassiveSpell:
                return item is PassiveSpell || (item is SpellItemSO passiveSpell && passiveSpell.spellType == SpellType.Passive);

            default:
                return false;
        }
    }

    public void SetItem(InventoryItemSO item, bool notify = true)
    {
        EnsureInitialized();
        CurrentItem = item;
        RefreshVisual();

        if (notify)
            OnSlotChanged?.Invoke(this);
    }

    public void RefreshVisual()
    {
        EnsureInitialized();

        if (CurrentItem != null)
        {
            _image.enabled = true;
            _image.sprite = CurrentItem.itemIcon;
            _image.color = Color.white;
        }
        else if (hideImageWhenEmpty)
        {
            _image.sprite = null;
            _image.color = new Color(_defaultColor.r, _defaultColor.g, _defaultColor.b, 0f);
        }
        else
        {
            _image.sprite = _defaultSprite;
            _image.color = _defaultColor;
        }

        if (_isDragging && CurrentItem != null)
        {
            Color c = _image.color;
            _image.color = new Color(c.r, c.g, c.b, 0.5f);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging || eventData.button != PointerEventData.InputButton.Left) return;
        if (CurrentItem == null) return;

        EnsureInitialized();
        ResolveInteractionManager();
        _interactionManager?.SelectItem(CurrentItem);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || CurrentItem == null) return;

        EnsureInitialized();
        ResolveInteractionManager();
        _isDragging = true;
        RefreshVisual();
        _interactionManager?.BeginDragFromSlot(this, CurrentItem, eventData);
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
        _interactionManager?.EndDrag(eventData);
        RefreshVisual();
    }

    public void OnDrop(PointerEventData eventData)
    {
        EnsureInitialized();
        ResolveInteractionManager();
        _interactionManager?.HandleDropOnSlot(this, eventData);
    }
}