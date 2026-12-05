using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class DeliveryZone : MonoBehaviour
{
    public TMP_Text cargoText;
    public TMP_Text missionText;
    public GameObject missionBackground;

    private int delivered = 0;
    private int totalCargo = 6;

    private List<GameObject> deliveredCargos = new List<GameObject>();

    void Start()
    {
        missionText.gameObject.SetActive(false);
        missionBackground.SetActive(false);
    }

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

                cargoText.text = "Cargo delivered: " + delivered + "/" + totalCargo;

                Debug.Log("Delivered: " + delivered + "/" + totalCargo);

                if (delivered == totalCargo)
                {
                    missionText.gameObject.SetActive(true);
                    missionBackground.SetActive(true);

                    Debug.Log("Mission Completed!");
                    Time.timeScale = 0f;
                }
            }
        }
    }
}