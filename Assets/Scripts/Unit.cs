using UnityEngine;

public class Unit : MonoBehaviour
{
    protected Rigidbody _rb;
    [SerializeField] float _speed = 5f;

    public Vector3 moveDirection;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate() 
    {
        
    }

    public void Move()
    {
        if (moveDirection != Vector3.zero)
        {
            Vector3 newPosition = _rb.position + moveDirection.normalized * _speed * Time.fixedDeltaTime;
            _rb.MovePosition(newPosition);
        }
    }

}
