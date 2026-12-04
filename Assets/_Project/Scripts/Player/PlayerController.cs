using UnityEngine;
using Zenject;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField,Min(0.1f)] private float _speed;

    private Movement _movement;
    private IInput _input;


    [Inject]
    private void Construct(IInput input) => _input = input;
    private void Start()
    {
        var rigidbody = GetComponent<Rigidbody>();

        _movement = new(rigidbody, _speed);
    }
    private void FixedUpdate()
    {
        _movement.SetDirection(_input.MoveDirection);
        _movement.Move();
    }
}
