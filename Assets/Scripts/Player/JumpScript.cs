using UnityEngine;

public class JumpScript : MonoBehaviour
{
    [SerializeField][Range(1f, 10000f)] public float jumpForce = 10f;
    [SerializeField] public PlayerAnimation playerAnimation;
    private Rigidbody rb;

    private bool jumped = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && jumped == false)
        {
            jumped = true;
            Debug.Log("Jumped");
            Debug.Log(jumped);
            playerAnimation.Jump();
        }
    }

    public void Jump()
    {
        jumped = false;
        Debug.Log("PhysJumped. Setting jumped to false.");
        Debug.Log(jumped);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }
}
