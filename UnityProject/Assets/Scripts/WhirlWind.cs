using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class Whirlwind : MonoBehaviour
{
    public GameObject waterDroplet;

    public float spawnRate = 0.02f;
    public float lifetime = 4f;
    public float liftForce = 12f;
    public float rotationForce = 8f;
    public float inwardForce = 5f;
    public float airResistance = 2f;
    public float moveSpeed = 1f;
    public float spread = 0.5f;

    public Rigidbody drone;
    public Rigidbody[] cargos;

    public float windRange = 8f;
    public float cargoForce = 3f;
    public float droneForce = 2f;
    public float dangerRadius = 1.5f;

    public GameObject gameOverText;
    public GameObject gameOverBackground;

    public GameObject warningText;
    public float warningDistance = 15f;

    private bool gameOver = false;
    private float timer;

    private List<Rigidbody> droplets = new List<Rigidbody>();

    void Start()
    {
        warningText.SetActive(false);
    }

    void Update()
    {
        if (gameOver) return;

        if (drone != null)
        {
            Vector3 target = drone.position;
            target.y = transform.position.y;

            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            Vector3 distance = drone.position - transform.position;
            distance.y = 0;

            warningText.SetActive(distance.magnitude < warningDistance);
        }

        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnDroplet();
            timer = 0f;
        }
    }

    void SpawnDroplet()
    {
        Vector3 position = transform.position;

        position.x += Random.Range(-1f, 1f);
        position.z += Random.Range(-1f, 1f);

        GameObject drop = Instantiate(
            waterDroplet,
            position,
            Quaternion.identity
        );

        Rigidbody rb = drop.GetComponent<Rigidbody>();

        rb.linearVelocity = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(2f, 4f),
            Random.Range(-1f, 1f)
        );

        droplets.Add(rb);

        Destroy(drop, lifetime);
    }

    void FixedUpdate()
    {
        if (gameOver) return;

        droplets.RemoveAll(drop => drop == null);

        foreach (Rigidbody rb in droplets)
        {
            float height = Mathf.Max(
                0, rb.position.y - transform.position.y
            );

            Vector3 direction = rb.position - transform.position;
            direction.y = 0;

            float radius = 0.5f + height * spread;

            Vector3 rotation = Vector3.Cross(
                Vector3.up, direction.normalized
            );

            Vector3 lift = Vector3.up * liftForce;

            Vector3 wind = rotation *
                (rotationForce + height * 0.5f);

            Vector3 inward = direction.normalized *
                (radius - direction.magnitude) * inwardForce;

            Vector3 resistance = -rb.linearVelocity * airResistance;

            rb.AddForce(
                lift + wind + inward + resistance,
                ForceMode.Acceleration
            );
        }

        foreach (Rigidbody cargo in cargos)
        {
            if (cargo != null && cargo.CompareTag("Cargo"))
            {
                ApplyWind(cargo, cargoForce);
            }
        }

        if (drone != null)
        {
            ApplyWind(drone, droneForce);
        }
    }

    void ApplyWind(Rigidbody rb, float strength)
    {
        if (gameOver) return;

        Vector3 direction = transform.position - rb.position;
        direction.y = 0;

        float distance = direction.magnitude;

        if (distance < windRange &&
            rb.position.y >= transform.position.y &&
            rb.position.y < transform.position.y + 20f)
        {
            if (distance < dangerRadius)
            {
                GameOver();
                return;
            }

            Vector3 pull = direction.normalized * strength;

            Vector3 spin = Vector3.Cross(
                Vector3.up, direction.normalized
            ) * strength;

            float power = 1f - distance / windRange;

            rb.AddForce(
                (pull + spin) * power,
                ForceMode.Acceleration
            );
        }
    }

    void GameOver()
    {
        gameOver = true;

        warningText.SetActive(false);

        gameOverText.GetComponent<TMP_Text>().text =
            "GAME OVER!\nCAUGHT BY WHIRLWIND!\nPRESS R TO RESTART";

        gameOverText.SetActive(true);
        gameOverBackground.SetActive(true);

        Debug.Log("Caught by whirlwind!");

        Time.timeScale = 0f;
    }
}