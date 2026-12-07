using System;
using UnityEngine;
using Zenject;

public class InspectionSystemPresenter:IInspectionSystemPresenter,IDisposable,ITickable,IInitializable
{
    private readonly InspectionSystemView _view;
    private readonly InspectionSystem _inspectionSystem;
    private readonly IInventoryPresenter _inventoryPresenter;
    private readonly IInput _input;

    private InventoryItemComponent _currentInspectedItem;

    public InspectionSystemPresenter(IInput input,IInventoryPresenter inventoryPresenter,InspectionSystemData config,InspectionSystemView view)
    {
        _inventoryPresenter = inventoryPresenter;
        _input = input;

        _inspectionSystem = new(config, Camera.main.transform);
        _view = view;
    }

    public void PickUpItem(InventoryItemComponent item)
    {
        _inspectionSystem.StartInspect(item);
        _currentInspectedItem = item;
        _view.Enable();
        _input.DisablePlayerInput();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void Initialize()
    {
        _view.Disable();
        _input.OnLeaveItem += LeaveItem;
        _input.OnPickUpItem += AddItemToInventory;
    }
    public void Tick()
    {
        if (_input == null) return;
        _inspectionSystem.HandleObjectRotation(_input.InspectionDelta);
    }
    public void Dispose()
    {
        _inspectionSystem.Dispose();

        _input.OnLeaveItem -= LeaveItem;
        _input.OnPickUpItem -= AddItemToInventory;
    }

    private void LeaveItem()
    {
        if (_currentInspectedItem == null) return;

        _inspectionSystem.StopInspecting();
        _currentInspectedItem = null;
        _view.Disable();
        _input.EnablePlayerInput();
    }
    private void AddItemToInventory()
    {
        if (_currentInspectedItem == null) return;

        if(_inventoryPresenter.TryAddItem(_currentInspectedItem.ItemData))
        {
            _inspectionSystem.OnItemPickedUp();
            GameObject.Destroy(_currentInspectedItem.gameObject);
        }

        _currentInspectedItem = null;

        _view.Disable();
        _input.EnablePlayerInput();
    }
}
