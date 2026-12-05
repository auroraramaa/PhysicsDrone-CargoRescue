using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class MagnetController : MonoBehaviour
{
    public Rigidbody[] cargos;
    public float magnetRange = 8f;
    public float magnetForce = 40f;

    public TMP_Text magnetText;

    private bool magnetOn = true;
    private Rigidbody lastCargo;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            magnetOn = !magnetOn;

            if (magnetOn)
            {
                magnetText.text = "Magnet: ON";
            }
            else
            {
                magnetText.text = "Magnet: OFF";
            }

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

        Rigidbody targetBody = GetComponentInParent<Rigidbody>();

        if (lastCargo != null)
        {
            target = lastCargo.position + Vector3.down * 2f;
            targetBody = lastCargo;
        }

        foreach (Rigidbody cargo in cargos)
        {
            if (!cargo.CompareTag("Cargo"))
                continue;

            if (cargo.GetComponent<FixedJoint>() != null)
                continue;

            Vector3 direction = target - cargo.position;
            float distance = direction.magnitude;

            if (distance < magnetRange)
            {
                Vector3 force = direction.normalized * magnetForce;

                Vector3 damping =
                    (cargo.linearVelocity - targetBody.linearVelocity) * 5f;

                cargo.AddForce(force - damping, ForceMode.Acceleration);
            }

            if (distance < 2f)
            {
                cargo.linearVelocity = targetBody.linearVelocity;
                cargo.angularVelocity = Vector3.zero;

                FixedJoint joint = cargo.gameObject.AddComponent<FixedJoint>();

                joint.connectedBody = targetBody;

                cargo.useGravity = true;
                lastCargo = cargo;

                break;
            }
        }
    }
}