using System;
using UnityEngine;

public class EventBus : MonoBehaviour
{
    public Action<int> UpdateCoin;
    public Action<int> OnKillEnemy;
    public Action<GameObject> BuyGun;
    public Action<int, GameObject> RequestBuyGun;
    public Action<int> RemoveCoins;
    public Action<int> AddCoins;
    public Action RemoveUI;
    public Action<int> UpdateHPUI;
    public Action<GameObject> ApproveBuyGun;
}
