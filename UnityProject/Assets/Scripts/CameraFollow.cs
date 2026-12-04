using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform drone;
    public Vector3 offset = new Vector3(0, 8, -12);
    public float sensitivity = 0.2f;

    private float rotationX = 0f;
    private float rotationY = 0f;

    void LateUpdate()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue();

        rotationY += mouse.x * sensitivity;
        rotationX -= mouse.y * sensitivity;

        rotationX = Mathf.Clamp(rotationX, -30f, 60f);

        Quaternion rotation = Quaternion.Euler(rotationX, rotationY, 0);

        transform.position = drone.position + rotation * offset;
        transform.LookAt(drone.position);
    }
}