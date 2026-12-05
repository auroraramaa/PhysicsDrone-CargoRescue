using UnityEngine;
using System.Collections.Generic;

public class CargoSpawner : MonoBehaviour
{
    public Rigidbody[] cargos;

    public float minX = 90f;
    public float maxX = 140f;

    public float minZ = 80f;
    public float maxZ = 140f;

    public float waterHeight = 8f;

    private List<Vector3> positions = new List<Vector3>();

    void Start()
    {
        Terrain terrain = Terrain.activeTerrain;

        foreach (Rigidbody cargo in cargos)
        {
            for (int attempt = 0; attempt < 500; attempt++)
            {
                float x = Random.Range(minX, maxX);
                float z = Random.Range(minZ, maxZ);

                Vector3 position = new Vector3(x, waterHeight, z);

                float groundHeight = terrain.SampleHeight(position)
                    + terrain.transform.position.y;

                if (groundHeight > waterHeight - 3f)
                    continue;

                bool tooClose = false;

                foreach (Vector3 other in positions)
                {
                    if (Vector3.Distance(position, other) < 5f)
                    {
                        tooClose = true;
                        break;
                    }
                }

                if (tooClose)
                    continue;

                cargo.position = position;
                positions.Add(position);
                break;
            }
        }
    }
}