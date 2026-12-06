using System;
using UnityEngine;

public class InventoryPresenter:IInventoryPresenter,IDisposable
{
    private readonly Inventory _inventory;
    private readonly InventoryView _inventoryView;
    private readonly int _capacity;

    public InventoryPresenter(InventoryData inventoryData,InventoryView inventoryView)
    {
        if(inventoryData == null)
        {
            Debug.LogError("[ERR] -- Inventory Data is null!");
            return;
        }
        if(inventoryView == null)
        {
            Debug.LogError("[ERR] -- InventoryView is null!");
            return;
        }

        _capacity = inventoryData.Capacity;
        _inventory = new Inventory(_capacity);
        _inventoryView = inventoryView;
    }
    public void Initialize()
    {
        _inventoryView.Initialize(_capacity);
        _inventory.OnInventoryChanged += RefreshInventoryView;

        _inventory.Initialize();
    }
    public void Dispose()
    {
        _inventory.OnInventoryChanged -= RefreshInventoryView;
    }


    public bool TryAddItem(ItemData item) => _inventory.TryAddItem(item);
    public bool TryRemoveItem(string itemId) => _inventory.TryRemoveItem(itemId);

    private void RefreshInventoryView(IReadOnlyInventorySlot[] slots) => _inventoryView.RefreshSlots(slots);
}
