using UnityEngine;

public class RopeValidation : MonoBehaviour
{
    private RopeController rope;
    private float timer;
    private bool measured = false;

    void Start()
    {
        rope = GetComponent<RopeController>();
    }

    void FixedUpdate()
    {
        if (measured)
            return;

        timer += Time.fixedDeltaTime;

        if (timer >= 5f)
        {
            float totalMass = 0f;

            for (int i = 1; i < rope.points.Length; i++)
            {
                totalMass += rope.points[i].mass;
            }

            float expectedStretch =
                totalMass * 9.81f / rope.springStrength;

            for (int i = 0; i < rope.points.Length - 1; i++)
            {
                float length = Vector3.Distance(
                    rope.points[i].position,
                    rope.points[i + 1].position
                );

                Debug.Log("Segment " + i + " length: "
                    + length.ToString("F3") + " m");
            }

            float topLength = Vector3.Distance(
                rope.points[0].position,
                rope.points[1].position
            );

            float measuredStretch =
                topLength - rope.restLength;

            Debug.Log("Expected top stretch: "
                + expectedStretch.ToString("F3") + " m");

            Debug.Log("Measured top stretch: "
                + measuredStretch.ToString("F3") + " m");

            measured = true;
        }
    }
}