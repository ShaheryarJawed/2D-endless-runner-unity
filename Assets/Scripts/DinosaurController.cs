using UnityEngine;

public class DinosaurController : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private Sprite[] runSprites;
    [SerializeField] private Sprite[] attackSprites;
    [SerializeField] private float frameRate = 10f;

    [Header("Movement Settings")]
    [SerializeField] private float runSpeed = 4.5f;
    [SerializeField] private Transform player;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float obstacleDetectionDistance = 3f;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.3f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float jumpCooldown = 1f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private int currentFrame;
    private float frameTimer;
    private bool isCatching;
    private bool hasReachedPlayer;
    private Vector3 targetPosition;
    private bool isGrounded;
    private float lastJumpTime = -999f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    private void Update()
    {
        if (!GameManager.Instance.IsGameActive && !isCatching)
        {
            return;
        }

        if (isCatching)
        {
            HandleCatchAnimation();
        }
        else
        {
            CheckGroundStatus();
            DetectAndJumpObstacles();
            HandleRunAnimation();
            FollowPlayer();
        }
    }

    private void CheckGroundStatus()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }
    }

    private void DetectAndJumpObstacles()
    {
        if (!isGrounded || rb == null) return;

        if (Time.time - lastJumpTime < jumpCooldown) return;

        Vector2 rayOrigin = new Vector2(transform.position.x + 0.5f, transform.position.y);
        RaycastHit2D hit = Physics2D.Raycast(
            rayOrigin, 
            Vector2.right, 
            obstacleDetectionDistance, 
            obstacleLayer
        );

        if (hit.collider != null && hit.collider.CompareTag("Obstacle"))
        {
            float obstacleX = hit.collider.transform.position.x;
            float dinosaurX = transform.position.x;
            
            if (obstacleX > dinosaurX + 1f)
            {
                Jump();
                lastJumpTime = Time.time;
            }
        }
    }

    private void Jump()
    {
        if (rb != null && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayJumpSound();
            }
        }
    }

    private void FollowPlayer()
    {
        // Dinosaur stays at fixed position on screen - no movement needed!
        // Movement is handled by world scrolling
    }

    private void HandleRunAnimation()
    {
        if (runSprites == null || runSprites.Length == 0) return;

        frameTimer += Time.deltaTime;
        if (frameTimer >= 1f / frameRate)
        {
            frameTimer = 0f;
            currentFrame = (currentFrame + 1) % runSprites.Length;
            spriteRenderer.sprite = runSprites[currentFrame];
        }
    }

    private void HandleCatchAnimation()
    {
        if (attackSprites == null || attackSprites.Length == 0) return;

        if (!hasReachedPlayer)
        {
            float step = runSpeed * 2f * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);

            if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
            {
                hasReachedPlayer = true;
                currentFrame = 0;
                frameTimer = 0f;
            }
        }
        else
        {
            frameTimer += Time.deltaTime;
            if (frameTimer >= 1f / frameRate)
            {
                frameTimer = 0f;
                if (currentFrame < attackSprites.Length)
                {
                    spriteRenderer.sprite = attackSprites[currentFrame];
                    currentFrame++;
                }
                else
                {
                    GameManager.Instance.GameOver();
                }
            }
        }
    }

    public void CatchPlayer()
    {
        if (isCatching) return;

        isCatching = true;
        currentFrame = 0;
        frameTimer = 0f;
        
        if (player != null)
        {
            targetPosition = player.position;
            transform.position = new Vector3(player.position.x - 1.5f, player.position.y, player.position.z);
            hasReachedPlayer = true;
        }
    }
}
