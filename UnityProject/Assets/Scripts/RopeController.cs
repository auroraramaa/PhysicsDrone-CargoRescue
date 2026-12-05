using UnityEngine;
using TMPro;
using System.Collections;

public class RopeController : MonoBehaviour
{
    public Rigidbody[] points;
    public Transform anchor;
    public float springStrength = 500f;
    public float restLength = 0.5f;
    public float damping = 15f;
    public float breakForce = 4000f;

    public GameObject gameOverText;
    public GameObject gameOverBackground;

    public TMP_Text forceText;

    private LineRenderer line;
    private int brokenSegment = -1;
    private float maxForce;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = points.Length;

        gameOverText.SetActive(false);
        gameOverBackground.SetActive(false);
    }

    void FixedUpdate()
    {
        points[0].MovePosition(anchor.position);

        maxForce = 0f;

        for (int i = 0; i < points.Length - 1; i++)
        {
            if (i == brokenSegment)
                continue;

            Vector3 direction = points[i + 1].position
                - points[i].position;

            float distance = direction.magnitude;
            float stretch = distance - restLength;

            Vector3 velocity = points[i + 1].linearVelocity
                - points[i].linearVelocity;

            float dampingForce = Vector3.Dot(
                velocity, direction.normalized) * damping;

            float tension = springStrength * stretch + dampingForce;

            if (Mathf.Abs(tension) > maxForce)
            {
                maxForce = Mathf.Abs(tension);
            }

            if (Mathf.Abs(tension) > breakForce && brokenSegment == -1)
            {
                brokenSegment = i;

                Debug.Log("Rope broke!");

                StartCoroutine(GameOver());

                continue;
            }

            Vector3 force = direction.normalized * tension;

            if (i != 0)
            {
                points[i].AddForce(force);
            }

            points[i + 1].AddForce(-force);
        }

        forceText.text = "ROPE FORCE: " + maxForce.ToString("F0") + " N"
            + "\nMAX FORCE: " + breakForce.ToString("F0") + " N";

        if (maxForce > breakForce * 0.8f)
        {
            forceText.color = Color.red;
        }
        else
        {
            forceText.color = Color.white;
        }
    }

    void LateUpdate()
    {
        if (brokenSegment != -1)
            line.positionCount = brokenSegment + 1;

        for (int i = 0; i < line.positionCount; i++)
        {
            line.SetPosition(i, points[i].position);
        }
    }

    IEnumerator GameOver()
    {
        yield return new WaitForSeconds(2f);

        gameOverText.GetComponent<TMP_Text>().text =
            "GAME OVER!\nROPE BROKE!\nPRESS R TO RESTART";

        gameOverText.SetActive(true);
        gameOverBackground.SetActive(true);

        Time.timeScale = 0f;
    }
}