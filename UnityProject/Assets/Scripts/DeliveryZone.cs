using UnityEngine;
using System.Collections.Generic;

public class DeliveryZone : MonoBehaviour
{
    private int delivered = 0;
    private int totalCargo = 6;

    private List<GameObject> deliveredCargos = new List<GameObject>();

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Cargo"))
        {
            if (other.GetComponent<FixedJoint>() != null)
                return;

            if (!deliveredCargos.Contains(other.gameObject))
            {
                deliveredCargos.Add(other.gameObject);
                delivered++;
                other.gameObject.tag = "Untagged";

                Debug.Log("Delivered: " + delivered + "/" + totalCargo);

                if (delivered == totalCargo)
                {
                    Debug.Log("Mission Completed!");
                }
            }
        }
    }
}