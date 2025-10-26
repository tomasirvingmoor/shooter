using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    [SerializeField] private int _maxHP = 100;
    private int _currentHP;
    private EventBus _eventBus;
    void Start()
    {
        _currentHP = _maxHP;
        _eventBus = GameObject.FindGameObjectWithTag("EventBus").GetComponent<EventBus>();
    }

    public void TakeDamage(int damage)
    {
        Debug.Log(gameObject.name + " took " + damage + " damage.");
        _currentHP -= damage;
        if (_currentHP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (gameObject.CompareTag("Enemy"))
        {
           _eventBus.OnKillEnemy(100);
        }

        gameObject.SetActive(false);
    }
}
