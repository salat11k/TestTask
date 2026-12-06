using System;
using UnityEngine;

[Serializable]
public class InventorySlot:IReadOnlyInventorySlot
{
    public ItemData ItemData { get; private set; }

    public bool IsEmpty => ItemData == null;

    public void Set(ItemData itemData) => ItemData = itemData;
    public void Remove() => ItemData = null;
}
