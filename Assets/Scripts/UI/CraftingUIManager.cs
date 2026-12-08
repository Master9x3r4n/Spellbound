using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUIManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private InventoryDataSO inventoryData;
    [SerializeField] private RecipeList recipeList;

    [Header("Slots")]
    [SerializeField] private List<GameObject> craftingSlots = new List<GameObject>();
    [SerializeField] private GameObject outputSlot;

    [Header("Crafting Preview")]
    [SerializeField] private GameObject previewArea;
    [SerializeField] private List<Image> previewLayers = new List<Image>();

    private readonly List<SlotArea> _inputSlotAreas = new List<SlotArea>();
    private SlotArea _outputSlotArea;
    private bool _slotsResolved;
    private bool _suppressUpdates;

    private void Awake()
    {
        ResolveSlots();
        EnsurePreviewLayers();
    }

    private void OnEnable()
    {
        ResolveSlots();
        EnsurePreviewLayers();
        BindSlotEvents();
        RefreshCraftingState();
    }

    private void OnDisable()
    {
        UnbindSlotEvents();
        ReturnInputsAndClearOutput();
    }

    private void ResolveSlots()
    {
        if (_slotsResolved) return;

        _inputSlotAreas.Clear();
        foreach (GameObject slotObj in craftingSlots)
        {
            if (slotObj == null) continue;
            SlotArea slotArea = slotObj.GetComponentInChildren<SlotArea>(true);
            if (slotArea != null)
            {
                slotArea.Configure(SlotFilterMode.Any);
                _inputSlotAreas.Add(slotArea);
            }
            else
            {
                Debug.LogWarning($"No SlotArea found on or under {slotObj.name}", slotObj);
            }
        }

        if (outputSlot != null)
        {
            _outputSlotArea = outputSlot.GetComponentInChildren<SlotArea>(true);
            if (_outputSlotArea != null)
                _outputSlotArea.Configure(SlotFilterMode.CraftingOutput);
            else
                Debug.LogWarning($"No SlotArea found on or under {outputSlot.name}", outputSlot);
        }

        _slotsResolved = true;
    }

    private void EnsurePreviewLayers()
    {
        if (previewArea == null) return;

        if (previewLayers.Count == 0)
        {
            for (int i = 0; i < previewArea.transform.childCount; i++)
            {
                Image childImage = previewArea.transform.GetChild(i).GetComponent<Image>();
                if (childImage != null)
                {
                    childImage.raycastTarget = false;
                    previewLayers.Add(childImage);
                }
            }
        }

        while (previewLayers.Count < 3)
        {
            GameObject layerObj = new GameObject($"PreviewLayer_{previewLayers.Count + 1}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            layerObj.transform.SetParent(previewArea.transform, false);

            RectTransform rect = layerObj.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image img = layerObj.GetComponent<Image>();
            img.raycastTarget = false;
            img.preserveAspect = true;
            img.enabled = false;
            previewLayers.Add(img);
        }
    }

    private void BindSlotEvents()
    {
        foreach (SlotArea inputSlot in _inputSlotAreas)
        {
            inputSlot.OnSlotChanged += HandleInputSlotChanged;
        }
    }

    private void UnbindSlotEvents()
    {
        foreach (SlotArea inputSlot in _inputSlotAreas)
        {
            inputSlot.OnSlotChanged -= HandleInputSlotChanged;
        }
    }

    private void HandleInputSlotChanged(SlotArea _)
    {
        if (_suppressUpdates) return;
        RefreshCraftingState();
    }

    public void RefreshCraftingState()
    {
        List<InventoryItemSO> currentInputs = new List<InventoryItemSO>(_inputSlotAreas.Count);
        foreach (SlotArea slot in _inputSlotAreas)
        {
            currentInputs.Add(slot.CurrentItem);
        }

        UpdatePreviewLayers(currentInputs);

        CraftingRecipe match = recipeList != null ? recipeList.FindMatch(currentInputs) : null;
        if (_outputSlotArea != null)
        {
            _outputSlotArea.SetItem(match != null ? match.Output : null, notify: false);
        }
    }

    private void UpdatePreviewLayers(List<InventoryItemSO> currentInputs)
    {
        List<InventoryItemSO> previewItems = new List<InventoryItemSO>();
        foreach (InventoryItemSO item in currentInputs)
        {
            if (item != null && item.craftingPreviewSprite != null)
                previewItems.Add(item);
        }

        previewItems.Sort((a, b) => ((int)a.itemType).CompareTo((int)b.itemType));

        for (int i = 0; i < previewLayers.Count; i++)
        {
            Image layer = previewLayers[i];
            if (layer == null) continue;

            if (i < previewItems.Count)
            {
                layer.sprite = previewItems[i].craftingPreviewSprite;
                layer.enabled = true;
            }
            else
            {
                layer.sprite = null;
                layer.enabled = false;
            }
        }
    }

    public void ConsumeInputsAndClearOutput()
    {
        _suppressUpdates = true;

        foreach (SlotArea inputSlot in _inputSlotAreas)
        {
            inputSlot.SetItem(null, notify: false);
        }

        if (_outputSlotArea != null)
            _outputSlotArea.SetItem(null, notify: false);

        _suppressUpdates = false;
        RefreshCraftingState();
    }

    private void ReturnInputsAndClearOutput()
    {
        _suppressUpdates = true;

        foreach (SlotArea inputSlot in _inputSlotAreas)
        {
            if (inputSlot.CurrentItem != null)
            {
                if (inventoryData != null)
                    inventoryData.AddItem(inputSlot.CurrentItem);
                else
                    Debug.LogWarning("CraftingUIManager: Inventory Data is not assigned! Items in crafting slots could not be returned.", this);

                inputSlot.SetItem(null, notify: false);
            }
        }

        if (_outputSlotArea != null)
            _outputSlotArea.SetItem(null, notify: false);

        _suppressUpdates = false;
        UpdatePreviewLayers(new List<InventoryItemSO>());
    }
}