using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRotation : MonoBehaviour
{
    [SerializeField][Range(0.1f, 3f)] private float sensitivity = 1f;

    float y = 0f;

    private void OnLook(InputValue value)
    {
        Debug.Log(value.Get<Vector2>().x + "Looking Left and Right");
        
        y += value.Get<Vector2>().x * sensitivity;
        transform.localRotation = Quaternion.Euler(0, y, 0);
    }
}
