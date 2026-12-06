using UnityEngine;

public class Movement
{
    private readonly Rigidbody _rigidbody;
    private readonly Transform _orientation;
    private readonly float _speed;

    private Vector2 _direction;

    public Movement(Rigidbody rigidbody, float speed, Transform orientation)
    {
        _rigidbody = rigidbody;
        _speed = speed;
        _orientation = orientation;
    }

    public void SetDirection(Vector2 direction) => _direction = direction;
    public void Move()
    {
        // Вычисляем направление игрока, в зависимотси от того, куда смотрит игрок
        Vector3 moveDirection = _orientation.forward * _direction.y + _orientation.right * _direction.x;

        _rigidbody.linearVelocity = new Vector3(moveDirection.x * _speed, _rigidbody.linearVelocity.y, moveDirection.z * _speed);
    }
}
