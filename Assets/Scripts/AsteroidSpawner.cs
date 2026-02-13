using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public float spawnRadius = 10f;
    public float spawnInterval = 1f;
    public int asteroidsPerWave = 3; 

    void Start()
    {
        InvokeRepeating("SpawnWave", 0f, spawnInterval);
    }

    void SpawnWave()
    {
        for (int i = 0; i < asteroidsPerWave; i++)
        {
            SpawnAsteroid();
        }
    }

    void SpawnAsteroid()
    {
        Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle.normalized * spawnRadius;
        Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);
    }
}
