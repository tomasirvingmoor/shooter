using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CharacterController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float sprintSpeedScale = 1.5f;
    static CharacterController characterSinglieon;
    private Rigidbody rb;
    

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (characterSinglieon != null || characterSinglieon != this)
            characterSinglieon = this;
    }

    void Update()
    {
        HandleJump();
        
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private bool IsGrounded() => Physics.Raycast(transform.position, Vector3.down, 2f);


    void FixedUpdate()
    {
        HandleMove();
    }

    private void HandleMove()
    {
        Vector3 dir = (Input.GetAxis("Horizontal") * transform.right + Input.GetAxis("Vertical") * transform.forward).normalized;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            Vector3 move = dir * speed * Time.fixedDeltaTime * sprintSpeedScale + rb.position;
            rb.MovePosition(move);
        }
        else 
        {
            Vector3 move = dir * speed * Time.fixedDeltaTime + rb.position;
            rb.MovePosition(move);
        }
    }


}

    