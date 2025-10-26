using System;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    [SerializeField] private int _currrentCoins = 1000;
    [SerializeField] private int _maxCoins = 9999;
    private EventBus _eventBus;
    

    private void Start()
    {
        _eventBus = GameObject.FindGameObjectWithTag("EventBus").GetComponent<EventBus>();
        _eventBus.OnKillEnemy += AddCoins;
        _eventBus.RemoveCoins += RemoveCoins;
        _eventBus.AddCoins += AddCoins;
    }

    private void AddCoins(int amount)
    {
        _currrentCoins += amount;
        if(_currrentCoins > _maxCoins)
            _currrentCoins = _maxCoins;
        _eventBus?.UpdateCoin?.Invoke(_currrentCoins);
    }

   private void RemoveCoins(int amount)
    {
        _currrentCoins -= amount;
        if( _currrentCoins < 0)
            _currrentCoins = 0;
        Debug.Log($"now {_currrentCoins} coins");
        _eventBus?.UpdateCoin?.Invoke(_currrentCoins);
    }

    private void OnDisable()
    {
        _eventBus.OnKillEnemy -= AddCoins;
        _eventBus.RemoveCoins -= RemoveCoins;
        _eventBus.AddCoins -= AddCoins;
    }
}
