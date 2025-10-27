using System;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    [SerializeField] private int _currrentCoins = 1000;
    [SerializeField] private int _maxCoins = 9999;
    private EventBus _eventBus;
    

    private void OnEnable()
    {
        _eventBus = GameObject.FindGameObjectWithTag("EventBus").GetComponent<EventBus>();
        _eventBus.OnKillEnemy += AddCoins;
        _eventBus.RemoveCoins += RemoveCoins;
        _eventBus.AddCoins += AddCoins;
        _eventBus.RequestBuyGun += RequestHendler;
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

    public bool CanRemoveCoins(int amount) => _currrentCoins >= amount;

    private void RequestHendler(int price, GameObject gun)
    {
        if (CanRemoveCoins(price))
        {
            _eventBus?.ApproveBuyGun?.Invoke(gun);
        }
    }

    private void OnDisable()
    {
        _eventBus.OnKillEnemy -= AddCoins;
        _eventBus.RemoveCoins -= RemoveCoins;
        _eventBus.AddCoins -= AddCoins;
        _eventBus.RequestBuyGun -= RequestHendler;
    }
}
