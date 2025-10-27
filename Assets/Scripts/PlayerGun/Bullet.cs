using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed = 200f;
    [SerializeField] private float _lifeTime = 5f;
    
    private int _damage;

    private Vector3 _previousPosition;
    private bool _initialized;

    private void OnEnable() => ClearTrailRenderer();
    

    public void Init(int damage)
    {
        _damage = damage;
        _previousPosition = transform.position;
        _initialized = true;
        StartCoroutine(ReliseForTime(_lifeTime));
    }

    private IEnumerator ReliseForTime(float lifeTime)
    {
        yield return new WaitForSeconds(lifeTime);
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!_initialized) return;

        Vector3 moveStep = transform.forward * _speed * Time.deltaTime;
        Vector3 nextPosition = transform.position + moveStep;

       
        if (Physics.Linecast(_previousPosition, nextPosition, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.TryGetComponent(out EnemyHP hp))
                hp.TakeDamage(_damage);

            if (hit.collider.TryGetComponent(out PlayerHP php))
                php.TakeDamage(_damage);

            if (!hit.collider.CompareTag("View"))
                gameObject.SetActive(false);
           
            return;
        }

        
        transform.position = nextPosition;
        _previousPosition = transform.position;
    }

    public void ClearTrailRenderer()
    {
        var trailRenderer = GetComponent<TrailRenderer>();
        trailRenderer.enabled = false;
        trailRenderer.Clear();
        trailRenderer.enabled = true;
    }
}
