using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform drone;
    public Vector3 offset = new Vector3(0, 8, -12);

    void LateUpdate()
    {
        transform.position = drone.position + offset;
        transform.LookAt(drone);
    }
}