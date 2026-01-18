using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private float minSpawnInterval = 1.5f;
    [SerializeField] private float maxSpawnInterval = 3f;
    [SerializeField] private float coinSpawnChance = 0.3f;

    private float nextSpawnTime;

    private void Start()
    {
        ScheduleNextSpawn();
    }

    private void Update()
    {
        if (GameManager.Instance.IsGameActive && Time.time >= nextSpawnTime)
        {
            SpawnObject();
            ScheduleNextSpawn();
        }
    }

    private void SpawnObject()
    {
        if (Random.value < coinSpawnChance)
        {
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            if (obstaclePrefab != null)
            {
                Instantiate(obstaclePrefab, transform.position, Quaternion.identity);
            }
        }
    }

    private void ScheduleNextSpawn()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
    }
}
