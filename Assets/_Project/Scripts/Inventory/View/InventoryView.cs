using ModestTree;
using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroupControlller))]
public class InventoryView : MonoBehaviour
{
    [SerializeField] private InventorySlotView _inventorySlotViewPrefab;
    [SerializeField] private Transform _slotsRoot;
    [SerializeField] private TMP_Text _descriptionText;

    private InventorySlotView[] _inventorySlotViews;
    private bool _isInitialized;

    public event Action<int> OnSlotViewClicked;

    private void OnDestroy()
    {
        for (int i = 0; i < _inventorySlotViews.Length; i++)
        {
            _inventorySlotViews[i].OnClick -= OnSlotClicked;
        }
    }

    public void Initialize(int capacity)
    {
        if (_isInitialized) return;

        _inventorySlotViews = new InventorySlotView[capacity];

        for (int i = 0; i < _inventorySlotViews.Length;i++)
        {
            _inventorySlotViews[i] = Instantiate(_inventorySlotViewPrefab, _slotsRoot);
            _inventorySlotViews[i].ClearSlot();
            _inventorySlotViews[i].OnClick += OnSlotClicked;
        }

        _isInitialized = true;
        _descriptionText.text = string.Empty;
    }

    public void RefreshSlots(IReadOnlyInventorySlot[] invenotorySlots)
    {
        if(!_isInitialized) return;

        for(int i = 0;i < _inventorySlotViews.Length;i++)
        {
            _inventorySlotViews[i].SetSlotItem(invenotorySlots[i].ItemData?.ObjectSprite);
        }
    }
    public void UpdateDescription(string description) => _descriptionText.text = description;

    private void OnSlotClicked(InventorySlotView slotView)
    {
        int index = _inventorySlotViews.IndexOf(slotView);
        OnSlotViewClicked?.Invoke(index);
    }
}
