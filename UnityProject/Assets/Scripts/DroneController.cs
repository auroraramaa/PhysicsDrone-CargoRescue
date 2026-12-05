using UnityEngine;
using UnityEngine.InputSystem;

public class DroneController : MonoBehaviour
{
    public float liftForce = 15f;
    public float tiltAngle = 20f;
    public float tiltSpeed = 5f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (Keyboard.current == null)
            return;

        float forward = 0f;
        float sideways = 0f;
        float vertical = 0f;

        if (Keyboard.current.upArrowKey.isPressed)
            forward = 1f;

        if (Keyboard.current.downArrowKey.isPressed)
            forward = -1f;

        if (Keyboard.current.rightArrowKey.isPressed)
            sideways = 1f;

        if (Keyboard.current.leftArrowKey.isPressed)
            sideways = -1f;

        if (Keyboard.current.spaceKey.isPressed)
            vertical = 1f;

        if (Keyboard.current.leftShiftKey.isPressed)
            vertical = -1f;

        Vector3 cameraForward = Camera.main.transform.forward;
        cameraForward.y = 0;
        cameraForward.Normalize();

        Vector3 cameraRight = Camera.main.transform.right;
        cameraRight.y = 0;
        cameraRight.Normalize();

        Vector3 direction = cameraForward * forward
            + cameraRight * sideways;

        direction = Vector3.ClampMagnitude(direction, 1f);

        Vector3 targetUp = (
            Vector3.up + direction * Mathf.Tan(tiltAngle * Mathf.Deg2Rad)
        ).normalized;

        Quaternion targetRotation = Quaternion.FromToRotation(
            Vector3.up, targetUp
        );

        rb.MoveRotation(Quaternion.Slerp(
            rb.rotation,
            targetRotation,
            tiltSpeed * Time.fixedDeltaTime
        ));

        float cosAngle = Vector3.Dot(
            rb.rotation * Vector3.up, Vector3.up
        );

        cosAngle = Mathf.Max(cosAngle, 0.1f);

        float thrust = (rb.mass * 9.81f) / cosAngle;

        thrust += vertical * liftForce;

        rb.AddForce(
            rb.rotation * Vector3.up * thrust
        );
    }
}