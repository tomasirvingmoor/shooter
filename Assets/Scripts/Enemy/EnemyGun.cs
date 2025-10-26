using UnityEngine;

public class EnemyGun : MonoBehaviour
{
    [SerializeField] private float _reloadTime = 2f;
    [SerializeField] private int _damage = 10;
    [SerializeField] private Transform _shootPoint;
    private BulletPool _bulletPool;  
    private float _relaodTimer = 0;

    private void Start()
    {
        _bulletPool = GameObject.FindGameObjectWithTag("BulletPool").GetComponent<BulletPool>();
    }

    public void Shoot()
    {
        if (_relaodTimer > 0) 
            return;
        SpawnBullet();
        _relaodTimer = _reloadTime;
    }
    private void SpawnBullet()
    {
        GameObject newBullet = _bulletPool.GetFreeElements();
        newBullet.transform.position = _shootPoint.position;
        newBullet.transform.rotation = transform.rotation;

        Bullet b = newBullet.GetComponent<Bullet>();

        b.Init(_damage);
    }

    private void Update()
    {
        _relaodTimer -= Time.deltaTime;
    }
}
