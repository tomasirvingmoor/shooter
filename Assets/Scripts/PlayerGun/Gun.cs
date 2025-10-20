using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Gun : MonoBehaviour
{
    [SerializeField] private Bullet _bullet;
    [SerializeField] private float _reloadTime = 0.1f;
    [SerializeField] private float _reloadTimer = 0.1f;
    [SerializeField] private float _shootForce = 20f;
    [SerializeField] private Transform _shootPoint;
    [SerializeField] private int _damage = 10;
    private WeaponRecoil _recoil;
    private float _maxDistanse = 100f;
    private GunAnimationConroller _animationConroller;

    private void Awake()
    {
        ///_recoil = GetComponent<WeaponRecoil>();
        var animator = GetComponent<Animator>();
        _animationConroller = new GunAnimationConroller(animator);
        _animationConroller.PlayTakeAnimation();
    }



    public void Shoot()
    {   
        Vector3 shootDirection = GetDirection();
        SpawnBullet(shootDirection);
        ///_recoil.ApplyRecoil();
        
    }

    private Vector3 GetDirection()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        Vector3 hitPos;
        if (Physics.Raycast(ray, out hit, _maxDistanse, 0 , QueryTriggerInteraction.Ignore))
            hitPos = hit.point;
        else
            hitPos = ray.GetPoint(100f);

        Vector3 shootDirection = (hitPos - _shootPoint.position).normalized;
        return shootDirection;
    }


    private void SpawnBullet(Vector3 shootDirection)
    {
        GameObject bulletRun = Instantiate(_bullet.gameObject, _shootPoint.position, transform.rotation);
        Bullet b = bulletRun.GetComponent<Bullet>();
        b.Init(_damage);
        Rigidbody rb = bulletRun.GetComponent<Rigidbody>();
        rb.linearVelocity = shootDirection * _shootForce;
    }

    private void Update()
    {
        _reloadTime -= Time.deltaTime;
        if (Input.GetMouseButton(0) && _reloadTime <= 0)
        {
            Shoot();
            _reloadTime = _reloadTimer;
            _animationConroller.PlayShootAnimation(true);
        }
        else
        {
           _animationConroller.PlayShootAnimation(false);
        }
    }
}
