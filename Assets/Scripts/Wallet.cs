using UnityEngine;

public class Wallet : MonoBehaviour
{
    public int currrentCoins = 0;
    
    public void AddCoins(int amount)
    {
        currrentCoins += amount;
        Debug.Log("Монет: " + currrentCoins);
    }

    public void RemoveCoins(int amount)
    {
        currrentCoins -= amount;
        Debug.Log("Монет: " + currrentCoins);
    }

}
