using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    [SerializeField] [Range(0, 10)] private float rotationSpeed = 5f;

    private float y = 0;

    void Update()
    {
        y += Input.GetAxis("Mouse X") * rotationSpeed; 
        transform.localRotation = Quaternion.Euler(0, y, 0);
    }
}
