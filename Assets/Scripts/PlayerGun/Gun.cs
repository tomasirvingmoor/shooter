using System;
using System.Linq;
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
    [SerializeField] private AudioClip _shootSound;
    private WeaponRecoil _recoil;
    private float _maxDistanse = 100f;
    private GunAnimationConroller _animationConroller;
    private BulletPool _bulletPool; 
    private void Awake()
    {
        _bulletPool = GameObject.FindGameObjectsWithTag("BulletPool").First().GetComponent<BulletPool>() ?? throw new Exception("нет пула обьектов BulletPool");
        var animator = GetComponent<Animator>();
        _animationConroller = new GunAnimationConroller(animator);
        _animationConroller.PlayTakeAnimation();
    }



    public void Shoot()
    {   
        SpawnBullet();
        PlayShootSound();
    }

    private void PlayShootSound()
    {
        ///_shootSound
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
