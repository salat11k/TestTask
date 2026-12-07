using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public sealed class PlayerInput:IInput,IDisposable,IInitializable
{
    private readonly DefaultInput_Map _inputMap;
    private readonly CinemachineInputAxisController _inputAxisController;

    public Vector2 LookDirection => _inputMap != null ? _inputMap.Player.Look.ReadValue<Vector2>() : Vector2.zero;
    public Vector2 MoveDirection => _inputMap != null ? _inputMap.Player.Move.ReadValue<Vector2>() : Vector2.zero;
    public Vector2 InspectionDelta => _inputMap != null ? _inputMap.UI.InspectionDelta.ReadValue<Vector2>() : Vector2.zero;

    public event Action OnInteracted;
    public event Action OnPause;
    public event Action OnInventoryWindow;
    public event Action OnLeaveItem;
    public event Action OnPickUpItem;

    [Inject]
    public PlayerInput(CinemachineInputAxisController cinemachineInputAxisController)
    {
        _inputMap = new DefaultInput_Map();

        _inputAxisController = cinemachineInputAxisController;
    }
    public void Initialize()
    {
        _inputMap.UI.Enable(); 
        _inputMap.Player.Enable();

        _inputMap.Player.Interact.performed += Interact;
        _inputMap.UI.Pause.performed += Pause;
        _inputMap.UI.Inventory.performed += InventoryWindow;
        _inputMap.UI.PickUpItem.performed += PickUpItem;
        _inputMap.UI.LeaveItem.performed += LeaveItem;
    }

    public void Dispose()
    {
        _inputMap.Player.Interact.performed -= Interact;
        _inputMap.UI.Pause.performed -= Pause;
        _inputMap.UI.Inventory.performed -= InventoryWindow;
        _inputMap.UI.PickUpItem.performed -= PickUpItem;
        _inputMap.UI.LeaveItem.performed -= LeaveItem;

        _inputMap.Dispose();
    }
    public void EnablePlayerInput()
    {
        if (_inputMap.Player.enabled) return;

        _inputMap.Player.Enable();

        foreach (var controller in _inputAxisController.Controllers)
            controller.Enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void DisablePlayerInput()
    {
        if (!_inputMap.Player.enabled) return;

        _inputMap.Player.Disable();

        foreach (var controller in _inputAxisController.Controllers)
            controller.Enabled = false;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true ;
    }

    private void Interact(InputAction.CallbackContext context) => OnInteracted?.Invoke();
    private void Pause(InputAction.CallbackContext context) => OnPause?.Invoke();
    private void InventoryWindow(InputAction.CallbackContext context) => OnInventoryWindow?.Invoke();
    private void LeaveItem(InputAction.CallbackContext context) => OnLeaveItem?.Invoke();
    private void PickUpItem(InputAction.CallbackContext context) => OnPickUpItem?.Invoke();
}
