using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.Events;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] public GameObject playerModel;
    [SerializeField] public UnityEvent jumpEvent;
    private Animator animator;
    private bool onGround = true;

    private int injuredLayerIndex;

    void Start()
    {
        animator = playerModel.GetComponent<Animator>();
        injuredLayerIndex = animator.GetLayerIndex("Injured");
    }

    public void SetAnimatorParam(float x, float z)
    {
        animator.SetFloat("Speed_X", x);
        animator.SetFloat("Speed_Z", z);
    }

    public void SetGroundState(bool state)
    {
        onGround = state;
        animator.SetBool("onGround", onGround);
    }

    public void DamageTaken(float hpRatio)
    {
        animator.SetTrigger("onHit");
        animator.SetLayerWeight(injuredLayerIndex, 1 - hpRatio);
    }

    public void Jump()
    {
        Debug.Log("[PA] Jump called, onGround: " + onGround);
        if (onGround)
        {
            animator.SetTrigger("Jump");
            StartJump();
        }
    }

    public void StartJump()
    {
        jumpEvent.Invoke();
    }

    public State GetCurrentState()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Fall"))
        {
            return State.falling;
        }
        else if (animator.GetCurrentAnimatorStateInfo(0).IsName("Landing"))
        {
            return State.landing;
        }
        else
        {
            return State.movement;
        }
    }
}
