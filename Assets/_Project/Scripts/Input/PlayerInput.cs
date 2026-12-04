using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerInput:IInput,IDisposable
{
    private readonly DefaultInput_Map _inputMap;

    public Vector2 LookDirection => _inputMap != null ? _inputMap.Player.Look.ReadValue<Vector2>() : Vector2.zero;
    public Vector2 MoveDirection => _inputMap != null ? _inputMap.Player.Move.ReadValue<Vector2>() : Vector2.zero;
    public event Action OnInteracted;

    public PlayerInput()
    {
        _inputMap = new DefaultInput_Map();
        _inputMap.UI.Enable(); 
        _inputMap.Player.Enable();

        _inputMap.Player.Interact.performed += Interacted;
    }

    public void Dispose()
    {
        _inputMap.Player.Interact.performed -= Interacted;
        _inputMap.Dispose();
    }

    private void Interacted(InputAction.CallbackContext context) => OnInteracted?.Invoke();

}
