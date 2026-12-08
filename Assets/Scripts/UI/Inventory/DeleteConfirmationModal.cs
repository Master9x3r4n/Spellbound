using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeleteConfirmationModal : MonoBehaviour
{
    [SerializeField] private GameObject modalRoot;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    private Action _onConfirm;
    private Action _onCancel;

    private void Awake()
    {
        if (modalRoot == null)
            modalRoot = gameObject;

        if (confirmButton != null)
            confirmButton.onClick.AddListener(OnConfirmClicked);

        if (cancelButton != null)
            cancelButton.onClick.AddListener(OnCancelClicked);

        Hide();
    }

    private void OnDestroy()
    {
        if (confirmButton != null)
            confirmButton.onClick.RemoveListener(OnConfirmClicked);

        if (cancelButton != null)
            cancelButton.onClick.RemoveListener(OnCancelClicked);
    }

    public void Show(InventoryItemSO item, Action onConfirm, Action onCancel = null)
    {
        _onConfirm = onConfirm;
        _onCancel = onCancel;

        if (messageText != null)
        {
            string nameToDisplay = item != null ? item.itemName : "this item";
            messageText.text = $"Delete {nameToDisplay}?";
        }

        if (modalRoot != null)
        {
            modalRoot.SetActive(true);
            modalRoot.transform.SetAsLastSibling();
        }
    }

    public void OnConfirmClicked()
    {
        Action callback = _onConfirm;
        Hide();
        callback?.Invoke();
    }

    public void OnCancelClicked()
    {
        Action callback = _onCancel;
        Hide();
        callback?.Invoke();
    }

    public void Hide()
    {
        _onConfirm = null;
        _onCancel = null;

        if (modalRoot != null)
            modalRoot.SetActive(false);
    }
}