using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUIManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private InventoryDataSO inventoryData;
    [SerializeField] private InventoryGroupingMode groupingMode = InventoryGroupingMode.LoadoutScheme;
    [SerializeField] private bool showEmptyGroups = true;

    [Header("UI References")]
    [SerializeField] private GameObject contentArea;
    [SerializeField] private GameObject itemGroupPrefab;
    [SerializeField] private GameObject itemPrefab;

    private readonly List<GameObject> _groupInstances = new List<GameObject>();

    private void OnEnable()
    {
        if (inventoryData != null)
            inventoryData.OnInventoryChanged += RefreshDisplay;

        RefreshDisplay();
    }

    private void OnDisable()
    {
        if (inventoryData != null)
            inventoryData.OnInventoryChanged -= RefreshDisplay;
    }

    public void SetGroupingMode(InventoryGroupingMode newMode)
    {
        groupingMode = newMode;
        RefreshDisplay();
    }

    public void SetCraftingGrouping()
    {
        SetGroupingMode(InventoryGroupingMode.CraftingScheme);
    }

    public void SetLoadoutGrouping()
    {
        SetGroupingMode(InventoryGroupingMode.LoadoutScheme);
    }

    public void RefreshDisplay()
    {
        if (!gameObject.activeInHierarchy) return;

        ClearDisplay();

        List<InventoryGroupResult> groups = InventoryGroupingSchemes.GroupItems(
            groupingMode,
            inventoryData.Items,
            showEmptyGroups
        );

        foreach (InventoryGroupResult group in groups)
        {
            if (group.Items.Count == 0) continue;

            GameObject groupInstance = CreateGroup(group.GroupName);
            Transform gridArea = GetGroupGridArea(groupInstance).transform;

            foreach (InventoryItemSO item in group.Items)
            {
                CreateItemSlot(item, gridArea);
            }
        }
    }

    private GameObject CreateGroup(string groupTitle)
    {
        GameObject itemGroupInstance = Instantiate(itemGroupPrefab, contentArea.transform);
        TMP_Text groupName = itemGroupInstance.transform.GetChild(0).GetComponent<TMP_Text>();

        groupName.text = groupTitle;
        _groupInstances.Add(itemGroupInstance);

        return itemGroupInstance;
    }

    private GameObject GetGroupGridArea(GameObject itemGroupInstance)
    {
        return itemGroupInstance.transform.GetChild(1).gameObject;
    }

    private void CreateItemSlot(InventoryItemSO item, Transform parent)
    {
        GameObject itemInstance = Instantiate(itemPrefab, parent);
        Image iconImage = itemInstance.GetComponent<Image>();

        if (iconImage != null)
        {
            iconImage.sprite = item.itemIcon;
        }

        DraggableItem draggable = itemInstance.GetComponent<DraggableItem>();
        if (draggable != null)
        {
            draggable.Initialize(item);
        }
    }

    private void ClearDisplay()
    {
        foreach (GameObject groupInstance in _groupInstances)
        {
            if (groupInstance == null) continue;
            groupInstance.transform.SetParent(null);
            Destroy(groupInstance);
        }

        _groupInstances.Clear();
    }
}