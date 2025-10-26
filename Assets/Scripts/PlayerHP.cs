using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    [SerializeField] private int _maxHP = 100;
    [SerializeField] private GameObject _deathMenu;
    private int _currentHP;
    private EventBus _eventBus;

    private void Start()
    {
        _currentHP = _maxHP;
        _eventBus = GameObject.FindGameObjectWithTag("EventBus").GetComponent<EventBus>();
        _eventBus.UpdateHPUI.Invoke(_currentHP);
    }

    public void TakeDamage(int damage)
    {
        _currentHP -= damage;
        _eventBus.UpdateHPUI.Invoke(_currentHP);
        if (_currentHP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        _deathMenu.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        _eventBus.RemoveUI?.Invoke();
    }
}
