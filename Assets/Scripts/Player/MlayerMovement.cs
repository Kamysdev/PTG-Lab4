using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] [Range(0, 10)] private float zMoveSpeed = 5f;
    [SerializeField] [Range(0, 10)] private float xMoveSpeed = 5f;

    [SerializeField] public PlayerAnimation playerAnimation;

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

    private void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        xV = new Vector3(moveX, 0, 0);
        zV = new Vector3(0, 0, moveZ);

        V = (xV + zV).normalized;


        V.x *= xMoveSpeed;
        V.z *= zMoveSpeed;

        playerAnimation.SetAnimatorParam(V.x / xMoveSpeed, V.z / zMoveSpeed);

        V = transform.TransformDirection(V);

        V.y = rb.linearVelocity.y;

        rb.linearVelocity = V;
    }
}
