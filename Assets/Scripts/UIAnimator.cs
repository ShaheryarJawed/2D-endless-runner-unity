using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIAnimator : MonoBehaviour
{
    [Header("Fade Animation")]
    [SerializeField] private bool fadeOnStart = true;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float startDelay = 0f;

    [Header("Scale Animation")]
    [SerializeField] private bool scaleOnStart = false;
    [SerializeField] private float scaleDuration = 0.5f;
    [SerializeField] private Vector3 startScale = Vector3.zero;
    [SerializeField] private Vector3 targetScale = Vector3.one;

    [Header("Float Animation")]
    [SerializeField] private bool floatAnimation = false;
    [SerializeField] private float floatAmount = 10f;
    [SerializeField] private float floatSpeed = 1f;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Vector3 initialPosition;
    private float animationTime = 0f;
    private float floatTime = 0f;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null && fadeOnStart)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        if (rectTransform != null)
        {
            initialPosition = rectTransform.anchoredPosition;
        }

        if (fadeOnStart && canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }

        if (scaleOnStart && rectTransform != null)
        {
            rectTransform.localScale = startScale;
        }
    }

    private void Update()
    {
        animationTime += Time.deltaTime;

        if (animationTime < startDelay)
        {
            return;
        }

        float adjustedTime = animationTime - startDelay;

        if (fadeOnStart && canvasGroup != null && adjustedTime < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Clamp01(adjustedTime / fadeDuration);
        }

        if (scaleOnStart && rectTransform != null && adjustedTime < scaleDuration)
        {
            float t = adjustedTime / scaleDuration;
            t = EaseOutBack(t);
            rectTransform.localScale = Vector3.Lerp(startScale, targetScale, t);
        }

        if (floatAnimation && rectTransform != null)
        {
            floatTime += Time.deltaTime * floatSpeed;
            float offset = Mathf.Sin(floatTime) * floatAmount;
            rectTransform.anchoredPosition = new Vector2(
                initialPosition.x,
                initialPosition.y + offset
            );
        }
    }

    private float EaseOutBack(float t)
    {
        float c1 = 1.70158f;
        float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }
}
