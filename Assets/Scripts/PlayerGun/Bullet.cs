using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 200f;
    [SerializeField] private float lifeTime = 5f;
    
    private int _damage;

    private Vector3 _previousPosition;
    private bool _initialized;

    public void Init(int damage)
    {
        _damage = damage;
        _previousPosition = transform.position;
        _initialized = true;
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (!_initialized) return;

        Vector3 moveStep = transform.forward * speed * Time.deltaTime;
        Vector3 nextPosition = transform.position + moveStep;

        // Проверка столкновения между прошлой и следующей позицией
        if (Physics.Linecast(_previousPosition, nextPosition, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.TryGetComponent(out HP hp))
                hp.TakeDamage(_damage);

            if (!hit.collider.CompareTag("View"))
                Destroy(gameObject);

            
            return;
        }

        
        transform.position = nextPosition;
        _previousPosition = transform.position;
    }
}
