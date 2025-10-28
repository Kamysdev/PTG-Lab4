using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeedR = 0.125f;
    [SerializeField] private float smoothSpeedM = 0.125f;

    void FixedUpdate()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.position, smoothSpeedR * Time.fixedDeltaTime);
        transform.rotation = Quaternion.Lerp(transform.rotation, target.rotation, smoothSpeedM * Time.fixedDeltaTime);
    }
}
