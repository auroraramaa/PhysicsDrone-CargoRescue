using UnityEngine;

public class RopeController : MonoBehaviour
{
    public Rigidbody[] points;
    public Transform anchor;
    public float springStrength = 500f;
    public float restLength = 0.5f;
    public float damping = 15f;

    private LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = points.Length;
    }

    void FixedUpdate()
    {
        points[0].MovePosition(anchor.position);

        for (int i = 0; i < points.Length - 1; i++)
        {
            Vector3 direction = points[i + 1].position - points[i].position;

            float distance = direction.magnitude;
            float stretch = distance - restLength;

            Vector3 velocity = points[i + 1].linearVelocity
                - points[i].linearVelocity;

            float dampingForce = Vector3.Dot(
                velocity, direction.normalized) * damping;

            Vector3 force = direction.normalized *
                (springStrength * stretch + dampingForce);

            if (i != 0)
            {
                points[i].AddForce(force);
            }

            points[i + 1].AddForce(-force);
        }
    }

    void LateUpdate()
    {
        for (int i = 0; i < points.Length; i++)
        {
            line.SetPosition(i, points[i].position);
        }
    }
}