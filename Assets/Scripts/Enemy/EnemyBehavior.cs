using System;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] private Transform[] _wayPoints;
    [SerializeField] private float _waypointRange = 0.5f;   
    private EnemyStates _currentStates;
    private int _currentWayPointIndex = 0;
    public EnemyAnimation EnemyAnimation { get; private set; }
    public EnemyMovement EnemyMovement { get; private set; }
    public EnemyCombat EnemyCombat { get; private set; } 
    private float _distanseToNextWaypoint => Vector3.Distance(transform.position, _wayPoints[Math.Max(0, _currentWayPointIndex - 1)].transform.position);
    public bool CanTouchWaypoint => _distanseToNextWaypoint <= _waypointRange;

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
        if (_currentWayPointIndex > _wayPoints.Length - 1)
            _currentWayPointIndex = 0;
        target = _wayPoints[_currentWayPointIndex];

        _currentWayPointIndex++;
    }
    public void ChangeState(EnemyStates state)
    { 
        _currentStates?.Exit(this);
        _currentStates = state;
        _currentStates?.Enter(this);
    }

    

}
