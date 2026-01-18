using UnityEngine;

public class CoinParticleEffect : MonoBehaviour
{
    [Header("Particle Settings")]
    [SerializeField] private GameObject particlePrefab;
    [SerializeField] private int particleCount = 10;
    [SerializeField] private float particleSpeed = 3f;
    [SerializeField] private float particleLifetime = 0.5f;
    [SerializeField] private Color particleColor = Color.yellow;

    public void PlayCoinEffect(Vector3 position)
    {
        for (int i = 0; i < particleCount; i++)
        {
            GameObject particle = new GameObject("CoinParticle");
            particle.transform.position = position;

            SpriteRenderer spriteRenderer = particle.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = CreateCircleSprite();
            spriteRenderer.color = particleColor;
            spriteRenderer.sortingOrder = 100;

            float randomScale = Random.Range(0.1f, 0.2f);
            particle.transform.localScale = Vector3.one * randomScale;

            CoinParticle particleScript = particle.AddComponent<CoinParticle>();
            Vector2 randomDirection = Random.insideUnitCircle.normalized;
            particleScript.Initialize(randomDirection * particleSpeed, particleLifetime);
        }
    }

    private Sprite CreateCircleSprite()
    {
        int size = 32;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];

        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                pixels[y * size + x] = distance < radius ? Color.white : Color.clear;
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        texture.filterMode = FilterMode.Point;

        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}

public class CoinParticle : MonoBehaviour
{
    private Vector2 velocity;
    private float lifetime;
    private float elapsed;
    private SpriteRenderer spriteRenderer;

    public void Initialize(Vector2 initialVelocity, float duration)
    {
        velocity = initialVelocity;
        lifetime = duration;
        elapsed = 0f;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        transform.position += (Vector3)velocity * Time.deltaTime;
        velocity *= 0.95f;

        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 1f - (elapsed / lifetime);
            spriteRenderer.color = color;

            float scaleMultiplier = 1f - (elapsed / lifetime);
            transform.localScale *= scaleMultiplier;
        }

        if (elapsed >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
