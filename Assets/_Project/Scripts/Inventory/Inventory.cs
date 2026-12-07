using System;
using System.Linq;
using UnityEngine;

public class Inventory
{
    private InventorySlot[] _inventorySlots;

    public event Action<IReadOnlyInventorySlot[]> OnInventoryChanged;

    public Inventory(int capacity)
    {
        _inventorySlots = new InventorySlot[capacity];
    }

    public void Initialize()
    {
        for (int i = 0; i < _inventorySlots.Length; i++)
        {
            _inventorySlots[i] = new();
        }

        OnInventoryChanged?.Invoke(_inventorySlots);
    }
    public bool TryAddItem(ItemData itemData)
    {
        if (itemData == null) return false;

        if(HasEmptySlot())
        {
            var emptySlot = _inventorySlots.First(x => x.IsEmpty);
            emptySlot.Set(itemData);

            OnInventoryChanged?.Invoke(_inventorySlots);

            return true;
        }

        return false;
    }
    public bool TryRemoveItem(string id)
    {
        if (TryGetItemById(id, out InventorySlot slot))
        {
            slot.Remove();
            OnInventoryChanged?.Invoke(_inventorySlots);

            return true;
        }
        else
            return false;
    }

    public string GetDescription(int id)
    {
        if (id < _inventorySlots.Length)
            return _inventorySlots[id].ItemData?.Description;
        else
            return string.Empty;
    }

    private bool HasEmptySlot() => _inventorySlots.Any(x => x.IsEmpty);
    private bool TryGetItemById(string id, out InventorySlot itemSlot)
    {
        var inventorySlot = _inventorySlots.FirstOrDefault(x => !x.IsEmpty && x.ItemData.ID == id);

        if(inventorySlot == null)
        {
            itemSlot = null;
            return false;
        }
        else
        {
            itemSlot = inventorySlot;
            return true;
        }
    }
}
