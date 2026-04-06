using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public Transform player;

    public float minDistance = 1000f;
    public float maxDistance = 2000f;

    public float spawnInterval = 1f;

    void Start()
    {
        InvokeRepeating("SpawnAsteroid", 1f, spawnInterval);
    }

    void SpawnAsteroid()
    {
        Vector3 randomDir = Random.onUnitSphere;

        Vector3 spawnPos = player.position + randomDir * Random.Range(minDistance, maxDistance);

        GameObject ast = Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);

        Asteroid script = ast.GetComponent<Asteroid>();
        script.SetTarget(player);
    }
}