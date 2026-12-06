using UnityEngine;

[RequireComponent(typeof(CanvasGroupControlller))]
public class InventoryView : MonoBehaviour
{
    [SerializeField] private InventorySlotView _inventorySlotViewPrefab;
    [SerializeField] private Transform _slotsRoot;

    private InventorySlotView[] _inventorySlotViews;
    private bool _isInitialized;

    public void Initialize(int capacity)
    {
        if (_isInitialized) return;

        _inventorySlotViews = new InventorySlotView[capacity];

        for (int i = 0; i < _inventorySlotViews.Length;i++)
        {
            _inventorySlotViews[i] = Instantiate(_inventorySlotViewPrefab, _slotsRoot);
            _inventorySlotViews[i].ClearSlot();
        }

        _isInitialized = true;
    }

    public void RefreshSlots(IReadOnlyInventorySlot[] invenotorySlots)
    {
        if(!_isInitialized) return;

        for(int i = 0;i < _inventorySlotViews.Length;i++)
        {
            _inventorySlotViews[i].SetSlotItem(invenotorySlots[i].ItemData?.ObjectSprite);
        }
    }
}
