using System;
using UnityEngine;

public interface IInput
{
    event Action OnInteracted;
    event Action OnPause;
    event Action OnInventoryWindow;
    Vector2 LookDirection { get; }
    Vector2 MoveDirection { get; }

    void EnablePlayerInput();
    void DisablePlayerInput();
}
