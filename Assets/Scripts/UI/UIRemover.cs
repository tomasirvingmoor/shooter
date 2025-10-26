using UnityEngine;

public class UIRemover : MonoBehaviour
{
    [SerializeField] private GameObject[] _uiElement;
    private EventBus _eventBus;
    void Start()
    {
        _eventBus = GameObject.FindGameObjectWithTag("EventBus").GetComponent<EventBus>();
        _eventBus.RemoveUI += RemoveUI;
    }

    private void RemoveUI()
    {
        foreach (var ui in _uiElement)
        {
            ui.SetActive(false);
        }
    }
}
