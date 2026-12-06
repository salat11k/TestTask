using System;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

public class InteractableComponent : MonoBehaviour, IInteractable
{
    [SerializeField] private UnityEvent _onInteract;

    private InteractionTip _tip;


    [Inject]
    private void Construct(InteractionTip tip) => _tip = tip;

    public void Interact()
    {
        _onInteract?.Invoke();
    }
    public void ShowTip() => _tip.Show();
    public void HideTip() => _tip.Hide();
}
