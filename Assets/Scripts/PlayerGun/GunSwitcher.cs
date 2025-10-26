using UnityEngine;

public class GunSwitcher : MonoBehaviour
{
    [SerializeField] private Transform _gunHolder;
    [SerializeField] private GameObject[] _gunPrefabs;
    private GameObject _currentGunObject;
    private int _currentGunIndex = 0;
    private EventBus _eventBus;

    private void Start()
    {
        _eventBus = GameObject.FindGameObjectWithTag("EventBus").GetComponent<EventBus>();
        _eventBus.BuyGun += ReplaceGun;
        EqiupGun(0);
    }

    private void EqiupGun(int index)
    {
        if (index < 0 || index >= _gunPrefabs.Length)
            return;



        if (_currentGunObject != null)
            Destroy(_currentGunObject);
        _currentGunObject = Instantiate(_gunPrefabs[index], _gunHolder.position, _gunHolder.rotation, _gunHolder);
        _currentGunIndex = index;
    }

    private void EquipNextGun() => EqiupGun(_currentGunIndex + 1);

    private void EquipPreviousGun() => EqiupGun(_currentGunIndex - 1);


    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll < 0)
            EquipNextGun();
        else if (scroll > 0)
            EquipPreviousGun();
    }

    public void ReplaceGun(GameObject instGun)
    {
        if (instGun.TryGetComponent<Gun>(out Gun newGun))
        {
            _gunPrefabs[_currentGunIndex] = instGun;
            EqiupGun(_currentGunIndex);
        }
    }

    private void OnDisable()
    {
        _eventBus.BuyGun -= ReplaceGun;
    }
}



