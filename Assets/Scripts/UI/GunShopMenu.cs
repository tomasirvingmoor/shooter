using System;
using UnityEngine;

public class GunShopMenu : MonoBehaviour
{
    [SerializeField] private GameObject _AugPrefab;
    [SerializeField] private GameObject _AKPrefab;
    [SerializeField] private GameObject _G36CPrefab;
    [SerializeField] private GameObject _P90Prefab;
    [SerializeField] private GameObject _VectorPrefab;
    [SerializeField] private int _gunPrice = 500;
    private EventBus _eventBus;

    
    void Start()
    {
        _eventBus = GameObject.FindGameObjectWithTag("EventBus").GetComponent<EventBus>();
    }

    public void BuyAug()
    {    
        _eventBus?.BuyGun?.Invoke(_AugPrefab);
        _eventBus?.RemoveCoins?.Invoke(_gunPrice);
    }

    public void BuyAK()
    {
        _eventBus?.BuyGun?.Invoke(_AKPrefab);
        _eventBus?.RemoveCoins?.Invoke(_gunPrice);
    }

    public void BuyG36C()
    {
        _eventBus?.BuyGun?.Invoke(_G36CPrefab);
        _eventBus?.RemoveCoins?.Invoke(_gunPrice);
    }

    public void BuyP90C() 
    {
        _eventBus?.BuyGun?.Invoke(_P90Prefab);
        _eventBus?.RemoveCoins?.Invoke(_gunPrice);
    }

    public void BuyVector()
    {
        _eventBus?.BuyGun?.Invoke(_VectorPrefab);
        _eventBus?.RemoveCoins?.Invoke(_gunPrice);
    }
}
