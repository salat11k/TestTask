using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerInput:IInput,IDisposable
{
    private readonly DefaultInput_Map _inputMap;

    public Vector2 LookDirection => _inputMap != null ? _inputMap.Player.Look.ReadValue<Vector2>() : Vector2.zero;
    public Vector2 MoveDirection => _inputMap != null ? _inputMap.Player.Move.ReadValue<Vector2>() : Vector2.zero;
    public event Action OnInteracted;
    public event Action OnPause;
    public event Action OnInventoryWindow;

    public PlayerInput()
    {
        _inputMap = new DefaultInput_Map();
        _inputMap.UI.Enable(); 
        _inputMap.Player.Enable();

        _inputMap.Player.Interact.performed += Interact;
        _inputMap.UI.Pause.performed += Pause;
        _inputMap.UI.Inventory.performed += InventoryWindow;
    }
    public void Dispose()
    {
        _inputMap.Player.Interact.performed -= Interact;
        _inputMap.UI.Pause.performed -= Pause;
        _inputMap.UI.Inventory.performed -= InventoryWindow;

        _inputMap.Dispose();
    }
    public void EnablePlayerInput()
    {
        if (_inputMap.Player.enabled) return;

        _inputMap.Player.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void DisablePlayerInput()
    {
        if (!_inputMap.Player.enabled) return;

        _inputMap.Player.Disable();

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true ;
    }

    private void Interact(InputAction.CallbackContext context) => OnInteracted?.Invoke();
    private void Pause(InputAction.CallbackContext context) => OnPause?.Invoke();
    private void InventoryWindow(InputAction.CallbackContext context) => OnInventoryWindow?.Invoke();

}
