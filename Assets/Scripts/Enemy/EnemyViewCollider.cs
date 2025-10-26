using UnityEngine;

public class EnemyViewCollider : MonoBehaviour
{
    private Transform _playerPosition;
    public Transform PlayerPosition => _playerPosition;


    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerPosition = other.transform;
            
        }
        

    }
}
