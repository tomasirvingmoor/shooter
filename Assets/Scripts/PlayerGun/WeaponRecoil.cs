using UnityEngine;

public class WeaponRecoil : MonoBehaviour
{
    [SerializeField] private float _recoilAmount = 0.5f;
    private Transform _cameraTransform;
    private Vector3 _originPosition;
    private Vector3 _recoilPosition;
    private Quaternion _recoilRotation;
    private Quaternion _originRotation;
    void Start()
    {
        _cameraTransform = Camera.main.transform;
        _originPosition = _cameraTransform.position;
        _originRotation = _cameraTransform.rotation;
    }

    
    private void Update()
    {
        _cameraTransform.localPosition = Vector3.Lerp(_cameraTransform.localPosition, _originPosition, Time.deltaTime);
        _cameraTransform.localRotation = Quaternion.Slerp(_cameraTransform.localRotation, _recoilRotation, Time.deltaTime);
    }

    public void ApplyRecoil()
    {
        _recoilPosition = new Vector3(Random.Range(-_recoilAmount, _recoilAmount), Random.Range(-_recoilAmount, _recoilAmount), 0);
        _recoilRotation = Quaternion.Euler(new Vector3(-_recoilAmount, Random.Range(-_recoilAmount, _recoilAmount), 0));

        _cameraTransform.localPosition += _recoilPosition;
        _cameraTransform.localRotation *= _recoilRotation;
    }
}
