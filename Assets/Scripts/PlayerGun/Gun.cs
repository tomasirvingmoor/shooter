using System;
using System.Linq;
using UnityEngine;


public class Gun : MonoBehaviour
{
    [SerializeField] private float _reloadTime = 0.1f;
    [SerializeField] private Transform _shootPoint;
    [SerializeField] private int _damage = 10;
    [SerializeField ] private AudioClip _shootSound;
    private float _reloadTimer = 0.1f;
    private AudioSource _shootSource;
    private GunAnimationConroller _animationConroller;
    private BulletPool _bulletPool; 

    private void Awake()
    {
        _shootSource = GetComponent<AudioSource>();
        _bulletPool = GameObject.FindGameObjectWithTag("BulletPool").GetComponent<BulletPool>() ?? throw new Exception("нет пула обьектов BulletPool");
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
        _shootSource?.Play();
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
        _reloadTimer -= Time.deltaTime;
        if (Input.GetMouseButton(0) && _reloadTimer <= 0)
        {
            Shoot();
            _reloadTimer = _reloadTime;
            _animationConroller.PlayShootAnimation(true);
        }
        else
        {
           _animationConroller.PlayShootAnimation(false);
            
        }
    }

    
}
