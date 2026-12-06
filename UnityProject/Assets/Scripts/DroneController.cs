using UnityEngine;
using UnityEngine.InputSystem;

public class DroneController : MonoBehaviour
{
    public float liftForce = 15f;
    public float descendForce = 5f;
    public float tiltAngle = 45f;
    public float tiltSpeed = 10f;

    public float heightCorrection = 5f;

    public RopeController rope;
    public bool validateDrone = false;

    private Rigidbody rb;
    private float ropeMass;
    private float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        for (int i = 1; i < rope.points.Length; i++)
        {
            ropeMass += rope.points[i].mass;
        }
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
            vertical = liftForce;

        if (Keyboard.current.leftShiftKey.isPressed)
            vertical = -descendForce;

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
            Vector3.up + direction *
            Mathf.Tan(tiltAngle * Mathf.Deg2Rad)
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

        float thrust = (rb.mass + ropeMass) * 9.81f;

        thrust += vertical * rb.mass;

        thrust -= rb.linearVelocity.y *
            heightCorrection * rb.mass;

        thrust = Mathf.Max(0f, thrust / cosAngle);

        rb.AddForce(rb.rotation * Vector3.up * thrust);

        if (validateDrone)
        {
            timer += Time.fixedDeltaTime;

            if (timer >= 2f)
            {
                Debug.Log(
                    "Drone height: " + rb.position.y.ToString("F2")
                    + " m, Tilt: "
                    + (Mathf.Acos(cosAngle) * Mathf.Rad2Deg).ToString("F1")
                    + " degrees, Thrust: "
                    + thrust.ToString("F1") + " N"
                    + ", Vertical speed: "
                    + rb.linearVelocity.y.ToString("F2") + " m/s"
                );

                timer = 0f;
            }
        }
    }
}