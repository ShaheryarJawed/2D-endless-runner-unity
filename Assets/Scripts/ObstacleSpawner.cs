using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float spawnInterval = 2.5f;
    public float obstacleSpeed = 4f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        Vector3 spawnPos = new Vector3(transform.position.x, transform.position.y, 0f);
        GameObject obstacle = Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
        Rigidbody2D rb = obstacle.GetComponent<Rigidbody2D>();
        if (rb == null) rb = obstacle.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        if (!obstacle.TryGetComponent(out Collider2D col))
            obstacle.AddComponent<BoxCollider2D>();
        obstacle.tag = "Obstacle";
        obstacle.AddComponent<WorldMove>().speed = obstacleSpeed;
        Destroy(obstacle, 10f);
    }
}
