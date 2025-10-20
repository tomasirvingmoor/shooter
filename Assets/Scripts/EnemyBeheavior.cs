using NUnit.Framework;
using System;
using System.Collections;
using UnityEngine;

public class EnemyBeheavior : Unit
{
    [SerializeField] Transform[] wayPonts;
    [SerializeField] private float _waypointRange = 0.5f;
    [SerializeField] private ViewCollider viewCollider;
    private Animator animator;
    private EnemyStates currentStates;
    private int wayPontIndex = 0;
    public float visualRange = 20.0f;
    private Vector3 target;

    public bool HavePlayer => player != null;
    private float _distanseToWaypoint => Vector3.Distance(transform.position, wayPonts[Math.Max(0, wayPontIndex - 1)].transform.position);
    private float _distanseToPlayer => Vector3.Distance(transform.position, player.position);
    private Transform player => viewCollider?.PlayerPosition;

    

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        ChangeState(new EnemyPatrolingStates());
        animator = GetComponent<Animator>();
    }

    public void AnimateRun(bool inst) => animator.SetBool("run", inst);

    public void AnimateShoot(bool inst) => animator.SetTrigger("shoot");

    public bool CanTouchWaypoint => _distanseToWaypoint <= _waypointRange;

    public bool CanSoot => (_distanseToPlayer <= visualRange);


    private void FixedUpdate() 
    {
        currentStates.Execute(this);
    }

    public void Moving()
    {
        if (target != Vector3.zero)
        {
            moveDirection = (target - transform.position).normalized;
            Move();
            AnimateRun(true);
            transform.LookAt(new Vector3(target.x, transform.position.y, target.z));
        }
    }

    public void Shoot()
    {
        Debug.Log("могу выстрелить в игрока");
        transform.LookAt(new Vector3(target.x, transform.position.y, target.z));
    }

    public void SetWPPos()
    {
        if (wayPontIndex > wayPonts.Length - 1)
            wayPontIndex = 0;
        target = wayPonts[wayPontIndex].position;

        wayPontIndex++;
    }
    public void ChangeState(EnemyStates state)
    { 
        currentStates?.Exit(this);
        currentStates = state;
        currentStates?.Enter(this);
    }

    public void SetTarget()
    {       
        if (HavePlayer)
            target = player.position;
    }

   
}
