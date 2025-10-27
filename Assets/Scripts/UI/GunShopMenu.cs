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

    private void OnEnable()
    {
        _eventBus = GameObject.FindGameObjectWithTag("EventBus").GetComponent<EventBus>();
        _eventBus.ApproveBuyGun += BuyGun;
    }

    public void BuyAug()
    {
        _eventBus?.RequestBuyGun(_gunPrice, _AugPrefab);
    }

    public void BuyAK()
    {
        _eventBus?.RequestBuyGun(_gunPrice, _AKPrefab);
    }

    public void BuyG36C()
    {
        _eventBus?.RequestBuyGun(_gunPrice, _G36CPrefab);
    }

    public void BuyP90C() 
    {
        _eventBus?.RequestBuyGun(_gunPrice, _P90Prefab);
    }

    public void BuyVector()
    {
        _eventBus?.RequestBuyGun(_gunPrice, _VectorPrefab);
    }

    public void BuyGun(GameObject instanse)
    {
        _eventBus?.BuyGun?.Invoke(instanse);
        _eventBus?.RemoveCoins?.Invoke(_gunPrice);
    }

    private void OnDisable()
    {
        _eventBus.ApproveBuyGun -= BuyGun;
        _eventBus = null;
    }
}
