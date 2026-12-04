using UnityEngine;
using UnityEngine.InputSystem;

public class MagnetController : MonoBehaviour
{
    public Rigidbody[] cargos;
    public float magnetRange = 4f;
    public float magnetForce = 300f;

    private bool magnetOn = true;
    private Rigidbody lastCargo;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            magnetOn = !magnetOn;

            if (!magnetOn)
            {
                foreach (Rigidbody cargo in cargos)
                {
                    FixedJoint joint = cargo.GetComponent<FixedJoint>();

                    if (joint != null)
                        Destroy(joint);
                }

                lastCargo = null;
            }
        }
    }

    void FixedUpdate()
    {
        if (!magnetOn)
            return;

        Vector3 target = transform.position;

        if (lastCargo != null)
            target = lastCargo.position + Vector3.down * 2f;

        foreach (Rigidbody cargo in cargos)
        {
            if (cargo.GetComponent<FixedJoint>() != null)
                continue;

            Vector3 direction = target - cargo.position;
            float distance = direction.magnitude;

            if (distance < magnetRange)
            {
        cargo.AddForce(direction.normalized * magnetForce * cargo.mass);                                    
             }

            if (distance < 0.3f)
            {
                FixedJoint joint = cargo.gameObject.AddComponent<FixedJoint>();

                if (lastCargo == null)
                    joint.connectedBody = GetComponentInParent<Rigidbody>();
                else
                    joint.connectedBody = lastCargo;

                cargo.useGravity = true;
                lastCargo = cargo;

                break;
            }
        }
    }
}