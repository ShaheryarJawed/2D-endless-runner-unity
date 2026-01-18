using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 12f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private DinosaurController dinosaur;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        GameObject dinoObj = GameObject.FindGameObjectWithTag("Dinosaur");
        if (dinoObj != null)
        {
            dinosaur = dinoObj.GetComponent<DinosaurController>();
        }
    }

    private void Update()
    {
        CheckGroundStatus();
        HandleJumpInput();
    }

    private void CheckGroundStatus()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void HandleJumpInput()
    {
        bool jumpPressed = false;
        
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpPressed = true;
        }
        
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            jumpPressed = true;
        }
        
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            jumpPressed = true;
        }
        
        if (jumpPressed && isGrounded)
        {
            Jump();
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayJumpSound();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (dinosaur != null)
            {
                PlayerRunAnimation playerAnim = GetComponent<PlayerRunAnimation>();
                if (playerAnim != null)
                {
                    playerAnim.StopAndShowDead();
                }
                
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayScreamSound();
                }
                
                StopAllWorldMovement();
                dinosaur.CatchPlayer();
                rb.linearVelocity = Vector2.zero;
                enabled = false;
            }
            else
            {
                GameManager.Instance.GameOver();
            }
        }
    }

    private void StopAllWorldMovement()
    {
        WorldMove[] allWorldMoves = FindObjectsByType<WorldMove>(FindObjectsSortMode.None);
        foreach (WorldMove worldMove in allWorldMoves)
        {
            worldMove.StopMovement();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayCoinSound();
            }
            
            GameManager.Instance.AddCoin();
            Destroy(other.gameObject);
        }
    }
}
