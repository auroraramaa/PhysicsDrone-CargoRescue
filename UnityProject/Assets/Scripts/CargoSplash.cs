using UnityEngine;

public class CargoSplash : MonoBehaviour
{
    public ParticleSystem waterSplash;
    public float waterHeight = 6f;

    private bool inWater = false;

    void Update()
    {
        if (transform.position.y <= waterHeight + 1f)
        {
            if (!inWater)
            {
                waterSplash.transform.position = new Vector3(
                    transform.position.x,
                    waterHeight,
                    transform.position.z
                );

                waterSplash.Play();
                inWater = true;
            }
        }
        else
        {
            inWater = false;
        }
    }
}