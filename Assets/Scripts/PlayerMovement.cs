using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Jump Settings")]
    public float jumpForce = 7f;
    
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isGameOver;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 2f;
        isGameOver = false;
        
        Input.multiTouchEnabled = true;
    }

    void Update()
    {
        if (isGameOver) return;
        
        if (GameManager.Instance != null && !GameManager.Instance.IsGameStarted)
        {
            return;
        }
        
        bool shouldJump = false;
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            shouldJump = true;
        }
        
        if (Input.touchSupported && Input.touchCount > 0)
        {
            shouldJump = true;
        }
        
        if (!Input.touchSupported && Input.GetMouseButtonDown(0))
        {
            shouldJump = true;
        }
        
        if (shouldJump && isGrounded)
        {
            Jump();
        }
    }
    
    public void TriggerJump()
    {
        Jump();
    }
    
    private void Jump()
    {
        if (!isGrounded) return;
        
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayJumpSound();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        else if (collision.collider.CompareTag("Obstacle"))
        {
            isGameOver = true;
            FindObjectOfType<GameOverManager>().TriggerGameOver();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            FindObjectOfType<ScoreManager>().AddScore(5);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayCoinSound();
            }

            CoinParticleEffect particleEffect = FindObjectOfType<CoinParticleEffect>();
            if (particleEffect != null)
            {
                particleEffect.PlayCoinEffect(collision.transform.position);
            }

            Destroy(collision.gameObject);
        }
    }
}
