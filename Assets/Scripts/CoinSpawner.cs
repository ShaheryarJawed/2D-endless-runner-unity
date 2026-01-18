using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public float spawnInterval = 2f;
    public float coinSpeed = 3f;
    public float heightVariance = 1f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnCoins();
            timer = 0f;
        }
    }

    void SpawnCoins()
    {
        float baseHeight = transform.position.y;
        int count = Random.Range(3, 6);

        for (int i = 0; i < count; i++)
        {
            Vector3 spawnPos = new Vector3(transform.position.x + i * 1.2f, baseHeight + Random.Range(-heightVariance, heightVariance), 0f);
            GameObject coin = Instantiate(coinPrefab, spawnPos, Quaternion.identity);
            Rigidbody2D rb = coin.GetComponent<Rigidbody2D>();
            if (rb == null) rb = coin.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            coin.AddComponent<CircleCollider2D>().isTrigger = true;
            coin.tag = "Coin";
            coin.AddComponent<WorldMove>().speed = coinSpeed;
            Destroy(coin, 10f);
        }
    }
}
