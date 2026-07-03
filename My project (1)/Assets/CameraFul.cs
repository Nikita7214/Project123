using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Player transform
    public Vector3 offset; // Offset from the player
    public float smoothSpeed = 0.125f; // Speed of camera movement
    public float rotationSpeed = 3.0f; // Speed of camera rotation
    private float currentAngle; // Current angle of rotation

    void Start()
    {
        currentAngle = transform.eulerAngles.y;
    }

    void LateUpdate()
    {

        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;


        currentAngle += mouseX;


        Quaternion rotation = Quaternion.Euler(0, currentAngle, 0);
        Vector3 desiredPosition = target.position + rotation * offset;


        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;


        transform.LookAt(target);
    }
}