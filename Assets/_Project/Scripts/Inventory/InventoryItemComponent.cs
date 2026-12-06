using UnityEngine;
using Zenject;

public class InventoryItemComponent : MonoBehaviour
{
    [SerializeField] private ItemData _itemData;
    private IInventoryPresenter _presenter;

    [Inject]
    private void Construct(IInventoryPresenter presenter) => _presenter = presenter;
    private void Start()
    {
        if(_itemData == null)
        {
            Debug.LogError($"[ERR][{nameof(gameObject)}] --- Item Data is null!");
            return;
        }
    }

    public void PickUp()
    {
        if (_presenter.TryAddItem(_itemData))
            Destroy(gameObject);
    }
}
