using UnityEngine;
using UnityEngine.InputSystem;

public class MlayerMovement : MonoBehaviour
{
    [SerializeField] [Range(0, 10)] private float zMoveSpeed = 5f;
    [SerializeField] [Range(0, 10)] private float xMoveSpeed = 5f;

    private Rigidbody rb;

    private Vector3 xV;
    private Vector3 zV;
    Vector3 V;

    Vector3 moveDirection;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        xV = new Vector3();
        zV = new Vector3();
    }

    private void OnMove(InputValue context)
    {
        moveDirection = context.Get<Vector3>();
        Debug.Log(moveDirection);
    }

    private void Update()
    {
        moveDirection.x = moveDirection.x * xMoveSpeed;
        moveDirection.z = moveDirection.z * zMoveSpeed; 
        
        moveDirection = transform.TransformDirection(moveDirection);

        moveDirection.y = rb.linearVelocity.y;

        rb.linearVelocity = moveDirection;
    }

    // private void LateUpdate()
    // {
    //     isGrounded = characterController.isGrounded;
    //     characterController.Move(transform.TransformDirection(direction) * (moveSpeed * Time.deltaTime));

    //     if (isGrounded && velocity.y < 0) 
    //         velocity.y = 0;
        
    //     velocity.y += gravity * Time.deltaTime;

    //     characterController.Move(velocity * Time.deltaTime);
    // }

}
