using UnityEngine;
using TMPro;

public class CoinCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _coinCounterUI;
    private EventBus _eventBus;
    
    private void Start()
    {
        _eventBus = GameObject.FindGameObjectWithTag("EventBus").GetComponent<EventBus>();
        _eventBus.UpdateCoin += UpdateCoin;
        UpdateCoin(1000);
    }

   
    private void UpdateCoin(int coins)
    {
        _coinCounterUI.text = coins.ToString();
    }

    private void OnDisable()
    {
        _eventBus.UpdateCoin -= UpdateCoin;
    }
}
