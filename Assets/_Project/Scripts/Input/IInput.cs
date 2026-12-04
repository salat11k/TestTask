using System;
using UnityEngine;

public interface IInput
{
    event Action OnInteracted;
    Vector2 LookDirection { get; }
    Vector2 MoveDirection { get; }
}
