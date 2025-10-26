using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField] private float visualRange = 20f;
    [SerializeField] private EnemyViewCollider _viewCollider;
    private Transform player;
    private EnemyGun _enemyGun;
    public Transform Player => player;
    
    private void Awake()
    {
        _enemyGun = GetComponent<EnemyGun>();
    }
    public void SetPlayer()
    {
        player = _viewCollider.PlayerPosition;
    }

    public bool CanShoot => Vector3.Distance(transform.position, player.position) <= visualRange;
    public bool CanSeePlayer => player;

    public void Shoot()
    {
        if (CanShoot)
        {
            Debug.Log("Выстрел по игроку!");
            Vector3 lookPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.LookAt(lookPosition);
            _enemyGun.Shoot();
        }
    }

    private void Update()
    {
        SetPlayer();
    }
}