using System;
using UnityEditor;
using UnityEngine;

public interface IInteractable
{
    void Interact();
    void ShowTip();
    void HideTip();
}
