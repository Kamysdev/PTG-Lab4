using System;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class PlayerMovementV2 : MonoBehaviour
{
    [SerializeField][Range(0f, 10f)] private float runingSpeed;
    [SerializeField][Range(0f, 10f)] private float sideSpeed;

    [SerializeField][Range(0f, 10f)] private float acceleration;
    [SerializeField][Range(0f, 10f)] private float deceleration;
    [SerializeField] private PlayerAnimation playerAnimation;


    public HPScript hpScript;
    public AnimationState animationState;

    private float maxXSpeed;
    private float xSpeed = 0;
    private float maxZSpeed;
    private float zSpeed = 0;

    private Rigidbody rb;
    private Vector3 v;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        maxXSpeed = runingSpeed;
        maxZSpeed = sideSpeed;
    }

    private void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        GetAnimationState();

        if (moveZ != 0)
        {
            zSpeed = Mathf.Lerp(zSpeed, moveZ * maxZSpeed, acceleration * Time.deltaTime);
        }
        else
        {
            if (zSpeed != 0)
            {
                zSpeed = Mathf.Lerp(zSpeed, 0, deceleration * Time.deltaTime);
            }
        }

        if (moveX != 0)
        {
            xSpeed = Mathf.Lerp(xSpeed, moveX * maxXSpeed, acceleration * Time.deltaTime);
        }
        else
        {
            if (xSpeed != 0)
            {
                xSpeed = Mathf.Lerp(xSpeed, 0, deceleration * Time.deltaTime);
            }
        }

        playerAnimation.SetAnimatorParam(xSpeed / maxXSpeed, zSpeed / maxZSpeed);

        v = new Vector3(moveX, 0, moveZ).normalized;
        v.x *= xSpeed < 0 ? -xSpeed : xSpeed;
        v.z *= zSpeed < 0 ? -zSpeed : zSpeed;

        v = transform.TransformDirection(v);

        v.y = rb.linearVelocity.y;

        rb.linearVelocity = v;

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            hpScript.hpChange(-10f);
        }
    }

    private void OnTriggerEnter(Collider oth)
    {
        if (oth.CompareTag("Ground"))
        {
            playerAnimation.SetGroundState(true);
        }
    }

    private void OnTriggerExit(Collider oth)
    {
        if (oth.CompareTag("Ground"))
        {
            playerAnimation.SetGroundState(false);
        }
    }
    
    private void GetAnimationState()
    {
        State st = playerAnimation.GetCurrentState();

        switch (st)
        {
            case State.falling:
                maxXSpeed = sideSpeed / 2;
                maxZSpeed = runingSpeed / 2;
                break;
            case State.landing:
                xSpeed = 0;
                zSpeed = 0;
                maxXSpeed = 0;
                maxZSpeed = 0;
                break;
            default:
                maxXSpeed = sideSpeed;
                maxZSpeed = runingSpeed;
                break;
        }
    }
}
