using UnityEngine;

public class Player : Unit
{
    void Update()
    {
        
        moveDirection = (Input.GetAxis("Horizontal") * transform.right +
                          Input.GetAxis("Vertical") * transform.forward).normalized;
    }
}
