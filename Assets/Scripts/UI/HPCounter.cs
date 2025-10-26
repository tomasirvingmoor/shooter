using TMPro;
using UnityEngine;

public class HPCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _hpText;
    private EventBus _eventBus;
    void Start()
    {
        _eventBus = GameObject.FindGameObjectWithTag("EventBus").GetComponent<EventBus>();
        _eventBus.UpdateHPUI += UpdateUI;
    }

    private void UpdateUI(int instanse)
    {
        _hpText.text = instanse.ToString();
    }
}
