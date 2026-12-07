using UnityEngine;
using Zenject;

public interface IInventoryPresenter
{
    bool TryAddItem(ItemData item);
    bool TryRemoveItem(string itemId);
}
