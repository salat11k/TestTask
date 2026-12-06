using UnityEngine;
using Zenject;

public interface IInventoryPresenter:IInitializable
{
    bool TryAddItem(ItemData item);
    bool TryRemoveItem(string itemId);
}
