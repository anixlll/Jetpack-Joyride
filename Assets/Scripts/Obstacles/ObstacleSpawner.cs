using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    private float spawnX = 10f;
    [SerializeField] private float spawnYMin = -3f;
    [SerializeField] private float spawnYMax = 3f;
    [SerializeField] private float minSpawnInterval = 0.5f;
    [SerializeField] private float maxSpawnInterval = 3f;

    private float spawnInterval;
    private float timer = 0f;

    private void Start()
    {
        SetRandomSpawnInterval();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval && !GameManager.isSlowingDown)
        {
            SpawnObstacle();
            timer = 0f;
            SetRandomSpawnInterval(); 
        }
    }

    void SetRandomSpawnInterval()
    {
        spawnInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    void SpawnObstacle()
    {
        float randomScale = Random.Range(0.8f, 1.2f);
        float randomRotation = Random.Range(0f, 361f);

        var spawnPos = new Vector3(spawnX, Random.Range(spawnYMin, spawnYMax), 0);

        GameObject newObstacle = Instantiate(obstaclePrefab, spawnPos, Quaternion.Euler(0, 0, randomRotation));
        newObstacle.transform.localScale = Vector2.one * randomScale;

        if (Random.value < 0.125f)
        {
            Rigidbody2D rb = newObstacle.GetComponent<Rigidbody2D>(); 
            if (rb == null)
            {
                rb = newObstacle.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0;
            }

            rb.angularVelocity = Random.Range(15f, 35f);
            Debug.Log("Drehungsgrad: " + rb.angularVelocity);
        }
    }

}
