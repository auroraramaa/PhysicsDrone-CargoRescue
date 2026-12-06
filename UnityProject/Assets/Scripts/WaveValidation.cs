using UnityEngine;

public class WaveValidation : MonoBehaviour
{
    private MeshFilter meshFilter;

    private float previousY;
    private float lastCrossing = -1f;

    private bool periodMeasured = false;
    private bool wavelengthMeasured = false;

    void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
    }

    void LateUpdate()
    {
        Vector3[] vertices = meshFilter.mesh.vertices;

        float currentY = vertices[0].y;

        if (!periodMeasured)
        {
            if (previousY < 0 && currentY >= 0)
            {
                if (lastCrossing >= 0)
                {
                    float period = Time.time - lastCrossing;

                    Debug.Log("Measured period: "
                        + period.ToString("F3") + " s");

                    periodMeasured = true;
                }

                lastCrossing = Time.time;
            }

            previousY = currentY;
        }

        if (!wavelengthMeasured)
        {
            int resolution = GetComponent<WaterMeshGenerator>()
                .resolutionX;

            float firstPeak = 0f;
            bool foundPeak = false;

            for (int i = 1; i < resolution - 1; i++)
            {
                if (vertices[i].y > vertices[i - 1].y &&
                    vertices[i].y > vertices[i + 1].y)
                {
                    if (!foundPeak)
                    {
                        firstPeak = vertices[i].x;
                        foundPeak = true;
                    }
                    else
                    {
                        float wavelength = vertices[i].x - firstPeak;

                        Debug.Log("Measured wavelength: "
                            + wavelength.ToString("F3") + " m");

                        wavelengthMeasured = true;
                        break;
                    }
                }
            }
        }
    }
}