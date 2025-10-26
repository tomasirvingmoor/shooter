using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    private Rigidbody _rb;
    private Vector3 _moveDirection;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public void MoveTo(Vector3 targetPosition)
    {
        _moveDirection = (targetPosition - transform.position).normalized;
        Vector3 newPosition = _rb.position + _moveDirection * _speed * Time.fixedDeltaTime;
        _rb.MovePosition(newPosition);
        LookAt(targetPosition);
    }

    public bool IsMoving => _moveDirection != Vector3.zero;

    public void LookAt(Vector3 targetPosition)
    {
        Vector3 lookPosition = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
        transform.LookAt(lookPosition);
    }

}
