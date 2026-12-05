using UnityEngine;

public class PropellerSpin : MonoBehaviour
{
    public float speed = 1000f;

    void Update()
    {
        transform.Rotate(Vector3.up * speed * Time.deltaTime, Space.World);
    }
}