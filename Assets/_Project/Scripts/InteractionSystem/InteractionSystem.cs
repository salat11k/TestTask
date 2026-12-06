using UnityEngine;
using Zenject;

public class InteractionSystem : MonoBehaviour
{
    [SerializeField] private LayerMask _interactionLayer;
    [SerializeField,Min(0.1f)] private float _interactionDistance = 0.5f;

    private IInput _input;
    private Transform _rayDirection;
    private Collider _currentObjectOfInteraction;
    private IInteractable _currentInteractable;


    [Inject]
    private void Construct(IInput input) => _input = input;

    private void Start()
    {
        _input.OnInteracted += Interact;

        _rayDirection = Camera.main.transform;
    }
    private void Update() => CanInteract();
    private void OnDestroy()
    {
        _input.OnInteracted -= Interact;
    }

    private void CanInteract()
    {
        Ray ray = new(transform.position, _rayDirection.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, _interactionDistance, _interactionLayer, QueryTriggerInteraction.UseGlobal))
        {
            if (_currentObjectOfInteraction == hit.collider) return;

            _currentInteractable = hit.collider.GetComponentInParent<IInteractable>();

            if (_currentInteractable != null)
            {
                _currentObjectOfInteraction = hit.collider;

                _currentInteractable.ShowTip();
            }
            else
                ResetCurrentInteractionObject();
        }
        else
            ResetCurrentInteractionObject();
    }
    private void Interact()
    {
        if (_currentInteractable != null)
            _currentInteractable.Interact();
    }
    private void ResetCurrentInteractionObject()
    {
        if (_currentInteractable != null)
        {
            _currentInteractable.HideTip();

            _currentInteractable = null;
            _currentObjectOfInteraction = null;
        }
    }
}
