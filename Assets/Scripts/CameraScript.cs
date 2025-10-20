using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] private float _mouseSensitivity = 100f;
    private float _xRotation = 0f;

    [SerializeField] private Transform _playerBody;
    [SerializeField] private Vector3 _localOffset = new Vector3(0f, 1.8f, 0f);  // Смещение относительно игрока
    private Vector3 _initialLocalPosition;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _initialLocalPosition = transform.localPosition;  // Запомним, как камера стоит относительно тела
    }

    void LateUpdate()
    {
        HandleMouseLook();
        FixCameraPosition();
    }

    private void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity * Time.deltaTime;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        _playerBody.Rotate(Vector3.up * mouseX);
    }

    private void FixCameraPosition()
    {
        // Обеспечиваем, что камера всегда находится в правильном offset-месте относительно тела
        transform.localPosition = _initialLocalPosition + _localOffset;
    }
}
