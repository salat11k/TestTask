using UnityEngine;

public class Movement
{
    private readonly Rigidbody _rigidbody;
    private readonly float _speed;

    private Vector2 _direction;

    public Movement(Rigidbody rigidbody, float speed)
    {
        if (rigidbody == null)
        {
            Debug.LogError("[ERR] -- Rigidbody is null!");
            return;
        }
        if(speed <= 0)
        {
            Debug.LogError("[ERR] -- Move speed is less than zero or equal to zero!");
            return;
        }

        _rigidbody = rigidbody;
        _speed = speed;
    }

    public void SetDirection(Vector2 direction) => _direction = direction;
    public void Move() => _rigidbody.linearVelocity = new Vector3(_direction.x,0,_direction.y) * _speed;
}
