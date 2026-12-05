using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class DeliveryZone : MonoBehaviour
{
    public TMP_Text cargoText;
    public TMP_Text missionText;
    public TMP_Text timerText;
    public GameObject missionBackground;

    private int delivered = 0;
    private int totalCargo = 6;

    private float timer = 0f;
    private bool missionCompleted = false;

    private List<GameObject> deliveredCargos = new List<GameObject>();

    void Start()
    {
        missionText.gameObject.SetActive(false);
        missionBackground.SetActive(false);

        timerText.text = "TIME: 00:00";
    }

    void Update()
    {
        if (!missionCompleted)
        {
            timer += Time.deltaTime;

            timerText.text = "TIME: " + FormatTime();
        }
    }

    string FormatTime()
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);

        return minutes.ToString("00") + ":" + seconds.ToString("00");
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

                cargoText.text = "Cargo delivered: " 
                    + delivered + "/" + totalCargo;

                Debug.Log("Delivered: " 
                    + delivered + "/" + totalCargo);

                if (delivered == totalCargo)
                {
                    missionCompleted = true;

                    missionText.text = "MISSION COMPLETED!\n"
                        + "TOTAL TIME: " + FormatTime()
                        + "\nPRESS R TO RESTART";

                    missionText.gameObject.SetActive(true);
                    missionBackground.SetActive(true);

                    Debug.Log("Mission Completed!");

                    Time.timeScale = 0f;
                }
            }
        }
    }
}