using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class WaterMeshGenerator : MonoBehaviour
{
    public int width = 180;
    public int length = 180;

    public int resolutionX = 100;
    public int resolutionZ = 100;

    public float amplitude = 0.1f;
    public float frequency = 0.32f;
    public float wavelength = 9f;

    public bool validateWaves = false;

    private float validationTimer;

    void Start()
    {
        GenerateWater();
    }

    void Update()
    {
        if (!Application.isPlaying)
            return;

        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] vertices = mesh.vertices;

        float minY = float.MaxValue;
        float maxY = float.MinValue;

        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i].y = amplitude * Mathf.Sin(
                2f * Mathf.PI * vertices[i].x / wavelength
                - 2f * Mathf.PI * frequency * Time.time
            );

            minY = Mathf.Min(minY, vertices[i].y);
            maxY = Mathf.Max(maxY, vertices[i].y);
        }

        mesh.vertices = vertices;
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();

        if (validateWaves)
        {
            validationTimer += Time.deltaTime;

            if (validationTimer >= 2f)
            {
                Debug.Log(
                    "Wave validation: Min Y = "
                    + minY.ToString("F3")
                    + " m, Max Y = "
                    + maxY.ToString("F3") + " m"
                );

                validationTimer = 0f;
            }
        }
    }

    void GenerateWater()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Water Mesh";

        Vector3[] vertices =
            new Vector3[resolutionX * resolutionZ];

        Vector2[] uv = new Vector2[vertices.Length];

        int index = 0;

        for (int z = 0; z < resolutionZ; z++)
        {
            for (int x = 0; x < resolutionX; x++)
            {
                float posX = (float)x / (resolutionX - 1)
                    * width - width / 2f;

                float posZ = (float)z / (resolutionZ - 1)
                    * length - length / 2f;

                vertices[index] = new Vector3(posX, 0, posZ);

                uv[index] = new Vector2(
                    (float)x / (resolutionX - 1),
                    (float)z / (resolutionZ - 1)
                );

                index++;
            }
        }

        int[] triangles =
            new int[(resolutionX - 1) * (resolutionZ - 1) * 6];

        int t = 0;

        for (int z = 0; z < resolutionZ - 1; z++)
        {
            for (int x = 0; x < resolutionX - 1; x++)
            {
                int i = z * resolutionX + x;

                triangles[t] = i;
                triangles[t + 1] = i + resolutionX;
                triangles[t + 2] = i + 1;

                triangles[t + 3] = i + 1;
                triangles[t + 4] = i + resolutionX;
                triangles[t + 5] = i + resolutionX + 1;

                t += 6;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;

        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}