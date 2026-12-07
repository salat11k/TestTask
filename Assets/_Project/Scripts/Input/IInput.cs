using System;
using UnityEngine;

public interface IInput
{
    event Action OnInteracted;
    event Action OnPause;
    event Action OnInventoryWindow;
    event Action OnLeaveItem;
    event Action OnPickUpItem;
    Vector2 LookDirection { get; }
    Vector2 MoveDirection { get; }
    Vector2 InspectionDelta { get; }

    void EnablePlayerInput();
    void DisablePlayerInput();
}
