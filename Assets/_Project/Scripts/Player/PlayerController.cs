using UnityEngine;
using Zenject;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField,Min(0.1f)] private float _speed;
    [SerializeField] private Transform _playeraOrientation;

    private Movement _movement;
    private IInput _input;


    [Inject]
    private void Construct(IInput input) => _input = input;
    private void Start()
    {
        if(_playeraOrientation == null)
        {
            Debug.LogError("[ERR] --- Player orientation is null!");
        }

        var rigidbody = GetComponent<Rigidbody>();
        _movement = new(rigidbody, _speed,_playeraOrientation);
    }
    private void FixedUpdate()
    {
        _movement.SetDirection(_input.MoveDirection);
        _movement.Move();
    }
}
