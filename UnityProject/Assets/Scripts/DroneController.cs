using UnityEngine;
using UnityEngine.InputSystem;

public class DroneController : MonoBehaviour
{
    public float moveForce = 10f;
    public float liftForce = 15f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        rb.AddForce(Vector3.up * rb.mass * 9.81f);

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.upArrowKey.isPressed)
            rb.AddForce(Vector3.forward * moveForce);

        if (Keyboard.current.downArrowKey.isPressed)
            rb.AddForce(Vector3.back * moveForce);

        if (Keyboard.current.leftArrowKey.isPressed)
            rb.AddForce(Vector3.left * moveForce);

        if (Keyboard.current.rightArrowKey.isPressed)
            rb.AddForce(Vector3.right * moveForce);

        if (Keyboard.current.spaceKey.isPressed)
            rb.AddForce(Vector3.up * liftForce);

        if (Keyboard.current.leftShiftKey.isPressed)
            rb.AddForce(Vector3.down * liftForce);
    }
}