using System;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] Transform[] wayPonts;
    [SerializeField] private float _waypointRange = 0.5f;   
    private EnemyStates _currentStates;
    private int wayPontIndex = 0;
    public EnemyAnimation EnemyAnimation;
    public EnemyMovement EnemyMovement;
    public EnemyCombat EnemyCombat;

    
    private float _distanseToWaypoint => Vector3.Distance(transform.position, wayPonts[Math.Max(0, wayPontIndex - 1)].transform.position);
    public bool CanTouchWaypoint => _distanseToWaypoint <= _waypointRange;

    private Transform target;

    public Transform Target()
    {
        if (EnemyCombat.CanSeePlayer)
            return EnemyCombat.Player;
        else
            return target;
    }



    private void Awake()
    {
        EnemyAnimation = GetComponent<EnemyAnimation>();
        EnemyMovement = GetComponent<EnemyMovement>();
        EnemyCombat = GetComponent<EnemyCombat>();
        
    }

    private void Start()
    {
        if(EnemyCombat && EnemyMovement && EnemyAnimation)
            ChangeState(new EnemyPatrolingStates());
        else
            Debug.LogError("Отсутствует компонент в " + gameObject.name);
    }


    private void FixedUpdate() 
    {
        _currentStates.Execute(this);
    }

    public void SetWayPointPosition()
    {
        if (wayPontIndex > wayPonts.Length - 1)
            wayPontIndex = 0;
        target = wayPonts[wayPontIndex];

        wayPontIndex++;
    }
    public void ChangeState(EnemyStates state)
    { 
        _currentStates?.Exit(this);
        _currentStates = state;
        _currentStates?.Enter(this);
    }

    

}
