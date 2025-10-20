using System;
using UnityEngine;

public class GunShopMenu : MonoBehaviour
{
    [SerializeField] GunSwitcher gunManager;
    [SerializeField] GameObject gun1;
    Action<GameObject> BuyGun;
    void Start()
    {
        BuyGun += gunManager.ReplaceGun;
    }

    public void BuyGun1()
    {
        BuyGun.Invoke(gun1);
    }
}
