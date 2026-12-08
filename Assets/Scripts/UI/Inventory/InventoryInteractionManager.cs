using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum DragSourceType
{
    None,
    Inventory,
    Slot,
    CraftingOutput
}

public class InventoryInteractionManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private InventoryDataSO inventoryData;

    [Header("Selected Item Info")]
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemDescText;

    [Header("Drag Ghost")]
    [SerializeField] private Canvas rootCanvas;
    [SerializeField] private Image dragGhostImage;
    [SerializeField] private Vector2 dragGhostSize = new Vector2(80f, 80f);

    [Header("Delete Confirmation")]
    [SerializeField] private DeleteConfirmationModal deleteConfirmationModal;

    [Header("References")]
    [SerializeField] private CraftingUIManager craftingUIManager;

    private DragSourceType _dragSourceType = DragSourceType.None;
    private InventoryItemSO _draggedItem;
    private SlotArea _sourceSlot;
    private bool _dropHandled;
    private InventoryItemSO _selectedItem;

    public bool IsDragging => _draggedItem != null;

    private void Awake()
    {
        if (rootCanvas == null)
            rootCanvas = GetComponentInParent<Canvas>();

        if (craftingUIManager == null)
            craftingUIManager = GetComponentInChildren<CraftingUIManager>(true);

        EnsureDragGhostExists();
        HideDragGhost();
    }

    private void OnEnable()
    {
        ClearSelection();
    }

    private void OnDisable()
    {
        CancelActiveDrag();
        if (deleteConfirmationModal != null)
            deleteConfirmationModal.Hide();
    }

    public void SelectItem(InventoryItemSO item)
    {
        _selectedItem = item;

        if (item == null)
        {
            ClearSelection();
            return;
        }

        if (itemNameText != null)
            itemNameText.text = item.itemName;

        if (itemDescText != null)
            itemDescText.text = item.description;
    }

    public void ClearSelection()
    {
        _selectedItem = null;

        if (itemNameText != null)
            itemNameText.text = string.Empty;

        if (itemDescText != null)
            itemDescText.text = string.Empty;
    }

    public void BeginDragFromInventory(InventoryItemSO item, PointerEventData eventData)
    {
        BeginDrag(DragSourceType.Inventory, item, null, eventData);
    }

    public void BeginDragFromSlot(SlotArea slot, InventoryItemSO item, PointerEventData eventData)
    {
        DragSourceType sourceType = slot != null && slot.IsOutputSlot
            ? DragSourceType.CraftingOutput
            : DragSourceType.Slot;

        BeginDrag(sourceType, item, slot, eventData);
    }

    private void BeginDrag(DragSourceType sourceType, InventoryItemSO item, SlotArea sourceSlot, PointerEventData eventData)
    {
        if (item == null) return;

        _dragSourceType = sourceType;
        _draggedItem = item;
        _sourceSlot = sourceSlot;
        _dropHandled = false;

        ShowDragGhost(item.itemIcon, eventData);
    }

    public void UpdateDrag(PointerEventData eventData)
    {
        if (!IsDragging || eventData == null) return;
        UpdateDragGhostPosition(eventData);
    }

    public void HandleDropOnSlot(SlotArea targetSlot, PointerEventData eventData)
    {
        if (!IsDragging || targetSlot == null) return;

        if (targetSlot == _sourceSlot)
        {
            _dropHandled = true;
            HideDragGhost();
            ClearDragState();
            return;
        }

        if (!targetSlot.CanAccept(_draggedItem))
        {
            return;
        }

        DragSourceType sourceType = _dragSourceType;
        InventoryItemSO itemToPlace = _draggedItem;
        SlotArea sourceSlot = _sourceSlot;
        InventoryItemSO displacedItem = targetSlot.CurrentItem;

        if (sourceType == DragSourceType.Slot && displacedItem != null && (sourceSlot == null || !sourceSlot.CanAccept(displacedItem)))
        {
            return;
        }

        _dropHandled = true;
        HideDragGhost();
        ClearDragState();

        switch (sourceType)
        {
            case DragSourceType.Inventory:
            {
                targetSlot.SetItem(itemToPlace);

                if (inventoryData != null)
                {
                    inventoryData.RemoveItem(itemToPlace);
                    if (displacedItem != null)
                        inventoryData.AddItem(displacedItem);
                }
                break;
            }

            case DragSourceType.Slot:
            {
                if (displacedItem == null)
                {
                    sourceSlot.SetItem(null);
                    targetSlot.SetItem(itemToPlace);
                }
                else
                {
                    sourceSlot.SetItem(displacedItem);
                    targetSlot.SetItem(itemToPlace);
                }
                break;
            }

            case DragSourceType.CraftingOutput:
            {
                if (craftingUIManager != null)
                    craftingUIManager.ConsumeInputsAndClearOutput();

                if (displacedItem != null && inventoryData != null)
                    inventoryData.AddItem(displacedItem);

                targetSlot.SetItem(itemToPlace);
                break;
            }
        }
    }

    public void HandleDropOnDelete(PointerEventData eventData)
    {
        if (!IsDragging) return;

        DragSourceType pendingSource = _dragSourceType;
        InventoryItemSO pendingItem = _draggedItem;
        SlotArea pendingSlot = _sourceSlot;

        _dropHandled = true;
        HideDragGhost();
        ClearDragState();

        void ExecuteDelete()
        {
            switch (pendingSource)
            {
                case DragSourceType.Inventory:
                    if (inventoryData != null)
                        inventoryData.RemoveItem(pendingItem);
                    break;

                case DragSourceType.Slot:
                    if (pendingSlot != null)
                        pendingSlot.SetItem(null);
                    break;

                case DragSourceType.CraftingOutput:
                    if (craftingUIManager != null)
                        craftingUIManager.ConsumeInputsAndClearOutput();
                    break;
            }

            if (_selectedItem == pendingItem)
                ClearSelection();
        }

        if (deleteConfirmationModal != null)
        {
            deleteConfirmationModal.Show(pendingItem, ExecuteDelete);
        }
        else
        {
            Debug.LogWarning("DeleteConfirmationModal is not assigned on InventoryInteractionManager. Deleting immediately.", this);
            ExecuteDelete();
        }
    }

    public void EndDrag(PointerEventData eventData)
    {
        if (!IsDragging) return;

        HideDragGhost();

        if (!_dropHandled)
        {
            switch (_dragSourceType)
            {
                case DragSourceType.Inventory:
                    break;

                case DragSourceType.Slot:
                    if (_sourceSlot != null)
                        _sourceSlot.SetItem(null);
                    if (inventoryData != null)
                        inventoryData.AddItem(_draggedItem);
                    break;

                case DragSourceType.CraftingOutput:
                    if (craftingUIManager != null)
                        craftingUIManager.ConsumeInputsAndClearOutput();
                    if (inventoryData != null)
                        inventoryData.AddItem(_draggedItem);
                    break;
            }
        }

        ClearDragState();
    }

    private void CancelActiveDrag()
    {
        HideDragGhost();
        ClearDragState();
    }

    private void ClearDragState()
    {
        _dragSourceType = DragSourceType.None;
        _draggedItem = null;
        _sourceSlot = null;
        _dropHandled = false;
    }

    private void EnsureDragGhostExists()
    {
        if (dragGhostImage != null || rootCanvas == null) return;

        GameObject ghostObj = new GameObject("DragGhost", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        ghostObj.transform.SetParent(rootCanvas.transform, false);

        dragGhostImage = ghostObj.GetComponent<Image>();
        dragGhostImage.raycastTarget = false;
        dragGhostImage.preserveAspect = true;
        dragGhostImage.rectTransform.sizeDelta = dragGhostSize;
    }

    private void ShowDragGhost(Sprite sprite, PointerEventData eventData)
    {
        if (dragGhostImage == null) return;

        dragGhostImage.raycastTarget = false;
        dragGhostImage.sprite = sprite;
        dragGhostImage.enabled = sprite != null;
        dragGhostImage.transform.SetAsLastSibling();
        dragGhostImage.gameObject.SetActive(true);
        UpdateDragGhostPosition(eventData);
    }

    private void HideDragGhost()
    {
        if (dragGhostImage == null) return;
        dragGhostImage.gameObject.SetActive(false);
    }

    private void UpdateDragGhostPosition(PointerEventData eventData)
    {
        if (dragGhostImage == null || rootCanvas == null || eventData == null) return;

        RectTransform canvasRect = rootCanvas.transform as RectTransform;
        if (canvasRect != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint))
        {
            dragGhostImage.rectTransform.localPosition = localPoint;
        }
    }
}