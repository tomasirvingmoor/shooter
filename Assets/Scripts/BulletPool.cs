using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [SerializeField] private int _bulletCount = 5;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Transform _container;
    private ObgectPool _obgectPool;

    private void Start()
    {
        _obgectPool = new ObgectPool(_bulletPrefab, _container, _bulletCount);
    }

    public GameObject GetFreeElements() => _obgectPool.GetFreeElement();
}
