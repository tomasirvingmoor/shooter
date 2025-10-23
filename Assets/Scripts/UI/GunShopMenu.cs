using System;
using UnityEngine;

public class GunShopMenu : MonoBehaviour
{
    [SerializeField] private GunSwitcher gunManager;
    [SerializeField] private GameObject _AugPrefab;
    [SerializeField] private GameObject _AKPrefab;
    [SerializeField] private GameObject _G36CPrefab;
    [SerializeField] private GameObject _P90Prefab;
    [SerializeField] private GameObject _VectorPrefab;

    Action<GameObject> BuyGun;
    void Start()
    {
        BuyGun += gunManager.ReplaceGun;
    }

    public void BuyAug()
    {
        BuyGun.Invoke(_AugPrefab);
    }

    public void BuyAK()
    {
        BuyGun.Invoke(_AKPrefab);
    }

    public void BuyG36C()
    {
        BuyGun.Invoke(_G36CPrefab);
    }

    public void BuyP90C() 
    { 
        BuyGun.Invoke(_P90Prefab);
    }

    public void BuyVector()
    {
        BuyGun.Invoke(_VectorPrefab);
    }
}
