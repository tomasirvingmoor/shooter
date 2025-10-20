using UnityEngine;

public class GunSwitcher : MonoBehaviour
{
    [SerializeField] private Transform _gunHolder;
    [SerializeField] private GameObject[] _gunPrefabs;

    private GameObject _currentGunObject;
    private Gun _gun;
    private int _currentGunIndex = 0;

    void Start()
    {
        EqiupGun(0);
    }

    void EqiupGun(int index)
    {
        if (index < 0 || index >= _gunPrefabs.Length)
            return;



        if (_currentGunObject != null)
            Destroy(_currentGunObject);
        _currentGunObject = Instantiate(_gunPrefabs[index], _gunHolder.position, _gunHolder.rotation, _gunHolder);
        _gun = _currentGunObject.GetComponent<Gun>();
        _currentGunIndex = index;
    }

    private void EquipNextGun() => EqiupGun(_currentGunIndex + 1);

    private void EquipPreviousGun() => EqiupGun(_currentGunIndex - 1);


    void Update()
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

    
}


