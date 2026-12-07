using UnityEngine;
using Zenject;

public class InventoryItemComponent : MonoBehaviour
{
    [field:SerializeField] public ItemData ItemData { get; private set; }
    private IInspectionSystemPresenter _presenter;

    [Inject]
    private void Construct(IInspectionSystemPresenter presenter) => _presenter = presenter;
    private void Start()
    {
        if(ItemData == null)
        {
            Debug.LogError($"[ERR][{nameof(gameObject)}] --- Item Data is null!");
            enabled = false;
            return;
        }
    }

    public void PickUp() => _presenter.PickUpItem(this);
}
