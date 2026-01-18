using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerRunAnimation : MonoBehaviour
{
    [SerializeField] private Sprite[] runSprites;
    [SerializeField] private Sprite deadSprite;
    [SerializeField] private float frameRate = 15f;

    private SpriteRenderer spriteRenderer;
    private int currentFrame;
    private float frameTimer;
    private bool isDead;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (isDead || runSprites == null || runSprites.Length == 0 || !GameManager.Instance.IsGameActive) 
            return;

        AnimateRun();
    }

    private void AnimateRun()
    {
        frameTimer += Time.deltaTime;

        if (frameTimer >= 1f / frameRate)
        {
            frameTimer = 0f;
            currentFrame = (currentFrame + 1) % runSprites.Length;
            spriteRenderer.sprite = runSprites[currentFrame];
        }
    }

    public void StopAndShowDead()
    {
        isDead = true;
        if (deadSprite != null)
        {
            spriteRenderer.sprite = deadSprite;
        }
    }
}
